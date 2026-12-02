---
tags: [jeu-colonie, a-faire, optimisation, terrain, rendu]
id: O08
categorie: Optimisation
feature: Terrain
statut: en cours
---

# O08 - Performances des canyons

Signalé le 2026-12-02 : des freezes par moment, et 60 à 80 FPS dans les canyons.

## Mesures (2026-12-02, éditeur, vue de jeu 1213 × 525, qualité Ultra, partie de test seed 12345)
- Dans un canyon, à l'arrêt : ~110 FPS, CPU ~10 ms (fil principal), GPU ~5 à 10 ms, 3,8 millions de triangles par image (ombres comprises), 792 changements de matériau (SetPass), 283 objets qui projettent des ombres, ombres jusqu'à 300 m en 4 cascades, terrain sans texture de base jusqu'à 1000 m (`basemapDistance`) et ombres du terrain sur les deux faces.
- Freezes trouvés en déplacement :
  - [x] tuile de la minimap : ~105 ms sur le fil principal, refaite à chaque chunk qui posait ses rochers → calculée en arrière-plan (reste quelques ms) ;
  - [x] création d'une rangée de 11 chunks dans la même frame (~4 ms chacun) → file, 3 ms par frame ;
  - [x] pose des rochers d'un chunk de canyon dans une frame (~35 ms) → 2 ms par frame.
- Restent, en déplacement : des pics de rendu de 70 à 80 ms quand de nouveaux chunks apparaissent (envoi de textures, peut-être compilation de variantes de shaders dans l'éditeur), des frames de scripts de ~28 ms (génération des chunks appliquée sur le fil principal) et des passages du ramasse-miettes de 3 à 20 ms.

## À faire
- [ ] Vérifier en jeu que les freezes ont disparu ou diminué (hors éditeur si possible : une partie des pics de rendu peut être propre à l'éditeur).
- [ ] GPU (choix visuels, à valider) : distance et cascades des ombres, ombres des rochers lointains, biais de LOD des maillages des rochers, distance de la texture de base du terrain, ombres du terrain sur une face.
- [ ] Profiler la génération d'un chunk sur le fil principal (heights, alphamaps, masque des vagues, collider) et les allocations (ramasse-miettes).
- [ ] Pics de rendu à l'apparition des chunks : préchauffer les shaders ou étaler l'envoi des textures.

Voir aussi : [[Terrain procédural]] · [[Objets du décor]] · [[Minimap]] · [[O03 - Monde infini]]
