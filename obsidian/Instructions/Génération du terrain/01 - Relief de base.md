---
tags: [jeu-colonie, instructions, generation]
---

# 01 - Relief de base

- La heightmap porte la **silhouette grossière** : plaines, plateaux, canyons, dunes, cratères. Elle ne cherche pas à dessiner les parois verticales ni les surplombs : une grille 2D étire les textures et ne peut pas faire de surplomb.
- Les falaises sont des **zones de forte pente** (au-delà de 35 à 40°) que le kit de rochers recouvrira ([[04 - Placement des rochers]]). Leur pente dans la heightmap reste sous 60 à 70° (au-delà, dents de scie au mètre).
- Formes larges seulement : aucune forme de moins d'environ 40 m de large, aucun bruit dont la variation est plus rapide que la distance qu'il déforme (il ferait des îlots et des pics). Exception demandée par l'utilisateur (2026-11-30) : un relief fin de faible hauteur (bosses de 9 à 18 m, de l'ordre du mètre, réglé par biome), pour que le sol ne soit pas lisse comme dans `Exemple_01` (`TerrainGroundDetail`). Autre exception demandée (2026-12-02) : les parois des canyons ne sont pas une rampe lisse (strates de 11 à 18 m, éperons, bosses de ~1 m), pour qu'une paroi sans pan de rocher ne choque pas ([[Terrain procédural]]) ; leur pente reste sous la limite ci-dessous.
- Le pied des falaises est une pente douce, jamais un angle droit avec le sol plat ([[06 - Talus et éboulis]]).
- Fonction pure de la seed et de la position, calculée par `TerrainShape` ([[Terrain procédural]]).

Voir aussi : [[00 - Index Génération du terrain]] · [[00 - Index Reliefs]]
