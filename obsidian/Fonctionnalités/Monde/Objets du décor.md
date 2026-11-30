---
tags: [jeu-colonie, fonctionnalite, monde, terrain, rochers]
---

# Objets du décor

## Rochers des biomes peu accidentés (2026-11-30)
Première passe, à reprendre biome par biome (choix de l'utilisateur, voir [[F69 - Habiller le paysage|F69]]).

- `DecorSpawner` (prefab `Chunk`, dans `Assets/Scripts/Utilities/Terrain/Decor/`) : appelé par `ev_OnTerminateGeneration` une fois les hauteurs générées. Le plan est calculé sur un thread de fond par `TerrainDecor.Plan` (environ 3 ms par chunk), puis les rochers sont instanciés comme enfants du chunk. Rien n'est sauvegardé : tout vient de la seed et de la position.
- Modèles : `Rock_Small` (4), `Rock_Medium` (3), `Rock_Large` (3), `Rock_Giant` (3) de `Resources/Models/Nature/`, avec leurs matériaux Standard pour l'instant (shader de fusion à venir, [[F71 - Fusion des rochers dans le jeu|F71]]) et leurs LOD automatiques. Collider (enfant `Collider` du modèle) sur tous sauf les `Rock_Small` (option `smallRockColliders`).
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

## Cailloux ramassables (retirés)
- Les cailloux ramassables (`Rock_03_LOD2`, 0,1 % par m², composant `PickupSpawner` du prefab `Chunk`) ont été retirés le 2026-11-30 à la demande de l'utilisateur, avec leur script. L'item `Rock` (`0_Rock`) reste, pour les recettes.
- Les cailloux déjà présents dans une sauvegarde (ids `env_<x>_<z>_<index>`) ne réapparaissent pas : leurs données restent dans le fichier sans être lues.
- À venir : ressources générées ([[F32 - Ressources générées|F32]]).

Voir aussi : [[Terrain procédural]] · [[Rendu des rochers]]
