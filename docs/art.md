# Art: assets to find

A shopping list for the graphics pass, in the same style as [audio.md](audio.md). Fill in **Have it?** as you go, and add every source to [credits.md](credits.md).

**Asset freeze: Tue 1 Dec.** Get the **Must** rows first. **Should** and **Nice** are only worth it if they're quick to find.

## Before you search: style and budget

**Match the realistic look you already have.** The truck, the Mixamo zombie and the ambientCG road/dirt textures are all realistic. Cartoon low-poly packs (bright flat colours) will clash with them. Two looks work:
- **Realistic-lite:** low-to-mid poly models with real photo textures. This is the safest match.
- **Stylised but muted:** low-poly models recoloured to dusty, desaturated tones. This is fine if you commit to it for everything new.

**Mobile budget (Samsung A13, which CA2 found was GPU-bound):**

|                                          | Target                                                                                                                                                                     |
|------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Props (signs, barrels, rails)            | Under 1–2k triangles each                                                                                                                                                  |
| Larger pieces (trees, wrecks, buildings) | Under 5k triangles each                                                                                                                                                    |
| Textures                                 | 512–1024 px. Android import is already capped at 1024. Share one atlas or material per biome where you can.                                                                |
| Transparency                             | Avoid alpha-cutout foliage up close and in large numbers. Overdraw is what costs the most on this phone. Prefer solid low-poly tree crowns, or billboards in the distance. |
| Formats                                  | FBX, or glTF with a converter. PNG/JPG textures. Avoid packs that are 4K-only.                                                                                             |

**Where to look (free, game-safe licences):**
- **ambientCG**: CC0 PBR ground and road textures. You already use it, so new textures will match.
- **Poly Haven**: CC0 models, textures and HDRI skies. Realistic, but check the triangle counts.
- **Kenney** and **Quaternius**: CC0 low-poly packs. Easy to use, but they need recolouring to fit the realistic look.
- **Poly Pizza**: searchable low-poly models with mixed CC0/CC-BY licences. Check each one.
- **Sketchfab**: filter by *Downloadable* and a CC licence. This is where your truck came from. Check triangle counts and credit CC-BY authors.
- **Unity Asset Store**: free packs, which also work with the Package Manager.

## 1. Obstacles (both biomes): Must

These replace the grey boxes. Keep the sizes close to the current prefabs so collisions and ramps still work.

| Replaces                          | What to look for                                                         | Notes                                                                                 | Have it?                |
|-----------------------------------|--------------------------------------------------------------------------|---------------------------------------------------------------------------------------|-------------------------|
| `wall` (cube + barrels)           | Concrete jersey barrier / road block, or a row of oil drums              | Should read clearly as "can't pass"                                                   | jersey                  |
| `gap1` (two grey cubes)           | Two abandoned/wrecked cars with a gap between them                       | The single best fit for a zombie road. 2–3 car variants means it can be reused a lot. | unity car package       |
| `ramp` / `ramp & container` slope | Wooden ramp, dirt mound, or a car-transporter trailer with its ramp down | It must look like you can drive up it. The current slope is a grey cube.              | yes                     |
| Slow areas                        | Oil slick decal, gravel patch, or puddle                                 | A flat decal or quad is enough                                                        | no                      |
| Telephone pole (cubes)            | Wooden utility pole with a cross-arm                                     | Simple model, used in both biomes                                                     | already detailed enough |

## 2. Desert biome (current): Should

| Item                      | What to look for                                    | Notes                          | Have it?                                                            |
|---------------------------|-----------------------------------------------------|--------------------------------|---------------------------------------------------------------------|
| Roadside rocks / boulders | 3–4 rock variants                                   | Breaks up the flat ground      | kyle's rock pack                                                    |
| Dead trees / dry shrubs   | Leafless trees, tumbleweed, cactus                  | Solid meshes, not alpha cards  | kyle's rock pack                                                    |
| Wrecks beside the road    | Rusted car shells, tyres, burnt-out bus             | Sells the apocalypse mood      | low poly tires                                                      |
| Signs                     | Faded speed limit, "Next services 80 km", billboard | See section 5                  | no                                                                  |
| Sky                       | Hot, hazy sky (HDRI or gradient)                    | Replaces the default Unity sky | goegap. Try and check if background details does not break illusion |

## 3. Rural biome (new): Must, then Should

The look you described: green and grassy, few buildings, road furniture.

### Ground and road (Must)
| Item                   | What to look for                                                               | Notes                                                                                           | Have it?           |
|------------------------|--------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------|--------------------|
| Grass ground texture   | Tileable grass/meadow, ambientCG "Grass" sets                                  | Replaces the dirt material on the terrain planes. Pick one that tiles without obvious repeats.  | ambientCG Grass004 |
| Rural road texture     | Narrower, more worn asphalt with a faded centre line, or one with grass verges | You could reuse Road009B tinted greyer                                                          | reuse, for now     |
| Verge / roadside strip | Gravel or dirt edge texture                                                    | Optional blend between road and grass                                                           | aCG Ground 037     |

### Greenery (Must)
| Item               | What to look for                                    | Notes                                                                | Have it?                                                                                                                                       |
|--------------------|-----------------------------------------------------|----------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------|
| Trees              | 3–4 deciduous tree variants (oak or beech shapes)   | Solid crowns or a few large leaf cards. **Not** dense alpha foliage. | Free Trees (Darth_Artisan): Oak, Poplar, Fir, Palm. 0.9–2k tris, one shared material, darkened. Polygon Trees leafy trees removed (too heavy). |
| Distant tree line  | Low-poly tree clump, or a tree-line billboard strip | Fills the horizon cheaply                                            | Free Trees at larger scale, or sprites from treeline.png                                                                                       |
| Hedgerows / bushes | Box hedge segments and round bushes                 | Hedges line both sides, so they're great for a rural feel            | no                                                                                                                                             |
| Grass tufts        | A few small grass clumps                            | Only a few near the road. Skip them if they cost too much.           | no                                                                                                                                             |

### Road furniture (Must)
| Item         | What to look for                                   | Notes                                                                    | Have it?  |
|--------------|----------------------------------------------------|--------------------------------------------------------------------------|-----------|
| Guard rails  | Steel W-beam guard rail segment, with an end piece | Tile along the road edge. Could also work as an obstacle in some chunks. | yes       |
| Fences       | Wooden post-and-rail fence and a farm gate         | Field boundaries                                                         | no        |
| Road signs   | Bend warning, speed limit, town name, give way     | See section 5                                                            | no        |
| Marker posts | White/black reflective roadside posts              | Cheap, and they really sell the "road" look                              |           |

### Buildings, kept few (Should)
| Item             | What to look for                           | Notes                        | Have it?                           |
|------------------|--------------------------------------------|------------------------------|------------------------------------|
| Farmhouse        | Small cottage or farmhouse                 | 1–2 placed far from the road | cut (01-12), can be replaced later |
| Barn             | Barn and/or a grain silo                   | A strong rural silhouette    | yes                                |
| Small structures | Bus shelter, phone box, stone wall section | Roadside detail              |                                    |

### Rural-specific obstacles (Should)
| Item                            | What to look for                    | Notes                                | Have it?                      |
|---------------------------------|-------------------------------------|--------------------------------------|-------------------------------|
| Hay bales                       | Round or square bales               | Could be the rural version of `wall` | no                            |
| Abandoned tractor               | Tractor or trailer                  | Could be the rural version of `gap1` | could be taken from cars pack |
| Fallen tree                     | Trunk lying across part of the road | A good blocker                       | in Polygon trees, use branch  |
| Livestock fencing / cattle grid | Optional                            | Nice extra                           | no                            |

### Sky and mood (Must)
| Item         | What to look for               | Notes                                                      | Have it?              |
|--------------|--------------------------------|------------------------------------------------------------|-----------------------|
| Overcast sky | Cloudy/grey HDRI or a gradient | A grey, gloomy countryside suits zombies better than sunny | yes                   |
| Fog colour   | No asset needed                | Pale grey-green fog hides the edge of the world            | make optional setting |

## 4. Transition between biomes: Nice

| Item                | What to look for                      | Notes                                             | Have it?                                                                |
|---------------------|---------------------------------------|---------------------------------------------------|-------------------------------------------------------------------------|
| "Welcome to …" sign | Town or county boundary sign          | Shows the moment the player enters the rural area | no                                                                      |
| Bridge / overpass   | A simple bridge the road passes under | Hides the swap between biomes                     | none suitable found. Option for rockface + tunnel upon download request |

## 5. Signs: one approach for both biomes

Instead of finding lots of sign models, get **one sign-post model** and a few **sign face textures** (or make them yourself). The textures can be swapped per biome. Ideas that add character:
- "ROAD CLOSED", "EVACUATION ROUTE →", "QUARANTINE ZONE" (zombie story)
- Speed limit, sharp bend, falling rocks, deer/cattle crossing (realism)
- A billboard with a faded ad (desert)

## Suggestions

- **Reuse across biomes with materials.** Wrecked cars, barriers, poles and sign posts can appear in both biomes with different textures or tints. This keeps the asset count, memory and draw calls down.
- **Spawn scenery the way you spawn poles.** Roadside props can reuse the existing pole pooling (`telephonePolePool`): one pool per biome set, which fits the biome system.
- **One shared material per biome.** If a pack comes with a texture atlas (Kenney and Quaternius often do), keep it. Dozens of small materials hurt the A13 more than polygon count does.
- **Check the performance cost after the import, not before.** The CA3 performance page needs a before/after: capture frame time, batches and memory on device once the new assets are in.
- **Credit as you go.** Note the licence for every asset in [credits.md](credits.md), especially CC-BY ones, which need the author's name.
