---
tags: [jeu-colonie, instructions, generation]
---

# 07 - Habillage des falaises

Méthode validée par l'utilisateur le 2026-11-26 sur la scène de référence `Assets/Scenes/Examples/Exemple_01.unity` (terrain fait main de 1 km, canyons de 70 à 110 m) : d'abord un exemple arrangé à la main par l'utilisateur, puis la même règle appliquée sans retouche à tout le terrain. À reproduire telle quelle dans la génération procédurale ([[04 - Placement des rochers]], [[06 - Talus et éboulis]]).

## Règles générales
- **Peu de pièces, très grandes.** Une paroi est faite de grands pans pleine hauteur, pas d'un empilement de blocs (essai à 2 rangées + remplissage + 229 éboulis jugé « trop chargé »).
- **Aucun chevauchement entre modèles** : test réel d'interpénétration (part des sommets d'un modèle à l'intérieur du collider de l'autre ≥ 2 %, rayon avec faces arrière), jamais une simple distance. En cas de conflit : rétrécir la pièce, sinon l'abandonner. Un trou vaut mieux qu'un chevauchement.
- **Jamais** de `Rock_Scree` ni de `Rock_Slab` ; jamais de petits rochers ni de `Rock_Giant` collés à mi-paroi (ils font « collés au mur »).
- Tout est tiré de la seed et de la position ; les cartes viennent de la heightmap seule ([[02 - Cartes d'analyse du relief]]).

## Cartes utilisées
- Pente (différences finies) ; paroi = pente > 45° (talus 40°).
- Sol local = minimum de hauteur à ±25 m ; crête = maximum sur 40 m vers l'intérieur de la paroi ; sol au pied = minimum sur 40 m vers l'extérieur ; hauteur de paroi Hw = crête − sol.
- Espace libre devant une paroi : distance vers l'extérieur avant que le terrain remonte (largeur du canyon).
- Distance à la paroi : transformée de distance (chanfrein, 2 passes).

## 1. Talus (modifie la heightmap)
- Sources : paroi (> 40°) dont la hauteur au-dessus du sol local dépasse Ht = 8 + 6·Perlin(x·0,025, z·0,025) m.
- h = max(h, sol + Ht·(1 − d/R)^1,6) avec R = Ht/0,62·1,3 (~37° en haut, plat au pied), surplus plafonné à 14 m, flou 3×3. Nul autour des structures.
- Pentes restées nues : couche de terrain de roche (`Ground_RockWall`) peinte de 36° à 46° de pente dans `Exemple_01`. En jeu (2026-12-02) : 34° à 54°, seuil décalé par un bruit et flouté, car une ligne nette en haut du talus est laide là où aucun pan ne couvre la paroi.

## 2. Pans (Rock_Eroded_04-06)
- Points candidats : paroi > 45° à mi-hauteur (|h − (sol + Hw/2)| < 8 % Hw), Hw ≥ 12 m ; parcourus dans un ordre tiré de la seed ; modèle au hasard parmi les trois.
- **Taille** : hauteur = 1,25·Hw (×0,95-1,05) ; largeur = hauteur × 0,9-1 ; profondeur réduite pour que l'avant ne dépasse pas min(40 m, 30 % de l'espace libre) (sinon un pan barre un canyon étroit).
- **Position** : pivot sur la paroi (0 à 3 m en retrait) ; sommet = crête −1 à +3 m, donc base ≈ sol − 0,25·Hw (enterrée).
- **Rotation** : face avant (+Z Unity) vers la normale extérieure ±20°, penchée de 3 à 16° vers la paroi (la heightmap a ~65° de pente : un pan droit laisse le terrain passer devant sa base et fait surplomb en haut).
- **Contrôles** : pas de chevauchement (rétrécir la largeur par pas de 10 % jusqu'à 60 %, sinon abandon) ; base enfoncée (moins de 10 % des sommets du bas au-dessus du sol) ; un pan ne dépasse pas le **sommet** du plateau de plus de 1,5 m (sinon le descendre ; sur une terrasse dominée par une autre paroi, il peut dépasser : il cache la paroi suivante).
- Repère : l'arrangement de l'utilisateur = pans de 100 à 110 m de haut, pivot sur la paroi, base 14 à 27 m sous le sol, penchés de 13 à 16°, roche en moyenne 18 m devant le mur de la heightmap.

## 3. Comblement des gros trous
- Trous = amas (grille 3 m, voisinage 8) de points de paroi > 45° non cachés par la roche (rayon de 70 m tiré le long de la normale). Seuls les trous ≥ 300 m² sont traités ; les autres restent (« quelques trous, pas trop gros »).
- À chaque pas : le point découvert le plus entouré d'un gros trou ; essais du plus grand au plus petit : pan pleine hauteur (1,25 / 1,0 / 0,8 × Hw), puis bloc `Rock_Eroded_01-06` centré sur le point (0,7 / 0,5 / 0,35 × Hw), 4 positions décalées de ±10 m le long de la paroi ; accepté sans chevauchement et base enfoncée (≥ 60 % des sommets du bas sous le terrain).
- Résultat de référence : 61 % des pentes > 45° cachées, plus grand trou restant ~4 000 m² (couloirs entre deux pans).

## 4. Éboulis en cônes
- Pas de semis régulier : quelques blocs épars au pied (surtout géants et grands), et **un cône par débouché de couloir** (trou de paroi ≥ 200 m² : son point le plus bas, descendu jusqu'à une pente < 30°).
- Cône : 8 à 18 blocs dans un éventail de ±35° sur 12 à 26 m, plus dense à la pointe ; `Rock_Medium` près de la pointe, `Rock_Large` puis `Rock_Giant` au bout. Rotation à moitié alignée sur la normale du terrain + lacet libre ±15°, enfoncés de 20 à 40 % de leur hauteur.

## 5. Formations (cheminées de fée, aiguilles, buttes)
- Source : le recul des falaises. Au fond des canyons seulement : jamais en pleine plaine ni sur le plat du plateau (essai retiré : elles y font « plantées »).
- **Champs de cheminées de fée** : groupes de 5 à 12 `Rock_Hoodoo_01/02` (×2-3,5, 10-18 m) dans un carré de ±18 m, à 10-35 m du pied des parois, pente < 25°, groupes à plus de 110 m les uns des autres ; un `Rock_Balanced_01` une fois sur deux.
- **Aiguilles** : `Rock_Spire_01` ×2-4 ou `Rock_Column_03` ×1-1,8 (17-33 m), isolées, à 15-40 m de la paroi.
- **Buttes** : `Rock_Butte_01/02` ×0,8-1,1 dans les fonds à plus de 38 m de toute paroi.
- Verticales (±3°), base enterrée de 6 à 10 % de leur hauteur, sans chevauchement.

## Rendu associé
- Brume et lumière ambiante par biome : [[Atmosphère des biomes]].
- Roches mates (brillance ~0,12) ; shader de roche triplanaire, strates et fondu au sol : [[05 - Shaders de fusion des rochers]] (en cours).

## Dans le jeu
- Codé le 2026-11-30 dans `TerrainCanyonDecor` (biome Canyon), avec les adaptations notées dans [[Objets du décor]] : géométrie des canyons lue sur le relief au lieu des cartes, ensemble indépendant maximal par cellules de 256 m au lieu d'un parcours dans l'ordre de la seed (sinon le résultat dépendrait de l'ordre de génération des chunks), boîtes orientées réduites au lieu du test des sommets.

## Limites connues
- Les pans agrandis jusqu'à 4× ont une texture floue (4 à 10 px/m) et des sillons qui ne se raccordent pas d'un pan à l'autre : réglé par le shader de la note 05.
- ~8 M de triangles sur 1 km² : LOD et instanciation obligatoires en procédural.

Voir aussi : [[00 - Index Génération du terrain]] · [[03 - Kit de rochers modulaires]] · [[04 - Placement des rochers]] · [[06 - Talus et éboulis]]
