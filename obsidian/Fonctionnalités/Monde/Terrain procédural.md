---
tags: [jeu-colonie, fonctionnalite, monde, terrain]
---

# Terrain procédural

## ChunkManager (singleton, scène Monde)
- Grille de chunks de `chunkSize` (64 m). Les chunks situés à moins de `generationDistance` (5 dans `0_World`) de celui du joueur sont chargés, soit une grille de 11×11. Ce calcul n'est refait que quand le joueur change de chunk.
- Les chunks éloignés sont **désactivés**, et réactivés au retour. Au-delà de `generationDistance + destroyMargin` (2 chunks de plus), ils sont **détruits** avec leur `TerrainData` pour libérer la mémoire. Au retour, ils sont régénérés à l'identique : relief tiré de la seed, aplanissements rejoués, et objets restaurés par le `SaveManager`, qui garde leur état (`UnloadObjects`).
- Les chunks chargés sont reliés à leurs voisins (`Terrain.SetNeighbors`, vérifié à chaque frame dans `LateUpdate`, auto-connexion Unity désactivée), ce qui évite les fissures de LOD vues de loin.
- La seed (entière) et les réglages `TerrainShapeSettings` (champ `shapeSettings`, vide = l'asset `Resources/Terrain/TerrainShape`) donnent un `TerrainShape` (voir plus bas), créé au `Start`. Le terrain est continu et déterministe. La seed de la scène ne sert qu'aux nouvelles parties : une partie sauvegardée garde sa seed. Les sauvegardes faites avec l'ancienne génération (Perlin) n'ont plus le même relief.
- `ToReplace` : le joueur et les transforms configurés sont replacés sur la surface quand leur chunk a fini de se générer. Le point le plus bas de leurs colliders solides (pieds du joueur) est posé 5 cm au-dessus de la surface (`ChunkManager.ReplaceObject`, `PivotHeightAboveBottom`) ; sans collider, c'est leur pivot. Le joueur est fourni par `PlayerManager` (`ev_spawnPlayer`), et la référence est mise à jour à chaque respawn.
- `AddTerrainEdit` : aplanissement sous une construction (voir [[Terrain sous les constructions]]), appliqué aux chunks chargés, enregistré et rejoué à la génération des autres. Il retire aussi les rochers du décor à sa portée ([[Objets du décor]]).
- Gizmos de debug : chunks générés et chargés.

## TerrainGenerator (sur le prefab `Chunk`)
- Duplique le `TerrainData`. Le terrain utilise le shader `Terrain/World UV Standard` : les textures sont positionnées depuis la position monde, donc continues entre les chunks.
- Le `TerrainData` dupliqué est `Assets/Terrain/0_TestTerrain.asset` (prefab `Chunk`). Il a 5 calques (2026-11-30) : `Ground_Rust` (rouille), `Ground_Dust` (rouille sombre, poussière de basalte), `Ground_Ochre` (ocre-sable), `Ground_Sediment` (sédiments pâles), `Ground_RockWall` (roche nue). Au-delà de 4 calques, le terrain est rendu en deux passes (shader `AddPass`). Textures des sols raccordables de 16 m, presque uniformes à nuances douces (réglages `PATCH` et `NUANCE`), couleur et normal map dans `Assets/Terrain/Textures/`, générées par `ArtPipeline/Blender/ground_build.py` (`GROUNDS`).
- **Sols par biome** (`TerrainGrounds.Generate`, dans `Biomes/`, en asynchrone, en parallèle du relief ; réglages `grounds` et `groundResolution` du `TerrainGenerator`). Choix de l'utilisateur (2026-11-30), première passe à reprendre biome par biome :
  - chaque texel prend le sol de son biome ([[Biomes du relief]]) : plaines, plateaux, talus, falaises et canyons = Rust ; piémont et collines = Rust nuancé de Dust (10 à 45 % selon un bruit de 90 m ; sur le piémont, de plus en plus vers les hautes terres, pour que son bord côté plaine ne se voie pas) ; rebords de cratères = Dust ; lits secs = Sediment ; dunes = Ochre ;
  - la poussière remplit aussi les cratères (masque `crater`) ;
  - transitions par un flou de 4 texels (deux passes), calculé avec une marge autour du chunk : les bords coïncident avec ceux des voisins ;
  - puis la roche nue `Ground_RockWall` monte de 36° à 46° de pente (comme dans `Exemple_01`) ;
  - calques trouvés par leur nom ; carte de 64 × 64 texels par chunk (1 m) ; rien n'est sauvegardé ;
  - coût : environ 6 700 points du relief par chunk, sur un thread de fond ; les aplanissements des constructions ne repeignent pas le sol.
- **Anti-répétition** (`TerrainWorldUVSplatmapCommon.cginc`, `HexSetup` / `HexDiffuse` / `HexNormal`) : chaque calque est lu en *hex tiling*. Le plan est découpé en cellules hexagonales (`HEX_CELL` = 0,5 cellule par tuile, soit environ 9 m pour `Ground_Rust`), chacune avec un décalage et une rotation aléatoires, fondues entre elles (`HEX_EXPONENT` 4) en favorisant l'échantillon le plus contrasté (`HEX_CONTRAST`). La normal map est tournée avec sa cellule. Coût : 3 lectures au lieu d'une par texture.
- **Projection triplanaire** (`TriplanarSetup` / `TriplanarDiffuse` / `TriplanarNormal`) : sur les pentes, chaque calque est aussi projeté depuis les côtés (plans ZY et XY, à la même échelle), pour que la texture ne s'étire plus sur les falaises. Les trois projections, chacune en hex tiling, sont fondues selon la normale de la surface (`TRIPLANAR_SHARPNESS` 4). La normale vient de la normal map du terrain, donc seulement en mode instancié (`drawInstanced`, le cas des chunks), sinon projection du dessus seule. La normal map est appliquée dans l'espace monde, puis ramenée dans le repère de la surface. Une projection n'est lue que là où son poids n'est pas nul, et un calque absent du pixel n'est pas lu : sur un sol plat, le coût est celui d'avant.
- Le rendu lointain (au-delà de `basemapDistance`, 1000 m) utilise la base map d'Unity, sans ces deux corrections.
- Il calcule la heightmap (résolution `size+1`, soit 1 m, hauteur max 1024) **en asynchrone** (`Task.Run`) avec le `TerrainShape` reçu de `ChunkManager` (`Initialize(coord, shape, size)`), rejoue les aplanissements, puis émet `ev_OnTerminateGeneration` (écouté par `DecorSpawner`, les rochers du décor). `Shape` et `Origin` donnent le relief et le coin du chunk aux étapes suivantes.
- `ChunkManager.GeneratedHeightAt(x, z)` donne la hauteur générée en une position du monde, chargée ou non (sans les aplanissements). La carte du [[Panneau de contrôle]] et la [[Minimap]] s'en servent pour le relief ; `MapUtility` échantillonne les colonnes en parallèle (environ 50 ms pour une tuile de minimap de 256 × 256, contre 0,4 s sur un seul cœur).

## Forme du relief (`Assets/Scripts/Utilities/Terrain/`)
- `TerrainShape` : fonction pure de la position, de la seed et des réglages (déterministe, utilisable depuis plusieurs threads). Elle applique dans l'ordre les paysages (`ITerrainFeature`) à un `TerrainPoint` et rend un `TerrainSample` (hauteur, sable, sédiments, roche). Environ 6 µs par point. `SampleRelief` rend le point avec ses masques, `BiomeAt(x, z)` son biome ([[Biomes du relief]]).
- Un fichier par paysage dans `Features/`, avec sa section de réglages :
  - `TerrainRegions` : carte des régions sur environ 3 km (bas = bassins de sable, milieu = plaines, haut = plateaux) et position déformée pour les grandes formes ;
  - `TerrainPlains` : plaines à 120 m, ondulation douce et groupes de collines ;
  - `TerrainPlateaus` : plateaux de 100 m (60 m avant le 2026-11-30), falaises extérieures en 4 paliers, coupés par des canyons au profil de la scène `Exemple_01` (2026-11-30) :
    - réseau : lignes de zéro d'un bruit de 1 200 m déformé (comme avant) ; distance à la ligne estimée par valeur / gradient dans l'espace déformé ;
    - profil en mètres depuis la ligne : fond plat de 45 à 110 m de demi-largeur (bruit de 700 m) au niveau des plaines, talus de 8 à 14 m (méthode de [[07 - Habillage des falaises]] : ~37° en haut, plat au pied, bruit de 150 m), puis une seule paroi de 65° (55° jusqu'au 2026-11-30 : trop douce pour les pans de rochers presque droits) jusqu'au sommet, arrondie sur 6 m ;
    - masque `canyon` (fond, talus et parois), roche sur les parois, et géométrie du canyon pour son habillage : `canyonFloor`, `canyonTop` (hauteurs du fond et du plateau), `canyonOffset` (distance au pied du talus, négative sur le fond), `canyonTalus` (longueur du talus) ([[Objets du décor]]) ;
    - les parois dépassent 70° sur environ 3 % des canyons (l'estimation de distance se comprime par endroits ; `Exemple_01` a des parois aussi raides) ; essais écartés : gradient dans l'espace du monde (22 % au-dessus de 70°), projection sur la ligne par pas de Newton (sauts entre deux lignes près des embranchements, marches dans les parois) ;
    - coût : ~11 µs par point sur les plateaux, ~7 µs ailleurs ;
  - `TerrainDunes` : bassins de sable 16 m plus bas, dunes dans le sens du vent (face douce au vent, face raide sous le vent) ;
  - `TerrainDryLakes` : fonds de lacs plats ; `TerrainDryRivers` : lits de rivières sinueux dans certaines zones de plaine ;
  - `TerrainCraters` : cratères sur 3 échelles de cellules (900, 260, 70 m), cuvette à fond plat, rebord et éjectas.
- `TerrainNoise` : bruit de gradient avec seed (16 directions tirées par hachage), fBm et bruit en crêtes.
- Les masques sable / sédiments / roche / cratère servent aux biomes, et par eux aux calques de sol ([[F30 - Biomes|F30]]).
- Aperçus dans l'éditeur : `Tools > Terrain Preview` (carte de 4 km, rendus 3D d'1 km : vue haute, vue à hauteur d'homme, et vue à 15 m de la pente la plus raide, dans le dossier temporaire `%TEMP%/SpaceSurvival/TerrainPreview`, jamais dans le projet), avec les réglages de l'asset.

Voir aussi : [[Objets du décor]] · [[Sauvegarde]]
