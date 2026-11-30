---
tags: [jeu-colonie, a-faire, feature, terrain]
id: F67
categorie: Feature
feature: Terrain
statut: en cours
---

# F67 - Éléments naturels 3D

Modèles 3D d'éléments naturels posés sur le terrain généré, pour les formes qu'un relief en grille (heightmap) ne peut pas faire : arches, falaises en surplomb, rochers, éboulis. Demande de l'utilisateur (2026-11-23), à traiter après la refonte du terrain ([[R22 - Refonte de la génération du terrain|R22]]).

## Choix de l'utilisateur

- **Méthode** : un modèle validé d'abord (rocher moyen, validé), puis les déclinaisons avec la même méthode.
- **Roche** : rouille d'abord ; le basalte plus tard.
- **Rôle** : décor avec collision (on contourne ou on grimpe), sans interaction.
- **Éléments voulus** : rochers gros, moyens et petits ; arches ; pitons et cheminées (rochers en équilibre, aiguilles) ; orgues de basalte et blocs de lave figée ; éboulis, dalles fissurées et affleurements à moitié enterrés ; fragments de météorite, croûtes de sel et polygones de dessiccation.
- **Géants pour habiller les falaises** (2026-11-24) : pans de falaise, blocs géants, buttes et mesas, surplombs et corniches ; détail de près par une texture de détail partagée.

## Avancement

30 modèles de roche rouille (`rk_build.py`, `ArtPipeline/Blends/Rocks.blend`) dans `Assets/Resources/Models/Nature/`, un dossier par famille, un jeu de textures cuites par modèle, la texture de détail partagée `Rock_Detail` (grain net de près), un enfant `Collider` simplifié (MeshCollider invisible à l'import). Vus en jeu par l'utilisateur le 2026-11-24 : « ça rend bien ».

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
| `Rock_Cliff` | 01 à 03 (pans de falaise ; 03 courbe, bout arrondi d'une avancée de plateau) | 20 à 30 m de large, 11 à 17 m de haut | ~16 500 |
| `Rock_Giant` | 01 à 03 (blocs géants éboulés) | 8 à 14 m | ~14 000 |
| `Rock_Butte` | 01, 02 (tours à sommet plat sur éboulis) | 28 et 36 m de haut | ~19 000 |
| `Rock_Mesa` | 01 (mesa allongée, trois masses) | 43 × 22 m, 22 m de haut | 17 800 |
| `Rock_Ledge` | 01, 02 (couche en surplomb sur un abri sous roche) | 14 et 20 m de large | 12 700 et 13 800 |

- Origine des géants : le sol au pied de la façade, façade vers +Z Unity, enfoncés de 1 à 2 m pour entrer dans la pente.
- Les corniches, buttes et la mesa sont restées à leur première cuisson (taches de couleur à l'échelle absolue, creux des corniches sur presque toute la largeur) : la recuisson a été arrêtée, l'utilisateur les a jugées bonnes en jeu. Le script contient les réglages corrigés, à relancer si besoin.

- [x] Rochers petits, moyens et grands, arches, cheminées, rocher en équilibre, aiguille, éboulis, dalle, affleurement (roche rouille).
- [x] Géants : pans de falaise, blocs géants, buttes, mesa, corniches ; texture de détail sur tous les rochers.
- [x] Premier bloc fracturé du kit de falaise (`Rock_Block_01`, 2026-11-24, voir [[03 - Kit de rochers modulaires]]).
- [x] Méthode du kit validée par un test d'assemblage, premier bloc de craie normande `Rock_Chalk_01` exporté (2026-11-25). `Rock_Massif_01` et `Rock_Face_01` exportés aussi, usage à décider.
- [x] Kit de craie complété et exporté (`Rock_Chalk_02` grande face, `03` angle, `04` rebord sommital), validé en assemblage (2026-11-25).
- [ ] Vérifier l'import des FBX `Rock_Chalk`, `Rock_Face`, `Rock_Massif` dans Unity.
- [ ] Pièces de falaises et de canyons (priorité de l'utilisateur, 2026-11-24) : les rochers dispersés existants conviennent, il manque de quoi remplir les pentes.
- [ ] Variantes basalte, orgues de basalte, lave figée.
- [ ] Fragments de météorite, croûtes de sel, polygones de dessiccation.
- [ ] Placement par la génération du monde (un premier placement, 2026-11-24, a été retiré à la demande de l'utilisateur) (code, avec [[F31 - Structures générées|F31]]) : petits rochers enfoncés de 5 à 50 cm, géants de 1 à 2 m ; pans de falaise et corniches alignés le long des paliers de [[Terrain procédural]].

Voir aussi : [[Objets du décor]] · [[Paysages de la planète]] · [[09 - Textures]] · [[12 - Import Unity]]
