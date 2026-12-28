# Which online feature do you need?

ADMG-101 already does much of what an online game needs, so check here before you write code. Everything on this page
works for a hack of any game unless it says otherwise.

| You want | Use | Do you host a server? |
|---|---|---|
| Friends and chat | The launcher has them for every player | No |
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
  eight. A home connection can host a server for a few rooms.
- **Everyone needs the same version of your hack,** and the same mods. The room only brings together players who have
  both.

A lasting world works the other way around: the server runs the game's world, and each player's PC shows it. That's
why it takes a stronger computer.

## What your players see

They open your hack's page in the launcher, choose **Dedicated Servers**, and see every server that has rooms for it.
When they press **Join**, they get the mods the server uses, and the game starts. They sign in with the ADMG-101
account they already have.

## What we provide, and what you host

You or a fan host the server your players meet on, on your own computer or a rented one. ADMG-101 provides the rest:

- **The server itself,** ready to run, with rooms, seasons and room for your own code. It's built on
  [Nakama](https://heroiclabs.com/nakama/), an open source game server.
- **Accounts.** Players sign in with ADMG-101. Your server gets their username and an ID, and nothing else from their
  account. Like any server, it does see their IP address.
- **A place in the launcher,** on your hack's page, where players find your server and join it.
- **An address,** so you don't have to open a port or show players your IP address.
- **Friends and chat** in the launcher. If your hack is made from a game that has multiplayer in ADMG-101, such as Mario
  Kart: Super Circuit, players can also open a lobby for it while a server for your hack is online.

The only online games ADMG-101 hosts are its own examples. Several people can host a server for the same hack. Players
on different servers don't meet, and each server has its own leaderboard.

## Where to go next

If you've never made anything online, go in this order:

1. [Make a game for an online room](make-an-online-game.md)
2. [Run your own server](run-your-own-server.md)
3. [Keep a leaderboard](keep-a-leaderboard.md)
4. [Add your own server code](add-server-code.md)
