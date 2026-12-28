# Make a game for an online room

Button Dash is an online race for up to 8 players. Press O in the game and a strip opens at the bottom of the screen.
It finds other players, counts down, and whoever taps the GBA's A button the fastest wins. On this page you run it in
two windows on your own PC, then see how each part works so that you can make a game of your own.

![Button Dash over Metroid: Zero Mission's title screen: players join, the countdown, the race and the result.](button-dash.png)

It's a mod for Metroid: Zero Mission, which has no multiplayer of its own. The project is in
[button-dash](button-dash), free to use under [0BSD](../../LICENSE-0BSD). It has three code files:

- `ButtonDashPlugin.cs` talks to the game and to the room. Most of this page is about it.
- `Race.cs` has the rules of the race.
- `Strip.cs` draws.

**You need:**

- Metroid: Zero Mission (USA) in your Library in the launcher, prepared. [Part 9](#9-make-it-yours) says what to
  change for a hack
- the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), and enough C# to follow the code
- [Docker](https://docs.docker.com/get-started/get-docker/) 28 or later, for the test server. Start it before you
  begin
- [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/installing-powershell), to make the server's
  folder

If something here is new to you, read [how a room works](which-online-feature.md#how-a-room-works) first.

1. [Run it](#1-run-it)
2. [Hold the game still](#2-hold-the-game-still)
3. [Find other players](#3-find-other-players)
4. [Start together](#4-start-together)
5. [Move everyone from the same buttons](#5-move-everyone-from-the-same-buttons)
6. [Notice when two PCs disagree](#6-notice-when-two-pcs-disagree)
7. [Handle a player who leaves](#7-handle-a-player-who-leaves)
8. [Draw it](#8-draw-it)
9. [Make it yours](#9-make-it-yours)

## 1. Run it

**Build the mod.** Download this guide: on [its front page](https://github.com/ADMG-101/romhacking-guide), choose
**Code > Download ZIP**, and unpack it anywhere. Open a terminal in the guide's `src/online/button-dash` folder and
run:

```powershell
dotnet build -c Release
```

That makes `button-dash-1.0.0.zip` in the same folder.

**Make the server's folder.** Download [ADMG-101's source](https://github.com/ADMG-101/admg-101) the same way. In the
folder you unpacked, run:

```powershell
pwsh server/shard/package.ps1 -Output my-server
```

This makes the folder `my-server` there. You can move it anywhere, and the other pages use it too. Open `shard.env` in
it and set `GAMES=metroid-zero-mission`. Then make the folder `mods/metroid-zero-mission` in it and put the mod's
`.zip` there. The server gives the mod to everyone who joins, so you don't install it in the game.

**Start the server.** In `my-server`:

```powershell
docker compose -f local.yml up
```

This is local mode: only your PC can reach it, and it needs no account.

**Start two players.** Leave the server running. Open another terminal in the folder where you installed ADMG-101, the
one with `Launcher` and `Cli` in it, and run:

```powershell
.\Cli\ADMG101.Cli.exe room-test --game metroid-zero-mission
```

Two games open. Press O in both, wait for the countdown, and tap the GBA's A button. On a keyboard that's the X key,
and B is Z, unless you changed them. The room waits 20 seconds for more players before each race. One player alone
also gets a race, so for a quick try you can add `--players 1`.

Ctrl+C in the server's window stops it. If the strip doesn't open, check the server's window first: it says why it
couldn't use a mod.

## 2. Hold the game still

Your game has its own loop, and it would go on behind the race: enemies would move while the player taps A. How to
stop it depends on the game, so this is the one part you have to work out for yours.

Zero Mission's main loop reads the buttons, then looks at the variable `gMainGameMode` and runs one part of the game:
the title, the file select, the gameplay and so on. If it finds a number it doesn't know, it runs nothing. So when the
strip opens, Button Dash remembers the number and writes one that means nothing:

```csharp
ushort mode = game.Read16(_mainGameMode);
if (mode != Held) _modeBefore = mode;
game.Write16(_mainGameMode, Held);
```

It does this in every frame, because the game can still change the number itself: a soft reset does. When the strip
closes, it writes the last one back and the game goes on from there.

The loop keeps reading the buttons even then. So that's where the mod does its own work, once a frame, right after the
game's `UpdateInput`:

```csharp
context.CreateFunctions(context.Mod, null).HookReturn("UpdateInput", OnFrame);
```

`UpdateInput` and `gMainGameMode` are names from the game's decompilation, and ADMG-101 knows them. In another game,
look in its decompilation for the main loop and for the function that reads the buttons.

## 3. Find other players

One call finds a room, or opens one if there is none:

```csharp
private void FindRace() => _room.Find("dash", "{}", capacity: 8, inputBytes: SeatBytes);
```

`"dash"` is a name you choose for this kind of game. Players only meet others who asked for the same one. `inputBytes`
is 2, for the GBA's buttons.

From then on the room tells you what happens through its `Changed` event, and `_room.State` always has the latest. The
part to watch is `Phase`:

| Phase | What happens | What Button Dash shows |
|---|---|---|
| `Joining` | The server looks for a room | Looking for a race... |
| `Picking` | Players come in, for 20 seconds. A game with several courses lets them vote here | Everyone's name, and the seconds left |
| `Countdown` | A race starts in a moment. After a race, it counts down the time for the result | GET READY, or the result |
| `Round` | Your game runs | The race |
| `None` | You're in no room. `End` says why | What happened, and a button to try again |

**Count the seconds down yourself.** `SecondsLeft` doesn't tick. It's right when `Changed` comes, for example because
someone joined, and then stays the same until the next change. Button Dash notes the time at each change and counts
down from there.

## 4. Start together

When the phase becomes `Round`, set up your game and call `BeginRound`:

```csharp
_racers = state.Roster;
_race = new Race(state.Roster.Count, state.Seed);
_spoiled = false;
_lastFrame = -1;
_room.BeginRound();
```

Every PC now has the same list of players in the same order, and the same `Seed`. The seed is a random number the
server drew. Button Dash uses it for the length of the race, which is why each one takes 60 to 80 taps. **Take
everything random from it.** If two PCs roll their own dice, they play two different races.

## 5. Move everyone from the same buttons

During a round the room collects what every player holds, and each frame starts once everyone's buttons for it have
arrived. Read them, then run one frame of your game:

```csharp
if (!_room.TryGetInputs(inputs)) return;
```

`inputs` has two bytes for each player, your own included. Your buttons come out of it a few frames after you press
them, because they first have to reach the other PCs. Always use these, never the buttons straight from the game:
otherwise you'd move earlier on your own screen than on everyone else's.

`Race.cs` does the rest and knows nothing about the internet. It counts a tap when a player presses A after letting
go:

```csharp
bool held = (inputs[seat * 2] & ButtonA) != 0;
if (held && !_held[seat] && Places[seat] == 0 && ++Taps[seat] == Length)
```

Keep your own rules in a file like this one. From the same buttons and the same seed it must always give the same
result, so don't use the clock, the player's settings or anything else that differs between PCs.

When the race is over, say so. The number is how many seconds the result stays. After that the room waits for players
again:

```csharp
if (race.IsOver) _room.EndRound(SecondsOfResults);
```

## 6. Notice when two PCs disagree

Sooner or later you'll use something that isn't the same on every PC, and two players will each see themselves win. To
notice, give the room a number that sums up your game about once a second:

```csharp
if (frame % 60 == 0) _room.ReportHash(race.Hash());
```

The server compares the numbers, and `Desynced` tells every PC when they differ. Button Dash then says that the race
doesn't count.

**Try it.** In `Race.cs`, change the last line of `Hash` to this, which gives a different number on each PC:

```csharp
return hash ^ (ulong)Environment.ProcessId;
```

Build it, put the new `.zip` in place of the old one in `mods/metroid-zero-mission`, and run `room-test` again. Both
should see "Something went wrong in this race." Then change it back.

## 7. Handle a player who leaves

Players close the game, lose their connection, or walk away. The room takes them out, after 30 seconds if they press
nothing, and the race goes on for the others. Ask about each player in every frame:

```csharp
for (int seat = 0; seat < _racers.Count; seat++) race.Quit[seat] = !_room.IsPlaying(seat);
```

**Don't use the `SeatLeft` event for this.** It arrives at a slightly different moment on each PC, so one PC could end
the race a few frames before another. `IsPlaying` answers for the frame you're in, and that's the same everywhere. The
event is fine for a message or a sound.

The player who left needs to know what happened, so handle every `End`: `JoinFailed`, `ConnectionLost`, `RemovedIdle`
and `RemovedStalled`, which means the others had to wait for that PC too long.

## 8. Draw it

`Strip.cs` draws over the game's own 240 by 160 pixels, with filled rectangles and the built-in font. The window draws
at its own pace, not the game's. So the mod never changes what the strip is showing: it makes a new `View` each frame
and hands it over whole.

## 9. Make it yours

- **Another game or a hack:** change `game_id` in `mod.json` and `GameId` in `ButtonDashPlugin.cs` to its ID, and use
  it in `GAMES`, in the folder under `mods/` and after `--game`. A hack's ID is the `id` line in its `admg-meta.txt`,
  which [Get your hack ready](../hacks/get-your-hack-ready.md#2-give-it-a-name-and-an-id) explains. For anything but
  Zero Mission, work out part 2 again.
- **Another key:** change `key:O`. ADMG-101 itself uses Escape, T and F9 to F12.
- **Another game in the strip:** replace `Race.cs`, and draw it in `Strip.cs`.
- **The hack's own game online:** that's the big step. The players' buttons then drive the game itself instead of a
  strip. [Super Circuit Online](https://github.com/WeAreAllYokoi/mksc-mp) does it for Mario Kart's races.

Next: [Run your own server](run-your-own-server.md), so other people can play.
