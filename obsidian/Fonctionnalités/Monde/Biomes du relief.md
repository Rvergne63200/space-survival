---
tags: [jeu-colonie, fonctionnalite, monde, terrain]
---

# Biomes du relief

Chaque point du terrain a un biome, **conséquence de la topologie du terrain généré** : la génération ne connaît pas les biomes, ils sont identifiés ensuite ([[Principes de la génération du monde]]). Ils décideront des sols ([[F30 - Biomes|F30]]) et de ce qui est posé au sol ; ils sont affichés sous la [[Minimap]] et règlent la brume et la lumière ambiante ([[Atmosphère des biomes]]).

- `TerrainBiomes.Classify(point, pente)`, dans `Assets/Scripts/Utilities/Terrain/Biomes/`, réglages dans la section `Biomes` de `TerrainShapeSettings`. `TerrainShape.BiomeAt(x, z)` (pente mesurée au mètre) et `ChunkManager.TryGetBiomeAt` donnent le biome d'une position. Nom affiché : `TerrainBiome.DisplayName()`.
- Ce qui est lu : la pente, les masques laissés par les paysages dans le `TerrainPoint` (sable, sédiments, plateau, roche) et la valeur de la carte des régions.
- Ordre des tests :
  - `Dunes` : masque de sable au-dessus de 0,5 ;
  - `DryBed` (lit sec) : masque de sédiments au-dessus de 0,5 (fonds de lacs et lits de rivières secs) ;
  - `Canyon` : masque `canyon` au-dessus de 0,5 (fond, talus et parois d'un canyon creusé dans un plateau, 2026-11-30) ;
  - `Cliff` (falaises) : pente de 35° ou plus ;
  - `Plateau` : masque de plateau de 0,85 ou plus ;
  - `Talus` : bord d'un plateau sous son sommet (masque de plateau au-dessus de 0,05) : paliers et pentes entre les falaises ;
  - `Canyon` aussi : dans les hautes terres (carte des régions au-delà de la ligne des plateaux et de leur bord) sans plateau ;
  - `CraterRim` (rebord de cratère) : masque de roche au-dessus de 0,35 hors des plateaux ;
  - `Foothills` (piémont) : bande de 0,06 de la carte des régions sous la ligne des plateaux ;
  - `Hills` (collines) : pente de 9° ou plus ;
  - `Plains` (plaines) sinon.
- Masque `crater` (`TerrainCraters`) : la fraîcheur du cratère jusqu'à son rebord, puis décroissant jusqu'à 1,5 rayon (éjectas proches) ; il sert aux sols. `TerrainBiomes.FoothillsDepth` dit où un point est dans la bande du piémont (0 côté plaine, 1 au pied des hautes terres).
- Mesuré sur un échantillon de 4 km (seed 1234, 2026-11-30, plateaux de 100 m et canyons au profil d'`Exemple_01`) : plaines 32 %, piémont 20 %, canyon 11 %, talus 10,5 %, plateau 10 %, dunes et lits secs 6 % chacun, falaises 2 %, collines 2 %, rebords de cratères 0,6 %.

Voir aussi : [[Terrain procédural]] · [[00 - Index Biomes]] · [[Minimap]]
