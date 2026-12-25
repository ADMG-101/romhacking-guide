# What went wrong for us

All of this happened while we gave [Zero Mission](metroid-zero-mission.md) and [Fire Emblem](fire-emblem.md) a
[native save](native-save.md).

- **One failed write could have erased everything.** The first Zero Mission version sent only the part that had just
  changed. If the options failed to save once, they weren't sent again, and at the next start the game found no options,
  decided its chip was damaged and erased it. A failed part now stays marked and goes with the next write.
- **A save that couldn't be read looked empty.** Both games erase a chip they can't make sense of, so an unreadable save
  would have been wiped. Both already had a way to run with a broken save chip. They now use it when a read returns
  corrupt or error: the game runs, saves nothing, and the save stays as it was. The game's own erase screen still works.
- **A new checksum was saved without its file.** Our first Fire Emblem version sent only the parts that changed. On a
  game server a write can fail after the game was told it worked, and the next save would then have stored a checksum
  that matched nothing. Sending all the parts every time fixed it.
- **The extra memory wasn't declared.** Without `__native_start` and `__native_end` the game stops with
  `NativeMemoryFaultException` the first time it touches that memory.
- **The compiler undid our work.**
  [Nothing in Fire Emblem's ROM may move](fire-emblem.md#when-nothing-in-the-rom-may-move), so we called far functions
  through a pointer, to keep the linker from adding a jump. The compiler saw that the pointer never changes and made it a
  direct call again. The layout check caught it, and making the pointer `volatile` stopped it.
- **Changing a header rebuilt nothing.** Part of the game was then built with the old layout of a struct and part with
  the new one. If your decomp's Makefile doesn't follow headers, run `make clean` before a release.
