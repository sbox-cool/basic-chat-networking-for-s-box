# Network Storage example: multiplayer chat

A small s&box game that shows how [s&box Network Storage](https://sboxns.com) works. One player hosts, others join,
and everyone chats. The server checks and stores each message, so the history is still there after everyone leaves.

## What is inside

| Path | What it shows |
| --- | --- |
| `Editor/Network Storage/collections/chat_messages.collection.yml` | A shared record that players can reach only through endpoints |
| `Editor/Network Storage/endpoints/send-message.endpoint.yml` | A JavaScript endpoint that checks the sender, the length and the sending speed, and keeps the newest 20 messages |
| `Editor/Network Storage/endpoints/load-messages.endpoint.yml` | Reading shared data |
| `Code/ChatManager.cs` | Opening a lobby, calling endpoints, showing the server's errors and telling other players to refresh |
| `Code/ChatPanel.razor` | The chat window |

## Run it

You need s&box 26.12 or newer.

1. **Get a server.** Install the open source
   [Network Storage server](https://github.com/sbox-cool/sbox-network-storage-server) with the
   [install guide](https://sboxns.com/install/), then run `sbox-ns quickstart "Chat Example"`. Note the project ID,
   keys and base URL it prints.
2. **Install the library.** Follow the [library step](https://sboxns.com/install/#step-library). It adds
   `Code/NetworkStorage` and `Editor/NetworkStorage` to this project.
3. **Configure.** Open the project and enter those values in **Editor > Network Storage > Setup**. The secret key stays
   under `Editor/` and is git-ignored.
4. **Push the backend.** In **Editor > Network Storage > Sync Tool**, push the collection and both endpoints.
5. **Play**, and type in the chat box.

## Try it with two players on one PC

A second copy of the game on the same PC has no Steam account of its own, so it needs two settings. Use them for
development only:

1. In the owner dashboard, turn off **Require s&box authentication** for this project.
2. In **Editor > Network Storage > Settings**, turn on **Multiplayer Auth Proxy**, then push again in the Sync Tool.

Press Play in the editor, then start `sbox.exe -joinlocal` from the s&box folder.

## Before you use this in a real game

Turn **Require s&box authentication** back on. The endpoint limits how fast each player can send, but it does not filter
words, and players choose the display name they send.
