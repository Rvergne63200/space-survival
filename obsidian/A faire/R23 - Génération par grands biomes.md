---
tags: [jeu-colonie, a-faire, refonte, terrain]
id: R23
categorie: Refonte
feature: Terrain
statut: en cours
---

# R23 - Génération par grands biomes

Faire produire au relief les paysages des grands biomes ([[00 - Index Grands biomes]]), puis les identifier sur le terrain généré. Les biomes sont une conséquence de la topologie du terrain, jamais l'inverse (confirmé par l'utilisateur, 2026-11-24).

- Choix de l'utilisateur (2026-11-24) : définir la liste des biomes, puis travailler biome par biome. Liste validée : plaines de rouille, canyons, escarpements, erg, lacs salés, badlands, champs de cratères, champs volcaniques.
- Pourquoi : les falaises étaient toutes semblables, il y avait des mesas presque partout, et le terrain faisait des bosses et des pics au pied des falaises.
- À faire :
  - faire produire ces paysages par la génération du relief avec une méthode reconnue dans l'industrie, puis identifier le grand biome d'une région sur le relief généré (taille, proportions, transitions : à décider avec l'utilisateur) ;
  - premier biome : [[Grand biome - Canyons]] (gorges étroites ramifiées dans un plateau de grès, amphithéâtres avec surplombs, dômes au sommet, fond de sable) ;
  - puis les autres, un par un, avec les retours déjà notés pour les [[Grand biome - Escarpements|escarpements]].
- Fait (2026-11-30), première passe du relief des canyons d'après la scène `Exemple_01` (choix de l'utilisateur) : plateaux de 100 m, gorges ramifiées à fond plat au niveau des plaines, talus et paroi unique de 55° (voir [[Terrain procédural]]). Reste : le valider en jeu, l'habillage ([[F69 - Habiller le paysage|F69]]), puis les amphithéâtres, dômes et gorges en cul-de-sac du grand biome.
- Essai annulé (2026-11-24) : un réglage qui forçait un grand biome sur tout le monde et un premier jet du [[Grand biome - Canyons]] (gorges avec parois générées), rejetés par l'utilisateur et retirés du code.
- Règle : pas de forme fine dans la heightmap ([[Principes de la génération du monde]]).

Voir aussi : [[R22 - Refonte de la génération du terrain|R22]] · [[F30 - Biomes|F30]] · [[Terrain procédural]]
