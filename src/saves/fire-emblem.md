# Example: Fire Emblem: The Sacred Stones

This game saves from many places, and nothing in its ROM can move. So we put a layer between the game and its save chip.
It's the harder of our two examples for [Give your game a native save](native-save.md).

**See it all:** [the fork](https://github.com/WeAreAllYokoi/fireemblem8u) ·
[everything it changes](https://github.com/FireEmblemUniverse/fireemblem8u/compare/master...WeAreAllYokoi:fireemblem8u:admg-101) ·
[its build guide](https://github.com/WeAreAllYokoi/fireemblem8u/blob/admg-101/tools/admg101/BUILDING.md)

## How the game saves

Fire Emblem writes its chip in small pieces from many places and reads it back the same way. A file and its checksum are
even in different parts of the chip. Changing every place that saves would take a long time and break with each update
from upstream. But every piece goes through the few functions in `src/agb_sram.c`.

## Build 1: put a layer in between

The ADMG-101 build has
[its own version of those functions](https://github.com/WeAreAllYokoi/fireemblem8u/blob/build-1/admg/agb_sram.c)
([the commit](https://github.com/WeAreAllYokoi/fireemblem8u/commit/c8ef9258f8109a3ad5b0852b821036249adbf882)):

- **The chip is now 32 KiB of extra memory.** Reads and writes go there.
- **One line in the main loop saves it.** At the end of a frame that changed the chip, all 13 parts go to ADMG-101
  together, so a file is never saved without its checksum.
- **A save that can't be read isn't erased.** Writes are ignored then, so the game finds that its chip doesn't work and
  runs without saving. The game's own erase screen still works.
- **Erasing goes through the chip too.** The game erases by filling its chip with 0xFF and starting a new one, so all 13
  parts are saved over and nothing calls `ADMG_NativeSaveErase`. That works because every part is in the chip.

## When nothing in the ROM may move

Fire Emblem's data has places in the ROM written as plain numbers. If one function grew, everything after it would move
and those numbers would point at the wrong thing. Zero Mission has no such problem, and its code moves freely.

If nothing may move in your game either, do what this fork does:

- **Put new code after the end of the original ROM,** and leave the old file's room where it was.
- **If the game calls a function directly, keep the function in the old room.** A direct call reaches 4 MiB. When the
  function is farther away, the linker adds a jump next to the caller, in the middle of the ROM, and everything after
  that jump moves.
- **Change a pointer where you can.** Many of the game's screens run from a table of functions, and naming another
  function there changes no sizes at all.
- **Check it at every build.**
  [`check_layout.py`](https://github.com/WeAreAllYokoi/fireemblem8u/blob/admg-101/admg/check_layout.py) compares every
  symbol with the original's, and stops the build if one moved.

## Build 2: make a part longer

It's the same change to the difficulty menu as in [Zero Mission](metroid-zero-mission.md), but the choice is saved at the
end of part 19, which was already there
([the commit](https://github.com/WeAreAllYokoi/fireemblem8u/commit/18186e95153d91baf7d86bdf8b0f3d4b7192fa7c),
[everything build 2 changes](https://github.com/WeAreAllYokoi/fireemblem8u/compare/build-1...build-2)). A save from build 1
has zeros in the new bytes, so the version number there reads as 0 and the menu starts on Easy.
