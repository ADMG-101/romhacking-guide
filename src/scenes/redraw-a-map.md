# Redraw a map in Godot

ADMG-101 can show a scene you made in Godot in place of one of the game's maps. The scene can use any colors, any number
of tiles and all of Godot's 2D tools, and it needs no code. The game keeps running underneath, so it still decides where
the player can walk, what's behind each door and who they meet.

![Link's bedroom in The Minish Cap, before and after. The second picture has new walls, floor and furniture, and Link walks behind a string of bunting.](redrawn-bedroom.png)

This page redraws Link's bedroom, the first room of The Legend of Zelda: The Minish Cap. The finished project is in
[redrawn-bedroom](redrawn-bedroom). Everything in it is free to use under [0BSD](../../LICENSE-0BSD), art included.

**ADMG-101 has to know which map the player is on.** It does in The Minish Cap (USA), in some versions of Pokémon Ruby,
Sapphire, Emerald, FireRed and LeafGreen, and in Emerald Expansion. Hacks of the other games aren't covered. The wiki
has [the whole list](https://github.com/ADMG-101/admg-101/wiki/World-content-packs#which-games-have-maps-to-redraw).

You need [Godot 4.7](https://godotengine.org/download/archive/). The standard edition is enough, and you don't need its
export templates.

1. [Try the finished mod](#try-the-finished-mod)
2. [Find the map's name and size](#find-the-maps-name-and-size)
3. [Set up the project](#set-up-the-project)
4. [Paint the room](#paint-the-room)
5. [Put something in front of the player](#put-something-in-front-of-the-player)
6. [Tell ADMG-101 where it goes](#tell-admg-101-where-it-goes)
7. [Export and install it](#export-and-install-it)

## Try the finished mod

Do this first, so you know what a working mod looks like. Then go through the rest to make your own.

1. Download this guide: on [its front page](https://github.com/ADMG-101/romhacking-guide), choose **Code > Download
   ZIP**, and unpack it. The project is in `src/scenes/redrawn-bedroom`.
2. In Godot's project list, click **Import** and choose the `project.godot` in that folder.
3. Follow [Export and install it](#export-and-install-it).
4. Start a new game in The Minish Cap. The story's introduction takes a few minutes, then Link wakes up in the redrawn
   room.

While you play, press F9 to switch between the redrawn room and the game's own.

## Find the map's name and size

ADMG-101 can write down every map you walk into. On Windows, close the launcher. Then open PowerShell and start the
launcher from there with these two lines, putting in the path of your own copy:

```powershell
$env:ADMG_PRESENTATION_TRACE = "$HOME\maps.csv"
& "C:\path\to\ADMG-101\Launcher\ADMG101.Launcher.exe"
```

Play until you're in the room you want to redraw, and close the game. Your user folder (`C:\Users\<you>`) now has
`maps.worlds.csv`, which opens in any spreadsheet program. Each map has a few rows, and all you need is in the first
one. For Link's bedroom it starts like this:

| frame | world | revision | chunk | layer | width | height |
|---|---|---|---|---|---|---|
| 8434 | game:room/house_interiors_2.links_house_bedroom | 5cbd442965a2567e | game:room/house_interiors_2.links_house_bedroom/bottom | Base | 15 | 10 |

`world` is the map's name. `width` and `height` are its size in squares of 16 by 16 pixels, so this room is 240 by 160
pixels.

**In the Pokémon games, take 15 off the width and 14 off the height.** They keep a border around each map, and it's
counted here: Oldale Town is 20 by 20, and the file says 35 by 34. The scene's top left corner is still the map's own,
without the border.

The launcher does this only when you start it that way. The file is replaced each time you start a game, so note the
name and size down. There is also a `maps.csv`, which you don't need.

## Set up the project

Make a new Godot project and turn off texture smoothing, so the pixels stay sharp: in **Project > Project Settings >
Rendering > Textures**, set **Default Texture Filter** to **Nearest**.

Pick an ID for your mod, such as `redrawn-bedroom`. It can have letters, digits, dots, hyphens and underscores, but no
spaces. Then make two folders in your project:

- `mods/redrawn-bedroom`, with your own ID, spelled exactly the same, in place of `redrawn-bedroom`, holds everything
  you make in Godot. ADMG-101 only takes scenes from a folder with that path, so two mods can't overwrite each other's
  files.
- `package` holds the files that go to players.

```text
redrawn-bedroom/
  project.godot
  mods/redrawn-bedroom/
    bedroom.tscn          the scene
    tiles.tres            its tile set
    tiles.png             the art
  package/
    mod.json              the mod's name and version
    world_content.json    which map the scene is for
    bedroom.pck           your scene and art, exported from Godot
```

## Paint the room

Make a scene with a **Node2D** at its root. That's how ADMG-101 knows it's flat: a scene with a Node3D at its root is
shown in 3D. The root's origin is the top left corner of the map, and one pixel in Godot is one pixel in the game.

**Trace over the game's room.** This works for a room one screen wide, like this one.

1. In the launcher, on the game's **Configuration** tab, turn off **Widescreen**. It applies the next time you start the
   game. Then the picture is 240 of the game's pixels wide, however large the window is.
2. Start the game and take a screenshot of the room (Windows+Shift+S on Windows). If a redrawn room is shown, press F9
   first. Crop it to the game's picture.
3. Put it in the scene as a Sprite2D. In the Inspector, turn off **Offset > Centered**, set **Transform > Position** to
   0, 0 and set both numbers of **Transform > Scale** to 240 divided by the screenshot's width.
4. Keep it last in the scene's list of nodes and make it half see-through with **Visibility > Modulate**, so you see it
   over what you paint.

**Make the first layer and its tiles.** Godot's page on [tile
sets](https://docs.godotengine.org/en/4.7/tutorials/2d/using_tilesets.html) shows this with pictures.

1. Draw your tiles in one PNG, 16 by 16 pixels each, and put it in your mod's folder.
2. Add a **TileMapLayer** to the scene. In the Inspector, give its **Tile Set** a new TileSet, click it to open it and
   check that **Tile Size** is 16 by 16.
3. Open the **TileSet** panel at the bottom of the editor and drag the PNG onto the list at its left. Answer **Yes**
   when Godot offers to make the tiles.
4. In the Inspector, open the menu beside the tile set and save it as `tiles.tres` in your mod's folder. Your other
   layers can load it from there.

**Paint.** Add a TileMapLayer for each kind of thing and give each one `tiles.tres`. Select a layer, open the
**TileMap** panel at the bottom, click a tile and paint with it. Godot's page on [tile
maps](https://docs.godotengine.org/en/4.7/tutorials/2d/using_tilemaps.html) explains the panel's tools. These are the
example's layers:

```text
Bedroom (Node2D)
  Outside
  Floor
  Walls
  Rugs
  Doors and windows
  Furniture
  Bunting
```

When you're done, delete the screenshot from the scene and from the project's files, or it ends up in your mod.

Three things to watch for:

- **Keep to the game's layout.** Link is still stopped by the table where the game has one, even if you painted bare
  floor there.
- **Paint past the edges.** Where the scene has nothing, the player sees black. In widescreen they see 2 squares past
  each side of this room, and the layer `Outside` covers more than that. In games that keep the player in the middle of
  the screen, such as the Pokémon games, paint 9 squares past the map on the left and right and 5 above and below.
- **The game's sprites stay.** The game draws people, items and some of the scenery as sprites, and they're shown over
  your scene. In this room that includes the blanket on Link's bed and the top of the doorway, so the example leaves
  them out and matches its colors to them. To find them in your room, install the mod with only the floor painted: what
  still shows over it is sprites.

## Put something in front of the player

Link walks over everything you've painted so far. For roofs, treetops or bunting, he has to go behind. Put those things
on a layer of their own. Here it's the layer `Bunting`. If you need several layers, put them all below one plain Node2D.
The next step tells ADMG-101 its name.

## Tell ADMG-101 where it goes

`package/world_content.json` joins the scene to the map:

```json
{
  "pack": "bedroom.pck",
  "scenes": [
    {
      "scene": "res://mods/redrawn-bedroom/bedroom.tscn",
      "world": "game:room/house_interiors_2.links_house_bedroom",
      "front": "Bunting"
    }
  ]
}
```

- `pack` is the name of the file you export in the next step.
- `scene` is the scene's path in Godot.
- `world` is the name you found in `maps.worlds.csv`.
- `front` is the layer or node drawn in front of people. If it's below another node, give both, without the root:
  `Town/Roofs`. The node above it has to be a plain Node2D, not a layer or a sprite. Leave the line out if nothing goes
  in front.

Add an entry to `scenes` for each map you redraw. One scene can also cover several maps that the player walks between
without a door. The wiki's page on [world content packs](https://github.com/ADMG-101/admg-101/wiki/World-content-packs)
covers that and every other setting.

`package/mod.json` says what the mod is. Its `id` is the ID you picked, the same as in the path of your scene. `game_id`
is the game it's for: the wiki's
[list](https://github.com/ADMG-101/admg-101/wiki/World-content-packs#which-games-have-maps-to-redraw) has the one for
each game. Leave
`minimum_recomp_version` as it is, and put your own words in the rest.

```json
{
  "id": "redrawn-bedroom",
  "game_id": "minish-cap",
  "display_name": "Redrawn bedroom",
  "version": "1.0.0",
  "authors": ["Your name"],
  "minimum_recomp_version": "0.1.0",
  "short_description": "Link's bedroom, redrawn as a Godot scene."
}
```

## Export and install it

1. In Godot, open **Project > Export**. The example has a preset called `Mod`. In your own project, choose **Add… >
   Windows Desktop** and leave its settings as they are.
2. Click the preset. Godot may say in red that export templates are missing. That only matters for exporting a whole
   game.
3. Click **Export PCK/ZIP…** at the bottom and save the file as `bedroom.pck` in the folder `package`.
4. Make a ZIP of the three files in `package`.
5. In the launcher, open the game's page and its **Mods** tab, click **Install ZIP…** and choose your ZIP.

The game starts with your scene shown, unless you last used F9 to switch to the game's own picture. The choice is kept.

**To try a new version,** export and make the ZIP again. Uninstall the old one on the **Mods** tab, then install the new
ZIP.

## If it doesn't show

- **The game's own room is shown.** Press F9. If that changes nothing, look in the game's logs. On the **Mods** tab,
  click the folder button (**Open the mods folder**). The folder `logs` is beside that one. Open the newest file that
  starts with `host` and the newest that starts with `godot`, and search both for your mod's ID.
- **The logs show no error.** Compare `world` with the name in `maps.worlds.csv`.
- **The room is black, or the picture is in the wrong place.** Select the scene's root and check that its position is 0,
  0. The map's top left square has to be the square at 0, 0 in your layers.
- **Link walks over something he should go behind.** Check that `front` is spelled exactly as the layer is in Godot. The
  `godot` log says so if there's no such layer.
