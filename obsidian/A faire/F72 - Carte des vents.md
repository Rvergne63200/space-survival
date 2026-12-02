---
tags: [jeu-colonie, a-faire, feature, meteo, vent]
id: F72
categorie: Feature
feature: Météo
statut: en cours
---

# F72 - Carte des vents

Le vent local selon le relief et le sable selon le vent et le biome ([[Carte des vents]], validé le 2026-12-01).

- [x] Carte des vents du relief (`TerrainWind`) : canyons (dans l'axe ×1,6, en travers ×0,2, le vent suit le couloir), exposition des sommets, abri sous le vent, contournement des pentes.
- [x] Vent dominant tiré de la seed, météo et tempêtes autour de lui (±70°), bruit lent par zones (±20°, ±25 %, environ 1 h de jeu).
- [x] Vent local `WeatherSystem.WindAt` pour les nuages de poussière, le sable autour de la caméra et les éoliennes.
- [x] Densité du sable selon le vent (rien sous 5 m/s, dense vers 14 m/s) et le biome (`sandByBiome`).
- [x] Vagues du sable orientées sur le vent dominant (une seule direction par monde : l'orientation par le relief, essayée le 2026-12-01, coupait les vagues et a été retirée le 2026-12-02).
- [ ] Vérifier en jeu : densité du sable par vent moyen dans les plaines, effet canyon (dans l'axe, en travers), éoliennes selon l'emplacement, aspect des vagues douces (dégradés, longueur d'onde 1 m).
- [ ] Mesurer le coût : un calcul du relief coûte environ 0,36 ms (mis en cache par case de 16 m, recalculé quand le vent a tourné de plus de 5°) ; surveiller les à-coups quand le vent tourne avec beaucoup de nuages visibles.
- [x] Nuages de poussière arrêtés par les rochers (2026-12-02, collisions).
- [ ] Afficher le vent local à l'éolienne et peut-être sur la minimap *(proposition)*.

Voir aussi : [[Météo]] · [[Éolienne]] · [[Objets du décor]]
