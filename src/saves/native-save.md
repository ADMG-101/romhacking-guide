# Give your game a native save

Normally a GBA game saves to a chip on the cartridge. The chip holds 128 KiB at most, and the save belongs to one ROM:
when you release a new version of your hack, players start over or have to move the save themselves.

On ADMG-101 a game can hand its save to ADMG-101 instead. That's a native save. It has room for whatever your hack adds,
ADMG-101 keeps a backup of every save, and when a player installs your next version, their progress is copied to it.

**Don't use one if your hack also has to run in an emulator or on a console.** Nothing takes the save there, so the
player's progress is gone when they close the game. ADMG-101 also runs hacks that save to the cartridge, but that kind
of save isn't copied to your next version.

**You need a decompilation of your game** that builds a working ROM, because you'll change its C code and its linker
script. We did it for two games, and link to our commits so you can see every change:

- [Metroid: Zero Mission](metroid-zero-mission.md) does nearly all its saving in one file. Read this one first.
- [Fire Emblem: The Sacred Stones](fire-emblem.md) saves from many places, and nothing in its ROM can move.

The files these pages tell you to copy are under 0BSD, so you can use them in any project without credit. Take them from
the `admg-101` branch of an example, not from an older build. `admgsym` also has compression code and an ELF header by
other people, under the MIT license, so keep their notices. The examples' build files (`admg.mk`) and their versions of the
game's own files come partly from the decompilations and aren't covered.

The steps are the same for any game:

1. [Set up the build](#set-up-the-build)
2. [Send the game's save to ADMG-101](#send-the-games-save-to-admg-101)
3. [Give your hack an ID and a version](#give-your-hack-an-id-and-a-version)
4. [Add data of your own](#add-data-of-your-own)
5. [Test it](#test-it)
6. [Release it](#release-it)

## How it works

The game has three functions that ADMG-101 replaces with its own when the game starts. It finds them by name.

```c
u8 ADMG_NativeSaveWrite(const struct ADMG_SaveRegion* regions, u32 count, u32 mode);
u8 ADMG_NativeSaveRead(const struct ADMG_SaveRegion* regions, u32 count);
void ADMG_NativeSaveErase(void);
```

A save is made of parts. For each part you give ADMG-101 its number, where it is in memory and its size:

```c
struct ADMG_SaveRegion {
    u32 section; // The part's number
    void* data;
    u32 size;
};
```

`ADMG_NativeSaveWrite` takes a list of parts and saves them in one step, so the save has all of them or none. With
`mode` 0, parts you didn't list stay as they were saved before. `ADMG_NativeSaveRead` fills the listed parts from the
save.

Both return a status:

| Status | Meaning | What to do |
|---|---|---|
| 1, OK | It worked | |
| 0, empty | None of these parts was ever saved | Start with your defaults |
| 2, corrupt | There's a save, but these parts can't be read from it | Don't treat it as empty, and don't save over it |
| 0xFF, error | The save couldn't be written | Keep the data and try again |

If a read returns anything but OK, your variables are as they were before the call.

`ADMG_NativeSaveErase` deletes every part, yours and the game's. It changes nothing in the game's memory, and doesn't
return whether it worked. To find out, read the save again.

## Set up the build

You'll add a second build beside the original one, which still works as before. The two use the same source, except that
the second one:

- links your new save file in place of the original's
- has a linker script of its own, with a few additions. Zero Mission puts them in the original script between `#ifdef ADMG`
  and `#endif`, and runs it through the C preprocessor for each build. Fire Emblem has a short Python script that writes
  a second one.
- compiles any file that both builds use in different ways a second time, with `-DADMG`, to an object file of its own

If your linker script lists every object file by name, add your new files to it too.

Step 1 has a commit of its own in each example. Steps 2 to 4 are in the commit that replaced the save.

| | Step 1 | Steps 2 to 4 | The finished build file |
|---|---|---|---|
| **Zero Mission** | [Commit](https://github.com/WeAreAllYokoi/mzm/commit/6b9d76119eef0950d790383133d97d81d62b715b) | [Commit](https://github.com/WeAreAllYokoi/mzm/commit/3bf80e4ea02b6c40efccbff26fba9a676acb02d2) | [`admg.mk`](https://github.com/WeAreAllYokoi/mzm/blob/build-1/admg/admg.mk) |
| **Fire Emblem** | [Commit](https://github.com/WeAreAllYokoi/fireemblem8u/commit/eb5ab27be44f98defe22c3418d7092a11daa3f97) | [Commit](https://github.com/WeAreAllYokoi/fireemblem8u/commit/c8ef9258f8109a3ad5b0852b821036249adbf882) | [`admg.mk`](https://github.com/WeAreAllYokoi/fireemblem8u/blob/build-1/admg/admg.mk) |

**1. Copy two tools** from either example, `tools/admgsym` and `tools/admgext`. `admgsym` writes the symbol table, which
ADMG-101 prepares the game from. `admgext` writes the `.admgrom`, the file ADMG-101 runs. Keep the two folders side by
side, because `admgext` uses files from `admgsym`. Then build them:

```console
make -C tools/admgsym
make -C tools/admgext
```

**2. Add the three functions.** Copy
[`admg_native_save.h`](https://github.com/WeAreAllYokoi/mzm/blob/admg-101/include/admg_native_save.h), which has the struct,
the statuses and the number of each part. Replace Zero Mission's parts with your own, and `types.h` with the header where
your game defines `u8` and `u32`.

Then put the functions in a file of their own, so the compiler can't copy them into the code that calls them. ADMG-101
would have nothing to replace then. Without ADMG-101 they save nothing:

```c
#include "admg_native_save.h"

u8 ADMG_NativeSaveWrite(const struct ADMG_SaveRegion* regions, u32 count, u32 mode)
{
    return ADMG_SAVE_STATUS_ERROR;
}

u8 ADMG_NativeSaveRead(const struct ADMG_SaveRegion* regions, u32 count)
{
    return ADMG_SAVE_STATUS_EMPTY;
}

void ADMG_NativeSaveErase(void)
{
}
```

**3. Add two sections to the linker script.** One is the extra memory, which ADMG-101 finds by the two symbols. The
other is the extended ROM, which every `.admgrom` has. Put any one of your constants in it, because `admgext` stops when
it's empty. The examples use the list of their save's parts.

```
.native (NOLOAD) : ALIGN(16)
{
    __native_start = .;
    *(.native_bss);
    . = ALIGN(16);
    __native_end = .;
} > native

.romx : ALIGN(4)
{
    *(.romx);
} > romx
```

If your script ends with a `/DISCARD/` section, put them before it. Otherwise it throws them away.

They go in two memory regions, which you add under `MEMORY`:

```
native (rw) : ORIGIN = 0x10000000, LENGTH = 768M
romx   (r)  : ORIGIN = 0x40000000, LENGTH = 256M
```

To put something in one of them, mark it with one of these:

```c
#define NATIVE_DATA __attribute__((section(".native_bss")))
#define EXTENDED_DATA __attribute__((section(".romx")))
```

A `NATIVE_DATA` variable is zero when the game starts, even if you give it another value where you define it.
`EXTENDED_DATA` is for constants, so they have to be `const`.

**4. Add a target that builds it:** link the ELF, copy the cartridge out of it without `.romx`, then run both tools.
[Give your hack an ID and a version](#give-your-hack-an-id-and-a-version) says what goes in `admg-meta.txt`.

```console
arm-none-eabi-objcopy -O binary --gap-fill 0xff -R .romx game.elf game.gba
tools/admgext/admgext game.elf game.gba game.admgrom
tools/admgsym/admgsym embed --meta admg-meta.txt game.elf game.admgrom
```

If the game's own build runs `gbafix`, run it on the cartridge before `admgext`.

## Send the game's save to ADMG-101

First find the code that writes to the save chip. SRAM and flash chips are at `0x0E000000`, so search for
`E000000`, ignoring upper and lower case, and for `SRAM`, `FLASH` or `EEPROM`. Then see how the rest of the game reaches
that code:

| How your game saves | What to do | Example |
|---|---|---|
| It has a copy of the save in RAM, and a few functions write parts of it to the chip | Replace the file with those functions, and hand each part to ADMG-101 | [Zero Mission](metroid-zero-mission.md) |
| It writes small pieces from many places | Keep a copy of the whole chip in memory, let the game read and write that, and save the copy when it changed | [Fire Emblem](fire-emblem.md) |

Either way, these rules keep players' progress safe:

- **Number your parts from 8 to 64, and never give a number to a different part.** Players' saves are matched by it.
  ADMG-101 treats 1 to 7 as a Pokémon game's save blocks, and refuses a write that has a number above 64.
- **Fill a part that was never saved with 0xFF.** That's what a blank chip holds, and the game expects it. Read the game's
  parts one at a time, so you know which ones are empty.
- **Never treat an unreadable save as an empty one.** Many games erase a chip they can't make sense of, and that would
  erase the player's progress. If a read returns anything but OK or empty, let the game run without saving.
- **Write things that belong together in one call.** If a file and its checksum are in different parts, one failed write
  could leave them not matching.
- **Call `ADMG_NativeSaveErase` where the player erases everything.** Otherwise parts the game doesn't know about, such as
  your own, stay in the save. The game may run the same code by itself when it finds a chip it can't make sense of. Don't
  erase then if the save couldn't be read.
- **Try a failed write again.** Remember which parts it had, and send them with the next one.
- **Don't write what hasn't changed.** ADMG-101 keeps a backup of every save, and some games write at every start.
- **Read the save only when the game loads.** A read tells mods that the game went back to its last save, and they drop
  what they changed since.

## Give your hack an ID and a version

This is how ADMG-101 knows that two ROMs are versions of one hack. Do it before your first release, in a file called
`admg-meta.txt`. The build puts it in the ROM:

```
title=Cinder Hollow
version=1.0
language=en
author=Sam Example
id=sam-example.cinder-hollow
```

The ID is your GitHub name, a dot and the hack's name, in lowercase letters, digits and hyphens. The first part has at most
32 characters and the whole ID 48. If your GitHub name is longer, shorten it.

- **Never change the ID.** It's how the next version finds your players' saves.
- **Raise the version in every release.** If you release 1.0 twice, players of the first don't get their save in the
  second. The version needs a number in it, and 1.10 is higher than 1.9.

When a player adds 1.1, ADMG-101 copies their newest save from 1.0 or any other lower version to it. That happens once:
from then on each version has its own save. They get the copy even if they've removed the older version from their
library, as long as they have a save from it on the same PC.

## Add data of your own

Give your hack's data a part of its own, so nothing in the game's own parts moves. This one counts trophies. It's number
40 here, but any number your game doesn't use yet will do.

Put what other files need in a header, `my_hack.h`:

```c
#ifndef MY_HACK_H
#define MY_HACK_H

#include "admg_native_save.h"

#define SAVE_SECTION_MY_HACK 40
#define MY_HACK_VERSION 1

struct MyHack {
    u8 version;
    u8 padding[3];
    u32 trophies;
};

extern struct MyHack gMyHack;

void ResetMyHack(void);
u8 SaveMyHack(void);
u8 LoadMyHack(void);

#endif // MY_HACK_H
```

Then add `my_hack.c` to the second build:

```c
#include "my_hack.h"

#define NATIVE_DATA __attribute__((section(".native_bss")))

struct MyHack gMyHack NATIVE_DATA = {0};

// Everything but the version starts at zero, and so does any field you add later
void ResetMyHack(void)
{
    gMyHack = (struct MyHack){ .version = MY_HACK_VERSION };
}

u8 SaveMyHack(void)
{
    struct ADMG_SaveRegion region = { SAVE_SECTION_MY_HACK, &gMyHack, sizeof(gMyHack) };

    return ADMG_NativeSaveWrite(&region, 1, ADMG_SAVE_KEEP_OTHER_SECTIONS);
}

u8 LoadMyHack(void)
{
    struct ADMG_SaveRegion region = { SAVE_SECTION_MY_HACK, &gMyHack, sizeof(gMyHack) };
    u8 status = ADMG_NativeSaveRead(&region, 1);

    // The save is from before this part was added
    if (status == ADMG_SAVE_STATUS_EMPTY)
        ResetMyHack();

    return status;
}
```

Call `LoadMyHack` where the game loads, `SaveMyHack` where it saves, and `ResetMyHack` where it starts a new game or
erases the save. Check what the load and the save return, as in the rules for the game's own parts.

If the game has several save files, make `trophies` an array with one count for each, and have a new game reset only its
own. If your data has to match the game's, add it to the list the game's own save writes, so both are saved in one call.

### Change it in a later version

**To add something,** put a new field at the end of your struct. A save from an older version has zeros there.

**To change what a field means,** raise your version number and convert the old value after loading. Say version 2
counts trophies in points, 10 for each. Change `MY_HACK_VERSION` to 2, and add this to `LoadMyHack` before it returns:

```c
    if (status == ADMG_SAVE_STATUS_OK && gMyHack.version < 2)
    {
        gMyHack.trophies *= 10;
        gMyHack.version = 2;
    }
```

The converted value is saved the next time the player saves.

**To remove something,** stop using the field but leave it in the struct.

Never move a field or make a part smaller. ADMG-101 doesn't know what your bytes mean, so it can't tell that a field
moved: the save loads without an error, and what's in it is wrong. It refuses to load a part that got smaller. All of
this goes for the game's own parts too.

**If you read several parts in one call,** a part that the save doesn't have is filled with zeros, and the read returns
OK. Only a call where none of the parts was ever saved returns empty.

## Test it

Add `game.admgrom` to ADMG-101 like any other game. Every build you add is a game of its own, so it starts without a save
unless its version is higher than the last one's. While you're testing, raise it each time: 1.0.1, 1.0.2 and so on.

Before a release, play these with your own build:

1. Save, close the game, start it again and load.
2. If you've released a version before, save in that one, add the new one, and load. Check both the old progress and the
   new data.
3. Start a new game over an old one. Nothing of yours should be left from before.
4. Erase the save with the game's own command, close the game, and start again.
5. Build the original ROM too, and check that it's still right.

If something doesn't come back, look in the game's log: the newest `host-` file in
`%LOCALAPPDATA%\ADMG101\games\<game>\logs`. A hack's `<game>` folder is `rom-` and the first 16 characters of its ROM's
SHA-1. The log has a line for every save, with a code for each part that changes whenever the part's contents do:

```
Native save committed: generation 9, game/extended-40 67abdd721024f0ff.
```

Here `game/extended-40` is part 40. Parts saved in one call are in one line. When you load, the lines with
`Native save read` have the same codes if everything came back. A part that you made longer since it was saved has a new
code.

[What went wrong for us](what-went-wrong.md) has the mistakes we made in both games, and how each one showed.

## Release it

Release a patch, never a ROM or an `.admgrom`. `tools/admg101/make_bps.sh` in either example makes a BPS patch and checks
that it gives your build exactly.

1. Copy the script, and put your retail ROM's SHA-1 in it.
2. Put the SHA-1 of the ROM you built (`sha1sum game.admgrom`) in `rom-sha1.txt` beside it.
3. Run it in WSL or Linux:

   ```console
   bash tools/admg101/make_bps.sh retail.gba game.admgrom my-hack-1.0.bps
   ```

Players add their own ROM and the patch to ADMG-101.
