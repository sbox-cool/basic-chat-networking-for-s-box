using System.Text.Json;
using System.Threading.Tasks;
using Sandbox.Network;

namespace Sandbox;

/// <summary>
/// Opens a lobby and keeps the chat in step with the server. The server owns the message log; after a player sends a
/// message, everyone in the lobby is told to fetch it again.
/// </summary>
public sealed class ChatManager : Component, Component.INetworkListener
{
	public static ChatManager Instance { get; private set; }

	public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];

	/// <summary>Why the last message was refused, or empty.</summary>
	public string Error { get; private set; } = "";

	/// <summary>Changes whenever <see cref="Messages"/> or <see cref="Error"/> does, so the panel knows when to redraw.</summary>
	public int Revision { get; private set; }

	/// <summary>Seconds between refreshes. This picks up messages from players in other lobbies.</summary>
	[Property] public float RefreshInterval { get; set; } = 10f;

	private TimeUntil _nextRefresh;
	private bool _refreshing;
	private bool _refreshAgain;
	private bool _sending;

	protected override void OnStart()
	{
		Instance = this;
		if ( !Networking.IsActive )
			Networking.CreateLobby( new LobbyConfig { MaxPlayers = 16, Name = "Network Storage chat" } );
	}

	/// <summary>
	/// Runs on the host for every player who joins. The component lets that player's storage calls go through the host,
	/// which a second game instance on one PC needs: it has no Steam account of its own to sign in with.
	/// </summary>
	public void OnActive( Connection connection )
	{
		var player = new GameObject( true, $"Player - {connection.DisplayName}" );
		player.AddComponent<NetworkStorageProxyComponent>();
		player.NetworkSpawn( connection );
	}

	protected override void OnDestroy()
	{
		if ( Instance == this ) Instance = null;
	}

	protected override void OnUpdate()
	{
		if ( _nextRefresh ) _ = RefreshAsync();
	}

	public async Task RefreshAsync()
	{
		_nextRefresh = RefreshInterval;
		if ( _refreshing )
		{
			// The running request may have been answered before the newest message was stored.
			_refreshAgain = true;
			return;
		}

		_refreshing = true;
		try
		{
			do
			{
				_refreshAgain = false;
				if ( await NetworkStorage.CallEndpoint( "load-messages" ) is { } data ) Show( data );
			}
			while ( _refreshAgain );
		}
		finally
		{
			_refreshing = false;
		}
	}

	/// <summary>Sends a message. Returns false when the server refused it; <see cref="Error"/> says why.</summary>
	public async Task<bool> SendAsync( string text )
	{
		if ( _sending ) return false;
		_sending = true;
		try
		{
			var data = await NetworkStorage.CallEndpoint( "send-message", new { text, displayName = Connection.Local.DisplayName } );
			if ( data is null )
			{
				Error = NetworkStorage.TryGetLastEndpointError( "send-message", out _, out var message ) ? message : "The server did not answer.";
				Revision++;
				return false;
			}

			Error = "";
			Show( data.Value );
			AnnounceMessage();
			return true;
		}
		finally
		{
			_sending = false;
		}
	}

	private void Show( JsonElement data )
	{
		if ( !data.TryGetProperty( "messages", out var list ) || list.ValueKind != JsonValueKind.Array ) return;
		Messages = list.EnumerateArray()
			.Select( m => new ChatMessage( JsonHelpers.GetString( m, "displayName", "Player" ), JsonHelpers.GetString( m, "text", "" ) ) )
			.ToList();
		Revision++;
	}

	/// <summary>Carries no text on purpose: clients only believe what the server returns.</summary>
	[Rpc.Broadcast]
	private static void AnnounceMessage()
	{
		if ( Rpc.Caller == Connection.Local ) return;
		if ( Instance.IsValid() ) _ = Instance.RefreshAsync();
	}
}
