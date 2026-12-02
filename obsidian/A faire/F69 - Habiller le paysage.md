---
tags: [jeu-colonie, a-faire, feature, terrain]
id: F69
categorie: Feature
feature: Terrain
statut: à faire
---

# F69 - Habiller le paysage

Le paysage paraît encore un peu vide (retour de l'utilisateur, 2026-11-24, à retravailler plus tard). Une première pose de rochers (chacun venant d'une source : éboulements, éjectas, couches dures, cheminées, rivières) a été retirée le 2026-11-24 à la demande de l'utilisateur, avec les parois générées. L'habillage sera repris avec une méthode reconnue, sans semis au hasard.

- Fait (2026-11-26) : méthode d'habillage des falaises validée sur la scène `Exemple_01` (pans, comblement, cônes d'éboulis, cheminées de fée, aiguilles, buttes), voir [[07 - Habillage des falaises]]. Fait (2026-11-30) : première passe codée dans la génération par chunks, dans le biome Canyon ([[Objets du décor]]) ; reste à la vérifier en jeu et à la régler (densité des éboulis, pans éloignés de la paroi ?).
- Choix de l'utilisateur (2026-11-30), pour une première passe à reprendre biome par biome :
  - cailloux ramassables retirés du monde (fait, voir [[Objets du décor]]) ;
  - calques de sol selon le biome (fait, première passe, voir [[F30 - Biomes|F30]]) : plaines = `Ground_Rust` ; piémont et collines = Rust nuancé de `Ground_Dust` ; rebords et fonds de cratères = Dust (éjectas) ; lits secs = `Ground_Sediment` ; dunes = `Ground_Ochre` ; pentes de 34 à 54° = `Ground_RockWall`, bord irrégulier par un bruit (2026-12-02) ; transitions douces ;
  - rochers des biomes peu accidentés (fait, première passe, voir [[Objets du décor]] ; reste à vérifier en jeu, puis les dunes, lits secs, plateaux et talus) : seulement `Rock_Small/Medium/Large/Giant`, faible densité, groupés selon une source (couronne d'éjectas, pied des collines, bords des lits secs), aucune formation en plaine ;
  - canyons : adapter le relief pour se rapprocher d'`Exemple_01` (parois hautes d'un seul tenant, talus) (fait, première passe, voir [[R23 - Génération par grands biomes|R23]] ; à valider avant l'habillage ; parois rendues plus naturelles le 2026-12-02 : strates, éperons, pente variée, à vérifier en jeu) ; l'habillage de [[07 - Habillage des falaises]] ne s'applique qu'au biome Canyon pour l'instant (fait, première passe) ;
  - matériaux `Nature/Rock World Blend`, avec la fusion au sol adaptée aux chunks ([[F71 - Fusion des rochers dans le jeu|F71]]) ;
  - colliders sur tous les rochers sauf `Rock_Small`.
- Retour de l'utilisateur (2026-12-01) : canyons validés en jeu pour l'instant. Reprendre **biome par biome** le type de rochers, les nuages de sable (`dustByBiome`, aujourd'hui partout) et les vagues de sable (`TerrainRipples`, aujourd'hui canyons et un peu les dunes) : chaque biome aura sa propre génération. Les falaises extérieures des plateaux n'ont plus de pans (réservés aux canyons) : à habiller avec les plateaux.
- À discuter avec l'utilisateur avant de commencer : ce qui manque (sols, détails au sol, formations, végétation exclue, voir le game design).
- Pistes *(proposition)* : sols peints selon les biomes ([[F30 - Biomes|F30]]), gravier et pierraille dans la texture du sol au pied des talus et autour des cratères, dômes de grès arrondis et alcôves (référence de Monument Valley), traces de vie ancienne ([[07 - Traces de vie ancienne]]), éléments de [[F67 - Éléments naturels 3D|F67]] encore à modéliser (basalte, météorites, croûtes de sel).

Voir aussi : [[00 - Index Génération du monde]] · [[Paysages de la planète]]
