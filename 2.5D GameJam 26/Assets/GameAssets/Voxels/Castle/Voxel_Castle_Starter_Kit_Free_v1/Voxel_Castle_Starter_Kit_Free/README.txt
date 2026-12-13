VOXEL CASTLE STARTER KIT (FREE)  -  v1.0
========================================
by Ters.co (Salah Alrashidi)  -  https://tersco.itch.io

Thanks for downloading! This free kit has 6 game-ready voxel models taken
straight from our two paid packs: 3 from the Medieval Castle & Village Pack
and 3 from the Gothic Vampire Castle & Village Pack. They are the same
quality, scale and file layout as the full packs, so you can try them in
your engine (or your game jam entry) first.


CONTENTS
--------
  VOX/        6 x .vox     MagicaVoxel source models (palette embedded)
  OBJ/        6 x .obj + .mtl, plus the shared textures:
                 palette_medieval.png          colour palette, medieval models
                 palette_gothic.png            colour palette, gothic models
                 palette_gothic_emission.png   emission map (glowing windows,
                                               gargoyle eyes); black elsewhere
  FBX/        6 x .fbx     palette texture embedded (Unity / Unreal / others)
  GLB/        6 x .glb     glTF 2.0 binary, textures (+ emission) embedded,
                           nearest-neighbour sampler (Godot / Blender / web)
  Previews/   Assets/<name>.png   transparent 768x768 render of every model
              contact_sheet.png   overview
              cover_630x500.png
  asset_list.csv           sizes, triangle counts and descriptions
  README.txt / LICENSE.txt


MODELS                     (W x D x H in metres, triangles)
------
  MEDIEVAL
  house_cottage        Cottage                 5.5 x 4.25 x 6.5     2558
  castle_tower_round   Round Tower             5.5 x 5.5  x 18.75   8278
  tree_oak             Oak Tree                4.5 x 4.5  x 6.5     2610

  GOTHIC
  house_crooked_tall   Crooked House (Tall)    5.5 x 5    x 14.75   4760
  gargoyle             Gargoyle Statue         4   x 3    x 6.25    2178
  tree_dead            Dead Tree               6   x 7.5  x 8       2960


SCALE & ORIENTATION
-------------------
  * 1 voxel = 0.25 m (4 voxels = 1 m). Mesh units are metres: import at
    scale 1.0.
  * Y is up in OBJ/GLB/FBX. The front of each model faces +Z (glTF
    convention; -Y in Blender, +Z in Unity).
  * Every model sits on the ground plane (lowest point at y = 0). The pivot
    is the centre of its footprint at ground level (trees: base of the
    trunk).
  * .vox files keep MagicaVoxel's native Z-up axes.
  * Same scale as the full packs, whose castle pieces snap to an 8 m grid.


QUICK START
-----------
  Unity:    drag the FBX (or GLB with glTFast) into Assets. On the texture,
            set Filter Mode = Point and Compression = None for crisp voxels.
  Godot 4:  drop the .glb files into your project (textures and emission
            are embedded). If they look blurry, set Project Settings >
            Rendering > Textures > Default Texture Filter = Nearest. Add
            WorldEnvironment glow for the candle-lit windows.
  Unreal:   import the FBX, then set the texture filter to Nearest.
  Blender:  File > Import > glTF 2.0 (.glb). Set image nodes to "Closest".
  MagicaVoxel: open any .vox to edit or recolour.
  Tip: keep the OBJ textures next to the .obj/.mtl files.


WANT THE FULL SET?
------------------
  Voxel Medieval Castle & Village Pack  -  25 models
    Modular castle kit (walls, gatehouse, towers, keep), tavern, blacksmith,
    windmill, market stall, bridge, trees, props and 3 diorama scenes.
    https://tersco.itch.io/voxel-medieval-castle-village-pack

  Voxel Gothic Vampire Castle & Village Pack  -  30 models
    Spired gothic castle kit, cathedral, crypt, crooked village, haunted
    graveyard, coffins, gargoyles, dead trees, glowing emission map.
    https://tersco.itch.io/voxel-gothic-vampire-castle-village-pack

  Voxel Castle Bundle: Medieval + Gothic  -  both packs, 55 models,
    one consistent scale, at a lower price than buying them separately.
    https://tersco.itch.io/voxel-castle-bundle-medieval-gothic

  The 6 models in this kit are also included in the full packs, so
  nothing you build with them goes to waste.


LICENSE (short version - see LICENSE.txt)
-------
  Free for personal and commercial projects. Credit appreciated, not
  required. Do not resell or re-upload the raw assets.

Questions or requests? Leave a comment on any of our itch.io pages.
