# Get your hack ready

You can add your hack to ADMG-101 as it is. Each step on this page adds something for you or your players, so stop at
the one that gives you what you want.

| Step | What it adds | You need |
|---|---|---|
| [1. Add it as it is](#1-add-it-as-it-is) | It runs | Your patch, or the ROM |
| [2. Give it a name and an ID](#2-give-it-a-name-and-an-id) | Its own name and version in the library, mods made for it, and online features that last from one version to the next | Its source code, WSL or Linux, and the tools you build it with |
| [3. Describe the build](#3-describe-the-build) | Emerald Expansion's mods | A hack built on Emerald Expansion |

If you make your hack with a ROM editor, step 1 is all you need. Then go to [Release your hack](release-your-hack.md).

**Your players' saves** move to your next version only if the hack has an ID from step 2 and also a native save, which
[has its own guide](../saves/native-save.md). Without both, every version starts with an empty save. The three forks
listed in step 2 already have the native save.

## 1. Add it as it is

1. Add your own ROM of the original game to ADMG-101: **+ Add Game**, then **Add ROM files…**.
2. Open the game's page, choose **Add a ROM hack…** beside PLAY, and pick your patch (`.bps` or `.ips`). If you have
   the finished ROM, add it like any other game.
3. Prepare it, then play it from start to finish, or as much of it as you can.

**It may take the original game's mods too.** ADMG-101 compares your ROM's code with the games it knows. If at least
90% of the functions are unchanged and in the same place as in one of them, mods made for that game load on your hack.
That's usual for a hack made with a ROM editor, and rare for one built from source, where one longer function moves
everything after it. We changed one function of Zero Mission, and all of Zero Mission's mods still count as made for
it.

ADMG-101 knows a hack like this only by its exact ROM. So each version you release shows up as one more version on the
original game's card, with a save of its own. It's called what its file is called until the player renames it.

## 2. Give it a name and an ID

For this, your ROM has to carry a symbol table: a list of every function and variable with its name and place. A small
tool writes it at the end of the ROM from your build's ELF file. The game never reads it.

[Our Emerald Expansion fork](https://github.com/WeAreAllYokoi/pokeemerald-expansion), [Zero
Mission](https://github.com/WeAreAllYokoi/mzm) and [The Sacred Stones](https://github.com/WeAreAllYokoi/fireemblem8u)
do this in every build for ADMG-101. If your hack is built from one of them, write the file in the first step, in
place of ours if there is one. Then build with `make` for Emerald Expansion, or `make admg` for the other two.

**This has a price.** A ROM with a symbol table is a game of its own, so mods for the original game no longer load on
it. Mods made for your ID do. For a hack built on Emerald Expansion, step 3 brings back Emerald Expansion's mods. If
your hack is a small change to a game with mods your players like, step 1 may suit it better.

### Write the file

Put `admg-meta.txt` in your project's main folder:

```
title=Cinder Hollow
version=1.0
language=en
author=Sam Example
id=sam-example.cinder-hollow
```

The ID is your GitHub name, a dot and the hack's name, in lowercase letters, digits and hyphens. The first part has at
most 32 characters and the whole ID 48. If your GitHub name is longer, shorten it.

- **Never change the ID.** It's how ADMG-101 knows that two ROMs are versions of one hack. Mods and servers for your
  hack name it too.
- **Raise the version in every release.** It needs a number in it, and 1.10 is higher than 1.9.

### Add the table

These steps are for a build that doesn't do it yet. Use WSL or Linux, with `make`, a C compiler and the
`arm-none-eabi` tools that build your hack.

1. Copy `tools/admgsym` from [the Zero Mission fork](https://github.com/WeAreAllYokoi/mzm/tree/admg-101/tools/admgsym)
   into your project and build it:

   ```console
   make -C tools/admgsym
   ```

2. Build your hack as always. Then make a copy of the ROM with room at the end. This one makes it 16 MiB. For a ROM
   that's already bigger, use `0x2000000`, which is 32 MiB:

   ```console
   arm-none-eabi-objcopy -I binary -O binary --gap-fill 0xff --pad-to 0x1000000 game.gba my-hack.gba
   ```

3. Write the table into the copy:

   ```console
   tools/admgsym/admgsym embed --meta admg-meta.txt game.elf my-hack.gba
   ```

It answers with what it wrote, such as `2722 functions, 14822 data objects`. If it says that the table needs more room
than there is, use the bigger size in step 2.

Add `my-hack.gba` to ADMG-101. It's called **Cinder Hollow 1.0** now, and every later version with the same ID shows
up on the same card.

Once you've done this by hand, put the last two commands in your `Makefile`, so no build goes out without a table.

## 3. Describe the build

This is for hacks built on Emerald Expansion: our fork, or [the original by
RHH](https://github.com/rh-hideout/pokeemerald-expansion). Its mods read the game's data while it runs, so they need
to know where your build keeps everything. A script measures that and writes it into the ROM.

The ROM has to come out of `make` with its table already in it. Our fork's does. For a hack on RHH's, copy and build
`tools/admgsym` as in step 2. Then find the rule for `$(ROM)` in the `Makefile`, and add this line at its end,
starting with a tab:

```make
	tools/admgsym/admgsym embed --meta admg-meta.txt $< $@
```

You need [ADMG-101's source](https://github.com/ADMG-101/admg-101) for the script, and Python 3.10 or later. In your
hack's folder, in WSL or Linux, with the folder of ADMG-101's source in place of `ADMG-101`:

```console
make -j$(nproc)
bash ADMG-101/tools/describe-build/describe.sh .
```

If you give `make` anything else, such as a target, give the script the same after the dot.

- **Do it last.** Building the ROM again removes the description.
- **It takes a minute or two,** and makes the file 550 to 700 KB bigger. A `.gba` stays the same size, so it needs
  that much room at its end.
- **Your hack may lack something a mod needs.** ADMG-101 then says which mod it is, and the game starts once the
  player turns it off. On RHH's, that's every mod that uses what only our fork has, such as options that change while
  the game runs. We tried two mods there: Hoenn Chrome ran, and Follower Pokémon didn't.

[The script's README](https://github.com/ADMG-101/admg-101/blob/master/tools/describe-build/README.md) has the
options, and says where to look when a mod is refused.

## Next

[Release your hack](release-your-hack.md) as a patch.
