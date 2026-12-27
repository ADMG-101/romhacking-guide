# Keep a leaderboard

Your server can keep points for your game: players earn them race by race, and the best are on a leaderboard. Every
three months a new season starts from zero. The server does all the counting. Your mod only has to say who came in
which place, and show the results.

On this page you add that to Button Dash. The finished project is [button-dash-leaderboard](button-dash-leaderboard),
which also has the next page's part in it.

![The strip after a race with the points won, and the leaderboard with two players on it.](leaderboard.png)

## 1. Turn the season on

In `shard.env`, name your game and the kind of match, with a slash between them. The second part is the name your mod
gives to `Find`, so for Button Dash it's `dash`:

```sh
GAMES=metroid-zero-mission
SEASONS=metroid-zero-mission/dash
```

The game has to be in `GAMES` too. If you put your hack's ID there on the last page, keep it and add Zero Mission
after a space. For your own hack's season, use its ID in both lines.

The server reads this when it starts. In local mode, stop it with Ctrl+C and start it again. Online, run
`docker compose up -d` again. With the usual rules:

- The places from first to eighth earn 8, 6, 5, 4, 3, 2, 1 and 0 points.
- The winner gets 2 more for each player in the race.
- A race needs at least 2 players to count.
- Leaving a race early gives a warning. Leaving another while you have the warning costs 10 points. Finishing 4 races
  clears it.

`SEASON_RULES` in the same file changes any of these, and the notes above it list them all. For example, this makes a
season last a month and takes no points for leaving:

```sh
SEASON_RULES=reset=0 0 1 * *;penalty=0
```

**Choose `reset` before anyone plays.** The other rules can change later, but not when seasons start.

## 2. Say who came where

Give the places along with the end of the race, one for each player, from 1 to 8:

```csharp
if (_spoiled) _room.EndRound(SecondsOfResults);   // no places, so nobody gets points
else _room.EndRound(SecondsOfResults, race.Places);
```

`_spoiled` is true when two PCs disagreed about the race.

Players who tie can share a place. Every PC sends the places, and the server uses what more than half of them agree
on. So one player can't win by sending false places in a full race. If both players finish a race of two, their PCs
have to agree, or nobody gets points. This doesn't stop a program that taps for its player.

## 3. Show what a player won

After the race, `State.Season.Result` has this player's points. The strip puts them in the corner:

```csharp
string points = state.Season?.Result is { } won ? $"+{won.Points + won.Bonus} points" : "";
```

`Season` is null on a server that doesn't keep one, so the corner stays empty there.

## 4. Show the leaderboard

`SeasonBoardAsync` gets up to 100 players, best first, and works outside a room too. `Leaderboard.cs` asks for it
whenever players gather for a race:

```csharp
_askedRows = room.SeasonBoardAsync(mode);
```

**Don't wait for the answer.** The question is only sent when the frame ends, so a game that waits for it hangs. Keep
the task, and look in each later frame whether it's done:

```csharp
if (_askedRows is { IsCompletedSuccessfully: true }) _rows = _askedRows.Result;
```

Button Dash offers "A Leaderboard" only once it has an answer, so players on a server without a season never see the
button. The strip has room for five players. If you aren't among them, your own row comes last.

A server lets each player ask 30 times a minute, so ask when something may have changed and not in every frame.

## 5. Try it

In `src/online/button-dash-leaderboard`, run `dotnet build -c Release`. Put `button-dash-1.1.0.zip` in
`mods/metroid-zero-mission` and delete the old `.zip` there. Then race with two players as
[before](make-an-online-game.md#1-run-it). Both should see their points after the race. Press A while you wait for the
next one to see the leaderboard.

Next: [Add your own server code](add-server-code.md).
