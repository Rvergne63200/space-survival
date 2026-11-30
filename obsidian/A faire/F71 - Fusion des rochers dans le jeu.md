---
tags: [jeu-colonie, a-faire, feature, terrain, rochers]
id: F71
categorie: Feature
feature: Terrain
statut: à faire
---

# F71 - Fusion des rochers dans le jeu

Le shader `Nature/Rock World Blend` est en essai sur `Exemple_01` (voir [[Rendu des rochers]]). Pour qu'il serve dans le jeu :

- [ ] Valider le rendu en jeu (à hauteur d'yeux, de jour et de nuit, avec la brume des biomes).
- [ ] Passer les matériaux `M_Rock_*` de `Resources/Models/Nature/` sur le shader (ou les régénérer ainsi à l'import), et retirer les matériaux de test.
- [ ] Rendu réaliste (essai du 2026-11-26, voir [[Rendu des rochers]]) : reporter dans le jeu ce qui est validé : rides du sable sur le matériau `TerrainWorldUV`, lumière dans `BiomeAtmosphere` et le cycle jour / nuit, cailloux et poussière dans la génération (pas en objets de scène).
- [x] Post-traitement sur la caméra du joueur : `PostProcessLayer` et volume global dans le prefab `PlayerCamera`, couche `PostProcessing` (voir [[Caméra]]).
- [ ] Linéaire dans le jeu : revoir les couleurs de `BiomeAtmosphere`, du cycle jour / nuit, des matériaux et de l'UI, réglés en Gamma jusqu'ici.
- [x] Alvéoles dans la géométrie : 23 grands rochers creusés et remplacés sur place (`rk_tafoni.py`, voir [[Rendu des rochers]]).
- [ ] Mesurer en jeu le coût des triangles en plus (×1,5 à ×2 sur les grands rochers).
- [ ] Monde en chunks : `RockGroundBlend` ne gère qu'un terrain. Il faut une version pour `ChunkManager` (heightmap et splatmap des chunks voisins, ou une texture du sol autour du joueur), et le placement des calques en coordonnées du monde du shader `Terrain/World UV Standard` (hex tiling compris).

Voir aussi : [[05 - Shaders de fusion des rochers]] · [[F69 - Habiller le paysage|F69]]
