# Which online feature do you need?

ADMG-101 already does much of what an online game needs, so check here before you write code. Everything on this page
works for a hack of any game unless it says otherwise.

| You want | Use | Do you run a server? |
|---|---|---|
| Friends, invitations and chat | The launcher has them for every player | No |
| A short game for up to 8 players, each on their own PC | [An online room](make-an-online-game.md) | [Yes, a small one](run-your-own-server.md) |
| Points, seasons and a leaderboard for that game | [A season](keep-a-leaderboard.md) on the same server | Yes, the same one |
| Your own data or rules, such as the fastest boss times | [Your own server code](add-server-code.md), a short Lua file on the same server | Yes, the same one |
| Many players in one lasting world | A game server. Only for hacks built on [our Emerald Expansion fork](https://github.com/WeAreAllYokoi/pokeemerald-expansion) | Yes, a bigger one |

## How a room works

A room is where a few players meet for one game. Every player's PC runs the whole game, and the server only passes on
the buttons each player presses. Because every PC starts the round the same way and gets the same buttons, they all
show the same race, match or fight.

That has three consequences for your hack:

- **Your game has to do the same thing every time** when it gets the same buttons. Take random numbers from the seed
  the room gives you, and never from the clock.
- **It needs little internet.** A player uses about 55 MB an hour in a room for two and 215 MB in a full room of
  eight. A home connection can run a server for a few rooms.
- **Everyone needs the same version of your hack,** and the same mods. The room only brings together players who have
  both.

A lasting world works the other way around: the server runs the game's world, and each player's PC shows it. That's
why it takes a stronger computer.

## What your players see

They open your hack's page in the launcher, choose **Dedicated Servers**, and see every server that has rooms for it.
When they press **Join**, they get the mods the server uses, and the game starts. They sign in with the ADMG-101
account they already have.

ADMG-101 doesn't run public rooms for hacks, the ones anyone can join, so your hack needs at least one server, run by
you or by a fan. Several people can run one for the same hack. Players on different servers don't meet, and each
server has its own points.

## Where to go next

If you've never made anything online, go in this order:

1. [Make a game for an online room](make-an-online-game.md)
2. [Run your own server](run-your-own-server.md)
3. [Keep a leaderboard](keep-a-leaderboard.md)
4. [Add your own server code](add-server-code.md)
