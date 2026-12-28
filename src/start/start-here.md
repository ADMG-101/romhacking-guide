# Start here

ADMG-101 runs Game Boy Advance games as native PC programs. You can change a game in two ways: with a mod, or by
making a hack of your own. This page helps you choose, and points you to an example to copy from.

## Mod or hack?

| | A mod | A hack |
|---|---|---|
| **It's** | Something added to a game while it runs | A new version of the game itself |
| **Good for** | A feature, new content, a new look, a server's rules | Your own story, world and rules |
| **You work with** | C#, or Godot scenes without code | The game's source code, or the ROM editor you already use |
| **Players need** | The game, then your mod | Their own ROM of the original game, then your patch |
| **With others** | Players can combine mods | Players play one hack at a time, and mods can be made for it |

**Start with a mod** if the game is good as it is and you want to add to it. You don't need the game's source, and you
don't have to build a ROM. You do need to write C#, except for mods that only show scenes or art.

**Make a hack** if you're changing what the game is. You have the whole game in your hands, and you can still make
mods for your hack later. It's also the way to go if you don't program: a ROM editor can change trainers, maps and
text, and ADMG-101 runs the result.

If you already have a hack, go to [Get your hack ready](../hacks/get-your-hack-ready.md).

## Copy from an example

Each of these is a finished project, so begin with the one closest to your idea.

| You want to | Look at | Game | You need |
|---|---|---|---|
| Add Pokémon, moves, items, maps or trainers | [The SDK's mod template](https://github.com/WeAreAllYokoi/eesdk/tree/main/templates/emerald-expansion-mod) | Emerald Expansion | C# |
| Write a mod for a game that has no SDK | [Minish Cap mod example](https://github.com/WeAreAllYokoi/minish-cap-mod-example) | The Minish Cap | C# |
| Show your own art in place of a map | [Redraw a map in Godot](../scenes/redraw-a-map.md) | The Minish Cap | Godot, no code |
| Turn a floor into a 3D scene | [Mystery Dungeon mod example](https://github.com/WeAreAllYokoi/mystery-dungeon-mod-example) | Red Rescue Team | Godot, no code |
| Give ADMG-101's menus the game's own look | [Hoenn Chrome](https://github.com/WeAreAllYokoi/hoenn-chrome) | Emerald Expansion | C# |
| Make a small online game | [Button Dash](../online/make-an-online-game.md) | Zero Mission | C# |
| Put a whole game online | [Super Circuit Online](https://github.com/WeAreAllYokoi/mksc-mp) | Mario Kart: Super Circuit | C# |
| Set the rules of a game server | [Nuzlocke Mode](https://github.com/WeAreAllYokoi/expansion-nuzlocke) | Emerald Expansion | C# |
| Build a Pokémon hack | [Our Emerald Expansion fork](https://github.com/WeAreAllYokoi/pokeemerald-expansion) | Emerald | C |
| Build a hack that saves through ADMG-101 | [Zero Mission](https://github.com/WeAreAllYokoi/mzm) and [The Sacred Stones](https://github.com/WeAreAllYokoi/fireemblem8u) | The same two games | C |

## Where everything is

| You want to know | It's in |
|---|---|
| How to get a hack onto ADMG-101 and release it | [Get your hack ready](../hacks/get-your-hack-ready.md), then [Release your hack](../hacks/release-your-hack.md) |
| How to save more than the cartridge can hold | [Give your game a native save](../saves/native-save.md) |
| How to put a hack online | [Which online feature do you need?](../online/which-online-feature.md) |
| What a mod can do in Emerald Expansion | [The SDK's wiki](https://github.com/WeAreAllYokoi/eesdk/wiki) |
| How to build a hack on Emerald Expansion | [Its README](https://github.com/WeAreAllYokoi/pokeemerald-expansion#build-your-own-hack) and `docs/tutorials` |
| How ADMG-101 itself works | [ADMG-101's wiki](https://github.com/ADMG-101/ADMG-101/wiki) |
