# Release your hack

You release a patch: a small file with only what you changed. Players add it to ADMG-101 with their own ROM of the
original game. Never share the finished ROM, because it contains the original game. The same goes for the ELF file
your build makes, and for an `.admgrom`, the kind of ROM that only ADMG-101 runs.

## 1. Raise the version

If your hack has an `admg-meta.txt`, raise `version` in it and build again. If you describe your build, do that after
building. [Get your hack ready](get-your-hack-ready.md#2-give-it-a-name-and-an-id) explains both.

Then keep a copy of the finished ROM, and of the ELF file if your build makes one. When a player reports a problem,
you'll want exactly the version they have.

## 2. Make the patch

Make a BPS patch. It knows which ROM it's for, so a player who picks the wrong one is told so, and ADMG-101 can check
the result. An IPS patch can't do that, and it can't change anything past 16 MiB.

**If you build from source,** use the script from [the Zero Mission
fork](https://github.com/WeAreAllYokoi/mzm/blob/admg-101/tools/admg101/make_bps.sh). It makes the patch, applies it,
and checks that this gives your build exactly.

1. Copy it to `tools/admg101/make_bps.sh` in your project, and set `RETAIL_SHA1` near its top to the SHA-1 of the
   original ROM.
2. In WSL or Linux, put your build's SHA-1 in `rom-sha1.txt` beside it, then run it. `original.gba` is the original
   ROM, and `my-hack.gba` is yours:

   ```console
   sha1sum my-hack.gba | cut -d' ' -f1 > tools/admg101/rom-sha1.txt
   bash tools/admg101/make_bps.sh original.gba my-hack.gba my-hack-1.0.bps
   ```

The first run downloads and builds Floating IPS, so you need an internet connection, `git`, `make` and `g++`. It works
the same with an `.admgrom`.

**If you use a ROM editor,** make the patch with [Floating IPS](https://github.com/Sir-Walrus/Flips/releases): choose
**Create Patch**, then the original ROM, then yours, and save it as BPS.

Check the patch's size before you go on. Ours for Zero Mission are 200 to 340 KB. A patch about as big as the game was
probably made from the wrong ROM, and may contain much of the original.

## 3. Try it as a player would

Don't test the ROM you built. Test the patch, because that's what people get:

1. In ADMG-101, open the original game's page and choose **Add a ROM hack…**, then your `.bps`.
2. Check the name and version it shows.
3. Prepare it and play.
4. If this isn't your first version and your hack has a native save, do it on a PC where you've played the last
   version. Your progress should be there. Without a native save, the new version starts empty, so tell your players.

## 4. Publish it

Put the `.bps` where players can download it, such as a release on GitHub. Say on that page:

- which ROM it's for, with its region and SHA-1. For example: *Metroid: Zero Mission (USA), SHA-1
  `5de8536afe1f0078ee6fe1089f890e8c7aa0a6e8`*
- how to add it: *In ADMG-101, open Zero Mission's page, choose Add a ROM hack…, and pick the file you downloaded*
- what's new, and whether saves from the last version carry over
- who made the art, music and code you used

If it only runs on ADMG-101, as an `.admgrom` does, say that first.
