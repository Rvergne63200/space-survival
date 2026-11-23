---
tags: [jeu-colonie, a-faire, feature, terrain]
id: F67
categorie: Feature
feature: Terrain
statut: en cours
---

# F67 - Éléments naturels 3D

Modèles 3D d'éléments naturels posés sur le terrain généré, pour les formes qu'un relief en grille (heightmap) ne peut pas faire : arches, falaises en surplomb, rochers, éboulis. Demande de l'utilisateur (2026-11-23), à traiter après la refonte du terrain ([[R22 - Refonte de la génération du terrain|R22]]).

## Choix de l'utilisateur (2026-11-23)

- **Méthode** : un modèle validé d'abord (rocher moyen, validé), puis les déclinaisons avec la même méthode.
- **Roche** : rouille d'abord ; le basalte plus tard.
- **Rôle** : décor avec collision (on contourne ou on grimpe), sans interaction.
- **Éléments voulus** : rochers gros, moyens et petits ; arches ; pitons et cheminées (rochers en équilibre, aiguilles) ; orgues de basalte et blocs de lave figée ; éboulis, dalles fissurées et affleurements à moitié enterrés ; fragments de météorite, croûtes de sel et polygones de dessiccation.

## Avancement

19 modèles de roche rouille (`rk_build.py`, `ArtPipeline/Blends/Rocks.blend`), un dossier Unity par famille, un jeu de textures cuites par modèle, un enfant `Collider` simplifié (MeshCollider invisible à l'import). **À voir en jeu.**

| Famille (dossier) | Modèles | Taille | Triangles |
|---|---|---|---|
| `Rock_Small` | 01 à 04 | 0,5 à 0,8 m | ~900 |
| `Rock_Medium` | 01 (le rocher validé) à 03 | 1,8 à 2,3 m | 3 900 à 6 400 |
| `Rock_Large` | 01 à 03 | 3,5 à 4,9 m | ~11 000 |
| `Rock_Arch` | 01 (ouverture 3,2 m, haut 4,8 m), 02 (6,5 m, 7,8 m) | 7,9 et 14,2 m de long | 14 200 et 18 800 |
| `Rock_Hoodoo` | 01 (une cheminée de fée), 02 (deux, sur un socle commun) | 4,9 et 5,9 m de haut | 7 600 et 10 400 |
| `Rock_Balanced` | 01 (rocher en équilibre sur un pied) | 4,2 m | 9 200 |
| `Rock_Spire` | 01 (aiguille) | 8,3 m | 9 100 |
| `Rock_Scree` | 01 (éboulis de blocs) | 4,7 × 3,2 m | 13 400 |
| `Rock_Slab` | 01 (dalle fissurée en plaques, à moitié enterrée) | 5,1 × 3,7 m | 5 500 |
| `Rock_Outcrop` | 01 (affleurement de couches inclinées en gradins) | 6,5 × 3 m | 11 400 |

- [x] Rochers petits, moyens et grands, arches, cheminées, rocher en équilibre, aiguille, éboulis, dalle, affleurement (roche rouille).
- [ ] Validation en jeu (échelle face au joueur, accord avec le sol `Ground_Rust`, enfoncement sur les pentes).
- [ ] Variantes basalte, orgues de basalte, lave figée.
- [ ] Fragments de météorite, croûtes de sel, polygones de dessiccation.
- [ ] Placement par la génération du monde (code, avec [[F31 - Structures générées|F31]]) : les modèles sont enfoncés de 5 à 50 cm sous leur origine pour suivre un sol irrégulier.

Voir aussi : [[Objets du décor]] · [[Paysages de la planète]] · [[09 - Textures]] · [[12 - Import Unity]]
