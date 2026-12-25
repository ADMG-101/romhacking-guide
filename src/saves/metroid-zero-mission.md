# Example: Metroid: Zero Mission

This game does nearly all its saving in one file, so we replaced that file. It's the simpler of our two examples for
[Give your game a native save](native-save.md).

**See it all:** [the fork](https://github.com/WeAreAllYokoi/mzm) ·
[everything it changes](https://github.com/metroidret/mzm/compare/main...WeAreAllYokoi:mzm:admg-101) ·
[its build guide](https://github.com/WeAreAllYokoi/mzm/blob/admg-101/tools/admg101/BUILDING.md)

## How the game saves

The game keeps a copy of the whole save chip in RAM, changes the copy, then asks for one part of it to be written. The
code that writes is in `src/sram_misc.c`. The rest is a test of the chip when the game starts, in `src/save_file.c`. It
saves nothing of the player's, so we left it as it is.

## Build 1: replace the file

The ADMG-101 build leaves `src/sram_misc.c` out and links
[one of its own](https://github.com/WeAreAllYokoi/mzm/blob/build-1/admg/sram_misc.c) with the same functions
([the commit](https://github.com/WeAreAllYokoi/mzm/commit/3bf80e4ea02b6c40efccbff26fba9a676acb02d2)). The rest of the game
doesn't know the difference.

- **Each part the game writes became one of ours:** the options, each file, the language, the time attack records and so
  on.
- **The game's second copies aren't saved.** It keeps two of most parts in case one is damaged. ADMG-101 has backups, so
  the second copy is filled in when the save is loaded.
- **A part that hasn't changed isn't written.** The game writes its empty files at every start, and ADMG-101 would keep
  a backup each time.
- **A part that was never saved is filled with 0xFF,** like a blank chip, because that's what the game expects.
- **A save that can't be read isn't erased.** The game already had a way to run with a broken save chip, and uses it then:
  it runs, saves nothing, and the save stays as it was.

## Build 2: add a part

The difficulty menu now starts on the player's last choice, which is saved as part 19
([the commit](https://github.com/WeAreAllYokoi/mzm/commit/521f8fca2e13ca9a00b78d4b0c14dc8a96eaaf93),
[everything build 2 changes](https://github.com/WeAreAllYokoi/mzm/compare/build-1...build-2)). A save from build 1 has no
part 19, so the read says it's empty and the menu starts on Normal, as it always did. Everything else in the save loads as
before.

**Next:** [Fire Emblem](fire-emblem.md), a game that saves from many places.
