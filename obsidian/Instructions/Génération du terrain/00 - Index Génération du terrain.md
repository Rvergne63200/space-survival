---
tags: [jeu-colonie, instructions, generation]
---

# 00 - Index Génération du terrain

La procédure que l'IA suit pour générer le terrain de chaque biome. Elle reprend la méthode des jeux AAA (Horizon, Starfield, Death Stranding) : une heightmap pour les grandes formes, un **kit de gros rochers modulaires** qui remplace visuellement les parois, et des **shaders** qui fondent le tout. Choix de l'utilisateur (2026-11-24) : c'est la base de la génération des terrains des biomes. Le style (forme des roches, couleurs) est dans la DA, pas ici.

## Ordre
La génération suit l'ordre de [[Principes de la génération du monde]] : heightmap → biomes → rochers et décors → objets ramassables et structures. Chaque étape lit les précédentes et ne les modifie jamais.

1. [[01 - Relief de base]] : la heightmap, seulement les grandes formes.
2. [[02 - Cartes d'analyse du relief]] : pente, courbure, hauteur relative, lues par les biomes et le placement.
3. Biomes identifiés sur ces cartes ([[Biomes du relief]]).
4. [[03 - Kit de rochers modulaires]] : les modèles, faits une fois par biome.
5. [[04 - Placement des rochers]] : les falaises habillées par l'emboîtement des gros blocs, puis moyens, puis petits.
6. [[05 - Shaders de fusion des rochers]] : triplanaire, fusion avec le sol, détail, strates en world-space.
7. [[06 - Talus et éboulis]] : la pente douce et les cailloux au pied des falaises.
8. [[07 - Habillage des falaises]] : la méthode complète validée sur la scène `Exemple_01` (pans, comblement, cônes d'éboulis, cheminées de fée), avec ses valeurs.

## Par où commencer (pour un nouveau biome)
1. Le relief de base du biome, vérifié dans `Tools > Terrain Preview` et en jeu (biome affiché sous la minimap).
2. Modéliser 3 ou 4 gros blocs du kit, en faire valider **un** par l'utilisateur avant le lot.
3. L'outil de placement par la pente : il tourne ces blocs sur les 3 axes et les enfonce à moitié dans les falaises de la heightmap.
4. Le shader de fusion à la base des rochers.
5. Seulement ensuite : moyens et petits rochers, éboulis, réglages.

## Interdits
- Jamais de paroi générée par le code (maillage extrudé le long d'une ligne de falaise) : essayé deux fois, rejeté.
- Jamais de forme fine dans la heightmap (aiguille, petite butte) : c'est un modèle.
- Jamais de rendu présenté comme réussi sans l'avoir comparé honnêtement à la référence de l'utilisateur.

Voir aussi : [[00 - Index Instructions]] · [[00 - Index Génération du monde]] · [[00 - Index Pipeline 3D]]
