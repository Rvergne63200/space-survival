---
tags: [jeu-colonie, fonctionnalite, interfaces, hud]
---

# Minimap

`MinimapUI`, sur le GameObject HUD, éléments `minimap` de `Hud.uxml`, dossier `Scripts/Behaviours/UI/Map`.

- Ronde, en haut à droite. Elle tourne avec la vue : ce qui est devant le joueur est en haut, et un « N » rouge suit le bord pour indiquer le nord.
- **Rendu** : stylisé comme la carte du [[Panneau de contrôle]] (`MapUtility`, partagé avec `NetworkMapElement`), sans le réseau électrique. Relief en teintes avec ombrage et courbes de niveau tous les 4 m (lignes vectorielles lissées, `MapUtility.DrawContours`), grille tous les 25 m, contours des bâtiments et couloirs (bleu) et des objets posés (orange), vus de dessus.
- **Tuile** : le relief est calculé depuis la seed sur un carré de `tileFactor` (3) × `radius` de côté, en `topographyResolution` (256) pixels. Il est recalculé quand le joueur s'approche de son bord. L'élément `minimap-image` est déplacé et tourné autour du joueur. Les contours sont recollectés toutes les `refreshInterval` (1 s).
- **Lecture du relief** (2026-12-01, `MapUtility.TopographyOptions`, section Relief de `MinimapUI`) :
  - les hauteurs du sol sont lissées sur `reliefSmoothing` (6 m, deux flous en boîte) : le relief fin ne dessine plus d'ombrage ni de courbes qui ondulent ;
  - les rochers du décor d'au moins `minRockHeight` (2 m) avec un collider (enfants d'un `DecorSpawner`, donc des chunks chargés) font partie du relief : chaque collider est lancé de haut en bas sur les pixels sous lui. Les petits rochers sans collider n'y sont pas ;
  - la teinte couvre au moins `minTintRange` (20 m) de dénivelé, calculé sur le sol seul : une zone presque plate garde une seule teinte, les rochers prennent la teinte haute ;
  - `DecorSpawner.RocksChanged` (rochers posés sur un chunk, ou retirés sous une construction) fait redessiner la tuile après `rockRefreshDelay` (0,5 s) si la zone la touche.
  - **En arrière-plan** (2026-12-02, [[O08 - Performances des canyons|O08]]) : une tuile coûtait environ 105 ms sur le fil principal (un freeze à chaque redessin, donc à chaque chunk qui posait ses rochers). `MapUtility.TopographyBuild` calcule les hauteurs et leur lissage dans une tâche, les sommets des rochers par un lot de rayons dans un job (`RaycastCommand`, un rayon pour 2 × 2 pixels), puis les pixels et les courbes de niveau dans une seconde tâche ; `MinimapUI` l'interroge à chaque frame et garde l'ancienne tuile affichée jusque-là, une tuile à la fois. Reste sur le fil principal : la préparation des rayons (quelques ms dans un canyon) et l'envoi de la texture. La carte du panneau de contrôle garde l'appel synchrone `FillTopography`.
  - La carte du [[Panneau de contrôle]] n'utilise pas ces options.
- Une flèche jaune au centre représente le joueur. Le rayon affiché (`radius`) est fixe et réglable dans l'Inspector (50 m, sur le prefab `UI`). Légèrement transparente (`opacity` 0,8 dans `Game.uss`). Fond plus clair et plus transparent que la carte du panneau de contrôle (`lowColor`, `highColor`, `backgroundAlpha` 0,5, et fond du cercle à 25 %), lignes et contours inchangés.
- **Biome** : sous l'horloge, le nom du biome où se trouve le joueur (élément `minimap-biome`, mis à jour toutes les 0,25 s par `BiomeAtmosphere.TryGetBiomeAt` : le monde généré, sinon le `SceneBiome` d'une scène faite à la main ; le même biome que celui de l'[[Atmosphère des biomes]]), pour vérifier l'identification des [[Biomes du relief]].
- Elle est masquée sans joueur ou à la mort, le nom du biome aussi.

Voir aussi : [[Horloge]] · [[Interfaces UI Toolkit]] · [[Terrain procédural]]
