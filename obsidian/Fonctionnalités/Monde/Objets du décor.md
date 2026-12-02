---
tags: [jeu-colonie, fonctionnalite, monde, terrain, rochers]
---

# Objets du décor

## Rochers des biomes peu accidentés (2026-11-30)
Première passe, à reprendre biome par biome (choix de l'utilisateur, voir [[F69 - Habiller le paysage|F69]]).

- `DecorSpawner` (prefab `Chunk`, dans `Assets/Scripts/Utilities/Terrain/Decor/`) : appelé par `ev_OnTerminateGeneration` une fois les hauteurs générées. Le plan est calculé sur un thread de fond par `TerrainDecor.Plan` (environ 3 ms par chunk), puis les rochers sont instanciés comme enfants du chunk. Rien n'est sauvegardé : tout vient de la seed et de la position.
- Modèles : `Rock_Small` (4), `Rock_Medium` (3), `Rock_Large` (3), `Rock_Giant` (3) de `Resources/Models/Nature/`, avec leurs matériaux Standard pour l'instant (shader de fusion à venir, [[F71 - Fusion des rochers dans le jeu|F71]]) et leurs LOD automatiques. Collider (enfant `Collider` du modèle) sur tous sauf les `Rock_Small` (option `smallRockColliders`). Le `Collider` est sous l'enfant tourné de 270° du modèle importé, pas sous sa racine : il est cherché dans toute la hiérarchie (corrigé le 2026-11-30, les petits rochers gardaient leur collider).
- `DecorRock` : groupe de modèles (`RockGroup` : Small, Medium, Large, Giant, Eroded, Hoodoo, Balanced, Spire, Column, Butte, un tableau par groupe sur le `DecorSpawner`), variante, position, rotation, échelle (non uniforme pour les pans).
- **Cellules** de 32 m (`cellSize`, diviseur de la taille d'un chunk) : au plus un groupe par cellule, et chaque rocher reste entièrement dans sa cellule. Deux groupes ne se chevauchent donc jamais, et un chunk n'a pas besoin de ses voisins. Dans un groupe, les rochers ne se chevauchent pas (test par rayon horizontal).
- **Sources d'abord** ([[Principes de la génération du monde]]) : 4 points sont essayés par cellule ; celui dont la source est la plus forte porte le groupe. Sources (biome lu sur le relief, [[Biomes du relief]]) :
  - rebord de cratère : blocs éjectés, Medium et Large, 2 à 6 rochers autour, densité selon le masque de roche ;
  - fond de cratère et éjectas proches (masque `crater`) : Small à Large ;
  - bord d'un lit sec (masque de sédiments de 0,12 à 0,5) : Small et Medium ;
  - pied de colline (pente < 10° avec, à 12 m, une pente > 14° qui monte d'au moins 2 m) : Medium à Giant ;
  - pente des collines : Small et Medium, rares ;
  - piémont : Small à Giant, plus dense vers les hautes terres ;
  - plaines : Small à Large, rares, seulement dans des zones tirées d'un bruit de 350 m. Aucune formation (arche, cheminée…) en plaine.
- Pas de rocher sur les dunes, les lits secs eux-mêmes, les plateaux, talus, falaises et canyons (à venir, biome par biome), ni sur une pente de plus de 30°.
- **Pose** : un groupe = un rocher principal et des plus petits autour (une ou deux tailles en dessous). Échelle de 0,7 à 1,4 ; rotation à moitié alignée sur la normale du terrain, lacet libre, ±5° d'inclinaison ; enfoncé de 15 à 35 % de sa hauteur, plus sur une pente.
- **Constructions** : pas de rocher dans la zone d'un aplanissement enregistré ; quand une construction est posée, `ChunkManager.AddTerrainEdit` retire les rochers à sa portée (`DecorSpawner.RemoveAround`). Les rochers avec collider (couche Default) bloquent la pose d'une construction.
- Mesuré sur 4 km² (seed 1234) : environ 1 400 rochers (60 % Small, 28 % Medium, 11 % Large, 1 % Giant).

## Habillage des canyons (2026-11-30)
Première passe de la méthode validée sur `Exemple_01` ([[07 - Habillage des falaises]]), dans le biome Canyon seulement (choix de l'utilisateur, [[F69 - Habiller le paysage|F69]]).

- `TerrainCanyonDecor` (`Decor/`) : un planificateur par monde, partagé par les chunks (`DecorSpawner`), fonction pure de la seed et de la position. Il lit la géométrie du canyon laissée par le relief (`TerrainPoint.canyonFloor`, `canyonTop`, `canyonOffset`, `canyonTalus`, voir [[Terrain procédural]]). Réglages `canyonSettings` du `DecorSpawner`.
- **Cellules de 256 m** dont les étapes sont mémorisées (`Lazy`, vidées au-delà de 20 000 entrées) ; échantillons tous les 8 m ; chaque étape ne lit que les cellules voisines : le résultat ne dépend jamais de l'ordre de génération des chunks. Un chunk prend les pièces dont la position est chez lui.
- **Pas de contrainte de chevauchement** entre les pans et les blocs des parois (choix de l'utilisateur, 2026-11-30, après deux essais ratés : ensemble indépendant maximal, puis test sur la seule partie visible) : un pan par carré d'un tiers de cellule (~85 m, `panPerCell`), une pièce de comblement par carré d'un sixième (`fillPerCell`). Les petites pièces gardent un test (sphère contre boîte réduite à 85 %) pour ne pas tomber à l'intérieur d'un gros rocher.
- **Seulement dans les canyons** (2026-12-01) : les pans et le comblement ne se posent que là où le masque `canyon` dépasse 0,5. Avant, il en apparaissait sur les falaises extérieures des plateaux près des sorties de canyon (masque faible mais non nul), que l'utilisateur a vus hors des canyons ; ces falaises seront habillées biome par biome ([[F69 - Habiller le paysage|F69]]).
- **Pans** (`Rock_Eroded_04-06`), règle d'`Exemple_01` (note 07), reprise le 2026-11-30 après le retour de l'utilisateur (« ça ne ressemble pas à l'exemple, les rochers sont dans le terrain ») :
  - candidat : point de paroi à mi-hauteur (± 8 %) ; dans chaque carré, celui de plus haute priorité qui se construit ;
  - hauteur 1,25 × la paroi (± 5 %), largeur 0,9 à 1 × l'échelle de hauteur, **profondeur 0,5 à 0,95 × l'échelle de hauteur** (échelles relevées sur les pans d'`Exemple_01`) ;
  - face vers la normale ± 20°, penché de 3 à 16° vers la paroi ;
  - son point le plus haut (coin avant du sommet, relevé par l'inclinaison) à −1 / +1,5 m du haut de la paroi : la base descend sous le fond ;
  - **dépassement** : déplacé le long de la normale pour que sa face, au quart bas de la paroi, soit 12 à 24 m devant le terrain (18 m en moyenne dans `Exemple_01`) ; plus haut la paroi recule, le pan ressort davantage ;
  - la profondeur est réduite si l'avant dépasse min(40 m, 30 % de la largeur du canyon) ; base enterrée (8 points sur 9 du dessous sous le terrain).
  - Essais écartés le 2026-11-30 : pans couchés comme la paroi avec la face 6 à 18 m devant le terrain (la face d'une boîte est le point le plus avancé du rocher : le reste disparaissait dans le terrain) ; arrière collé à la paroi avec la profondeur réduite à ¼ (pans aplatis).
- **Parois des canyons à 65°** dans la heightmap (55° avant) : sur une pente plus douce, le bas de la paroi avance de 35 m devant le pied d'un pan presque droit et l'avale.
- **Comblement** : un point de paroi est caché s'il est derrière le plan situé au tiers de la profondeur d'un rocher depuis son avant (les rochers érodés ne remplissent pas leur boîte), dans sa largeur et sa hauteur. Les points découverts entourés d'au moins 5 autres dans 20 m : par carré, le plus prioritaire reçoit la plus grande pièce qui se construit (pans de 1,25 / 1 / 0,8 × la paroi, puis blocs `Rock_Eroded_01-06` de 0,7 / 0,5 / 0,35).
- **Petites pièces**, chacune entièrement dans sa cellule (jamais de chevauchement entre cellules) :
  - cônes d'éboulis aux trous restants de la moitié basse des parois (2 points découverts au moins), espacés de 60 m : 8 à 18 blocs en éventail de ± 35° sur 12 à 26 m depuis le point où la pente passe sous 30°, Medium à la pointe puis Large et Giant ;
  - blocs au pied (de 15 m devant le talus à 60 % du talus), un échantillon sur trois, chance 0,3, Large ou Giant ;
  - formations au fond, espacées de 110 m : buttes à plus de 38 m du pied, aiguilles (`Rock_Spire_01` × 2-4 ou `Rock_Column_03` × 1-1,8) de 15 à 40 m, champs de 5 à 12 cheminées de fée (× 2-3,5, une `Rock_Balanced_01` une fois sur deux) de 10 à 35 m. Verticales, enterrées de 6 à 10 %.
- Mesuré (seed 1234, 2026-11-30) : sur 0,6 km² autour de x −1 800, z 300, 101 pans et blocs, tous adossés à une paroi ; tous les points de paroi de plus de 45° ont un pan à moins de 80 m. Rendus 3D faits dans l'éditeur (sans brume ni post-traitement) : les parois sont des murs de rochers ; une paroi de cul-de-sac est restée nue dans un rendu, cause non trouvée.
- Coût : ~0,7 s pour 1 km² en parallèle au premier calcul, en tâche de fond ; les cellules déjà calculées sont réutilisées.
- Pas encore vu en jeu ; matériaux Standard (fusion : [[F71 - Fusion des rochers dans le jeu|F71]]).

### Deux niveaux, éboulements et poussière (2026-12-01)
- Chaque échantillon sait sur quel niveau il est (`canyonBench`, tolérance de 3 m pour les bosses du sol) : sous la banquette, le niveau bas (fond → banquette) ; au-dessus, la marche haute (banquette → plateau). Les pans, le comblement et les cônes suivent le niveau du point : les pans de la paroi basse s'arrêtent à la banquette, ceux de la marche haute vont de la banquette au plateau.
- **Éboulements** (demande de l'utilisateur : « plus de roche, par regroupements, proches des parois ») : groupes d'un rocher principal et de 2 à 7 plus petits, de 8 à 45 m du pied des parois et sur la banquette ; gros près de la paroi (Giant / Large), plus petits en s'éloignant ; chance 0,2 par échantillon (un sur deux).
- **Blocs isolés** de 1 à 2 m (`Rock_Medium` × 0,6-1,1 ou `Rock_Small` × 2,2-3,2), un peu partout sur le fond et la banquette, chance 0,03 par échantillon.
- **Haut des falaises** : groupes de blocs détachés sur les 25 premiers mètres du plateau derrière la crête, chance 0,08 (un échantillon sur deux).
- Les « blocs au pied » d'avant sont remplacés par les éboulements.
- Mesuré (seed 1234, 0,6 km² autour de x −1 800, z 300) : 860 pièces (316 Small, 240 Medium, 129 Large, 14 Giant, 127 pans et blocs, 31 cheminées de fée…), aucune ne flotte (9 points de la base contrôlés) ; 2,5 s au premier calcul.

## Nuages de poussière (sources des tempêtes de sable, 2026-12-01)
- `DecorSpawner.SpawnDustClouds` : le prefab `Assets/Particles/TestParticles.prefab` (`DustCloudWind`, piloté par le vent de `WeatherSystem`), comme dans `Exemple_01` (24 par km², 5 m au-dessus du sol).
- Un nuage par carré de 200 m (`dustCellSize`), à un point tiré de la seed, 5 m au-dessus du sol généré (`dustHeight`), jamais sur une pente de plus de 25° ; posé par le chunk qui contient le point, détruit avec lui. Partout, pas seulement dans les canyons.
- Densité (2026-12-01, [[F72 - Carte des vents|F72]]) : chaque nuage posé reçoit le sable de son biome (`DustCloudWind.Density` = `WeatherSystem.SandDensity`), et suit le vent local ([[Météo]]).
- Par biome (2026-12-01) : `dustByBiome` donne, pour un biome, la part des carrés qui reçoivent un nuage (biome du point tiré) ; un biome absent de la liste : tous. Liste vide pour l'instant (même densité partout), à régler biome par biome ([[F69 - Habiller le paysage|F69]]).

- Collision avec les rochers (2026-12-02) : les particules des nuages s'arrêtent sur les colliders du calque `Default` (les rochers ; pas le terrain, ils mourraient sur chaque pente), en collision monde de qualité moyenne (requêtes en cache par voxels de 2 m), rayon de collision 8 % de la taille de la bouffée (son centre), puis perdent 3 % de leur vie à chaque frame de contact : elles traversent la fin de leur fondu et disparaissent sans « pop » (`DustCloudWind`, section Rocks).

## Pose étalée (2026-12-02)
- `DecorSpawner` pose les rochers d'un chunk sur plusieurs frames : `spawnBudget` ms (2) par frame, partagés par tous les chunks ; une fois le budget dépensé, la pose reprend à la frame suivante (`await Task.Yield()`). Un chunk de canyon posait tout d'un coup, ~35 ms ([[O08 - Performances des canyons|O08]]).

## Matériau des rochers (2026-12-01)
- Les rochers générés utilisent le shader `Nature/Rock World Blend` ([[Rendu des rochers]]) : leurs matériaux `M_Rock_*` y sont passés ([[F71 - Fusion des rochers dans le jeu|F71]]).
- Fusion au sol par chunk : après la pose, `DecorSpawner` appelle `RockGroundBlend.ApplyTo(terrain, renderers)`, qui donne à chaque rocher le terrain de son chunk dans un bloc de propriétés ; le bas du rocher prend la couleur du sol sur 2,5 m. Au-delà de son chunk, un rocher ne reprend la hauteur du bord que sur 4 m, en fondu, et la fusion suit la part des 4 premiers sols sous le point (2026-12-02) : jusqu'à un demi-chunk, le bord d'un plateau pouvait être bien plus haut que le sol réel, et toute une face d'un panneau de canyon prenait la couleur (presque noire) du sol, coupée par les bords droits du chunk.

## Cailloux ramassables (retirés)
- Les cailloux ramassables (`Rock_03_LOD2`, 0,1 % par m², composant `PickupSpawner` du prefab `Chunk`) ont été retirés le 2026-11-30 à la demande de l'utilisateur, avec leur script. L'item `Rock` (`0_Rock`) reste, pour les recettes.
- Les cailloux déjà présents dans une sauvegarde (ids `env_<x>_<z>_<index>`) ne réapparaissent pas : leurs données restent dans le fichier sans être lues.
- À venir : ressources générées ([[F32 - Ressources générées|F32]]).

Voir aussi : [[Terrain procédural]] · [[Rendu des rochers]]
