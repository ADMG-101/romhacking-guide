# Add your own server code

Rooms and seasons cover a lot, but the server can also run code you write: a table of best times, a daily challenge, a
code that unlocks something. You write a function in Lua, and your mod calls it by name.

This page adds the fastest tapper to Button Dash's leaderboard. The finished project is
[button-dash-leaderboard](button-dash-leaderboard), and the server's part is in its
[server/fastest_tapper.lua](button-dash-leaderboard/server/fastest_tapper.lua).

## 1. Write the server's part

Copy `fastest_tapper.lua` to the `modules` folder in your server's folder. The file starts by making a table that
keeps each player's best:

```lua
nk.leaderboard_create("fastest_tapper", true, "desc", "best")
```

Then it gives the server a function that your mod can call:

```lua
nk.register_rpc(function(context, payload)
  local sent = nk.json_decode(payload)
  ...
end, "fastest_tapper")
```

`payload` is the text your mod sent. `context.user_id` and `context.username` say who sent it. They come from the
server, so nobody can pretend to be someone else.

**Everything in `payload` can be made up.** A player can change their copy of your mod, so check what comes in. A race
takes 60 to 80 taps, and nobody taps more than 20 times a second:

```lua
if not whole(sent.taps, 60, 80) or not whole(sent.frames, 1, 3600) then
  error({ "That race isn't possible.", 3 })
end
local tenths = math.floor(sent.taps * 600 / sent.frames)   -- taps a second, times ten. There are 60 frames in a second
if tenths > 200 then error({ "Nobody taps that fast.", 3 }) end
```

Checks like these stop the impossible, not a believable lie. Don't give out anything valuable for a number that only
the player's own PC knows.

Then it saves the result. The table keeps it only if it beats the player's old one:

```lua
nk.leaderboard_record_write("fastest_tapper", context.user_id, context.username, tenths)
```

At the end the function returns the best player as text, which your mod gets back:

```lua
return nk.json_encode({ name = best.username, tenths = best.score })
```

Restart the server so it loads the file. In local mode, stop it with Ctrl+C and start it again. Online, run:

```powershell
docker compose restart nakama
```

If the server doesn't come back, its log names the line with the mistake.

## 2. Call it from the mod

In `ButtonDashPlugin.cs`, when this player crosses the line, the mod sends their taps and how long they took:

```csharp
_ = _room.AskServerAsync("fastest_tapper", $$"""{"taps":{{race.Length}},"frames":{{frame + 1}}}""");
```

Each PC sends only its own player's race. `Leaderboard.cs` asks the same function without a race and gets the best one
back:

```csharp
_askedFastest = room.AskServerAsync("fastest_tapper", "{}");
```

As with the leaderboard, keep the task and look at it later. It can fail: the player may be on a server without your
file, or the connection may be gone. Button Dash then leaves the line out.

## 3. Try it

Race with two players, then press A while you wait for the next race. Under the leaderboard is a line such as
"Fastest: PLAYER1, 6.7 taps a second".

## What to build next

The same three steps work for anything in your hack:

- **The fastest time to the first boss.** Send the game's own timer when the game marks the boss as beaten. The player
  has to have joined your server in the launcher, but doesn't have to be in a room.
- **Something kept for each player,** such as what they've unlocked. [Nakama's
  storage](https://heroiclabs.com/docs/nakama/concepts/storage/) keeps it, and `nk.storage_write` and
  `nk.storage_read` reach it.
- **A challenge that changes every day.** Work it out on the server from `os.time()`, so everyone gets the same one.

Keep three limits in mind: a request can be 3,072 bytes long, an answer 65,536, and a game can make 60 calls a minute.
Names that start with `admg_` are taken.
