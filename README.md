# Network Storage example: chat box with database storage

A small s&box project that shows how [s&box Network Storage](https://sboxns.com) works: players
send chat messages through a server endpoint that rejects empty messages before anything is
written, and every client polls the latest messages from a shared collection.

## What is inside

| Path | What it shows |
| --- | --- |
| `Editor/Network Storage/collections/` | `players` (per-player records) and `chat_messages` (shared) |
| `Editor/Network Storage/endpoints/` | `init-player`, `send-message`, `load-messages` |
| `Editor/Network Storage/workflows/` | `validate-message`, a reusable validation workflow (`send-message` inlines the same check) |
| `Code/ChatManager.cs`, `Code/ChatPanel.razor` | Calling endpoints from game code and rendering the result |

## Run it

1. **Get a server.** Install the open source
   [Network Storage server](https://github.com/sbox-cool/sbox-network-storage-server) on a VPS, a
   Mac or Windows (see the [install guide](https://sboxns.com/install/)), or run it locally with
   `sbox-ns quickstart "Chat Example"`. Note the printed project ID, keys and base URL.
2. **Install the library.** In the s&box editor, **Editor > Library Manager**, search
   *Network Storage* by **sboxcool** ([sbox.game](https://sbox.game/sboxcool/network-storage),
   [source](https://github.com/sbox-cool/sbox-network-storage)).
3. **Configure.** Open this project, then **Editor > Network Storage > Setup** and enter the
   project ID, public key, secret key and base URL. The secret key stays under `Editor/` and is
   git-ignored.
4. **Push the backend.** **Editor > Network Storage > Sync Tool**, then push the collections,
   endpoints and workflow.
5. **Play.** Start the game and type in the chat box.

## Limitations

This is a learning example, not production code. It has not been tested in multiplayer, and a
real chat needs a rate limit (`chat_messages` ships with `"rateLimits": { "mode": "none" }`). The sources use the
legacy JSON format, which the Sync Tool still reads; new projects should author
[YAML sources](https://github.com/sbox-cool/sbox-network-storage/blob/main/docs/sync-tool.md).
