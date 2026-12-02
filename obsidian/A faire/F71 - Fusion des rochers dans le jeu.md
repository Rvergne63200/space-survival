---
tags: [jeu-colonie, a-faire, feature, terrain, rochers]
id: F71
categorie: Feature
feature: Terrain
statut: en cours
---

# F71 - Fusion des rochers dans le jeu

Le shader `Nature/Rock World Blend` est en essai sur `Exemple_01` (voir [[Rendu des rochers]]). Pour qu'il serve dans le jeu :

- [ ] Valider le rendu en jeu (à hauteur d'yeux, de jour et de nuit, avec la brume des biomes).
- [x] Passer les matériaux `M_Rock_*` de `Resources/Models/Nature/` sur le shader (2026-12-01, demande de l'utilisateur) : les 28 matériaux des modèles utilisés par la génération (Small, Medium, Large, Giant, Eroded, Hoodoo, Balanced, Spire, Column, Butte), avec les réglages des matériaux de test validés sur `Exemple_01` (textures et couleur propres au modèle gardées ; `Eroded_01/03` d'après `Eroded_02`, `Column_01/02` d'après `Column_03`, `Butte_02` d'après `Butte_01`).
- [ ] Retirer les matériaux de test `Assets/Materials/Tests/RockWorldBlend/` quand `Exemple_01` n'en aura plus besoin (ils y sont encore utilisés), et passer les autres modèles (Chalk, Sandstone, Limestone, Cliff…) quand ils serviront.
- [ ] Rendu réaliste (essai du 2026-11-26, voir [[Rendu des rochers]]) : reporter dans le jeu ce qui est validé : rides du sable (fait le 2026-12-01, par biome, voir [[Terrain procédural]]), lumière dans `BiomeAtmosphere` et le cycle jour / nuit, cailloux et poussière dans la génération (pas en objets de scène).
- [x] Post-traitement sur la caméra du joueur : `PostProcessLayer` et volume global dans le prefab `PlayerCamera`, couche `PostProcessing` (voir [[Caméra]]).
- [ ] Linéaire dans le jeu : revoir les couleurs de `BiomeAtmosphere`, du cycle jour / nuit, des matériaux et de l'UI, réglés en Gamma jusqu'ici.
- [x] Alvéoles dans la géométrie : 23 grands rochers creusés et remplacés sur place (`rk_tafoni.py`, voir [[Rendu des rochers]]).
- [ ] Mesurer en jeu le coût des triangles en plus (×1,5 à ×2 sur les grands rochers).
- [x] Monde en chunks (2026-12-01) : `RockGroundBlend.ApplyTo` donne à chaque rocher posé par `DecorSpawner` le terrain de son chunk (heightmap, splatmap, rectangle) dans un bloc de propriétés du renderer ; les calques sont globaux (`SetLayers`, les mêmes pour tous les chunks) et lus en coordonnées monde comme `Terrain/World UV Standard`. Un rocher à cheval sur deux chunks reprend les hauteurs du bord sur 4 m seulement, en fondu (un demi-chunk faisait des faces sombres aux bords droits sur les panneaux, corrigé le 2026-12-02) ; au-delà, son pied n'est pas fondu dans le sol. Limites : 4 premiers sols seulement (pas `Ground_RockWall`), sans le hex tiling du terrain.
- [ ] Vérifier en jeu la jonction rocher / sol (couleur, hauteur de fusion `_BlendHeight` 2,5 m) et le coût (un bloc de propriétés par renderer : pas de batching, les rochers n'en avaient déjà pas).

Voir aussi : [[05 - Shaders de fusion des rochers]] · [[F69 - Habiller le paysage|F69]]
