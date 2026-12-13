# Custom character assets

- Rogue Hooded uses the model, textures and animations from [Kay Lousberg's KayKit Adventurers](https://github.com/KayKit-Game-Assets/KayKit-Character-Pack-Adventures-1.0/tree/672074b73ba276876a19e8816ecdc5241817ab47) under CC0. Run `blender -b --python Tools/Characters/bake_rogue.py -- /path/to/Characters/gltf/Rogue_Hooded.glb` to bake the mesh clips.
- WyvernWater.bytes and wyvernBadge.bytes are cropped and repacked artwork from [Flare Team's fantasycore](https://github.com/flareteam/flare-game/tree/c641d2ac2801617f6be3e327454de39250d489b9/mods/fantasycore), distributed under [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). Run `python Tools/Characters/wyvern.py /path/to/flare-game` with Pillow to rebuild the atlas.
- The five attack effects come from pixel-vfx-codex. Use `node Tools/PixelVFX/export.cjs /path/to/pixel-vfx-codex attacks`.

See the credits and licenses in Assets/Resources/BossRoom.
