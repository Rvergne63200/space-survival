---
tags: [jeu-colonie, pipeline-3d, direction-artistique, materiaux]
---

# Textures

- **Technologie** (machines, bâtiments) : matériaux unis, pas de texture (voir [[02 - Palette des matériaux]]).
- **Éléments naturels** (gisements, roches) : textures cuites. Le rendu visé (textures peintes plutôt que scannées) est décrit dans la DA, voir [[05 - Matériaux et textures]].

## Fichiers et import

- Un jeu de textures = `<Prefix>_BaseColor.png`, `<Prefix>_Normal.png`, `<Prefix>_MetallicSmoothness.png` (et en option `_Occlusion`, `_Emission`), dans le dossier du modèle.
- `ModelImportSetup` crée `M_<Prefix>.mat` (Standard) pour **chaque** jeu de textures du dossier, et le FBX doit utiliser un matériau Blender du même nom `M_<Prefix>`. Exemple : `Deposit_Coal/` contient `Deposit_Coal_*` (la dalle, `M_Deposit_Coal`) et `Deposit_Coal_Ore_*` (le minerai, `M_Deposit_Coal_Ore`).
- `MetallicSmoothness` : R = metallic, A = smoothness (1 − roughness).

## Méthode qui marche (gisements, 2026-11-23)

1. **Modèle du jeu** : relief à 2 cm, flouté (pas d'escalier sur les bords raides), décimé en gardant le détail dans les fissures, puis **retriangulé en Delaunay 2D** avec des sommets ajoutés tous les 25 cm (aucun repli, triangles de 40 cm au plus), UV dépliées en une seule île.
2. **Modèle détaillé** (1 cm, ~280 000 sommets) : le même relief avec le détail fin (arêtes, petits creux).
3. **Matériau en nœuds Cycles** sur le modèle détaillé : rampes de couleur sur des bruits, saleté dans les creux (nœud Ambient Occlusion en `only_local`), arêtes éclaircies (nœud Bevel), assombrissement avec la profondeur **calculé au pixel** (hauteur de référence en attribut − hauteur réelle).
4. **Cuisson** du modèle détaillé vers le modèle du jeu : couleur (`DIFFUSE`, passe couleur), normal map (tangente), rugosité. Cage 8 cm, distance 20 cm.
5. Les éléments durs (minerai) sont de la **vraie géométrie** à facettes avec une petite texture raccordable, pas une couleur peinte sur la roche.

## Rochers (volumes fermés, `rk_build.py`, 2026-11-23)

Un rocher n'est pas un relief en grille : la méthode des gisements est adaptée à un volume fermé. Toutes les valeurs ci-dessous sont celles du rocher moyen validé (`unit = 1`) ; formes, voxels, bosses, creux et occlusion se multiplient par le `unit` du modèle, les bruits de couleur restent absolus (un seul matériau pour toutes les roches).

1. **Forme** : des **blocs convexes** (enveloppe convexe de ~18 points sur un ellipsoïde : de grands plans), fusionnés par un remesh voxel 3 cm, lissage léger (4 passes : les plans restent lisibles), bosses de bruit le long de la normale, remesh voxel 2 cm (aucun repli possible), base enfoncée sous le sol.
   - Une **ouverture** (arche) est une différence booléenne (solveur `EXACT`) sur le volume fusionné, puis un nouveau remesh : une arche faite de blocs le long d'un arc ressemble à un chapelet de perles.
   - Un **linteau** d'un seul bloc allongé au-dessus de l'ouverture : deux blocs côte à côte laissent une entaille au sommet.
   - Une **colonne** (cheminée, aiguille) : troncs de cône empilés (enveloppe de deux anneaux) qui se chevauchent d'un tiers ; des ellipsoïdes empilés font une pile d'assiettes.
2. **Modèle détaillé** (~220 000 sommets, voxel déduit de la surface) : strates (couches déformées, épaisseur variable, sillon à chaque limite, retrait propre à chaque couche) **sur les flancs seulement** (sinon des « courbes de niveau » sur le dessus), inclinées avec les couches pour un affleurement (`dip`), petits creux d'érosion, grain. Un lissage léger après le déplacement : sinon les sillons sont dentelés (voxels).
3. **Modèle du jeu** : la forme remeshée au voxel du budget de triangles, plaquée sur le modèle détaillé (shrinkwrap), triangulée, UV en Smart UV Project (60°). Pas de couture visible, la cuisson part de bruits en coordonnées objet. Le remesh donne environ 1,5 fois le nombre de triangles visé.
4. **Collider** : copie décimée du modèle du jeu (1/8 des triangles, 120 au moins), enfant `Collider` (voir [[12 - Import Unity]]).
5. **Matériau** et **cuisson** comme pour les gisements (cage = voxel du modèle du jeu, 4 cm au moins ; distance 2,5 × la cage : une cage plus courte laisse des points clairs). Poussière sur les faces tournées vers le haut et au pied : discrète (≤ 0,32), sinon elle fait des taches claires.
6. **Rangement** : un dossier Unity par famille sous `Models/Nature/` (`Rock_Small/`, `Rock_Arch/`…), un jeu de textures `<Model>_*` par modèle (1024 pour les petits, 2048 sinon, plafonné à 2048 par l'import), tous les modèles dans `ArtPipeline/Blends/Rocks.blend` (modèle détaillé supprimé après la cuisson, le script le recrée).
7. **Texture de détail** (`Nature/Rock_Detail`, `build_detail_texture`) : grain de roche raccordable, tuile de 1,5 m en 1024, gris centré sur 0,5 (neutre pour le detail x2 du Standard) avec sa normal map. Tous les rochers ont un 2e jeu d'UV `DetailUV` (les UV de base remis à l'échelle du monde : Smart UV garde une seule densité par modèle). Net de près même sur une paroi de 25 m, sans coût par modèle.
   - Pas de microfissures aléatoires dans le détail : elles font des « vers » en boucle.

### Géants (habillage des falaises, 2026-11-24)

- **Pans de falaise** (`Rock_Cliff`) : une paroi continue faite de **tranches qui se chevauchent** le long de X (enveloppe des points de façade et du dos de chaque tranche), façade et crête suivant un bruit lisse ; les bouts s'abaissent et reculent pour se fondre dans la pente. Des blocs juxtaposés font un mur de briques ; un bruit de façade faible fait une caisse (le bruit de `mathutils` reste vers ±0,4 : l'amplifier).
- **Corniches** (`Rock_Ledge`) : paroi + couche dure en surplomb + creux booléen étroit (30 % de la largeur de chaque côté) : un creux sur toute la largeur fait une table.
- **Buttes et mesa** : colonnes à paliers de 3 m, anneaux peu variés (0,97 à 1,02) et chevauchement de moitié, sur un éboulis de pied.
- **Budget** : `hp_verts` 600 000 pour le modèle détaillé ; `lo_k = 1,2` sur le voxel du modèle du jeu (le remesh donne ~1,5 fois les triangles visés) : 14 000 à 19 000 triangles.
- **Marge d'UV** 0,01 (au lieu de 0,004) : une marge étroite laisse des pointes sombres le long des coutures dans les mipmaps.
- **Taches de couleur** agrandies de √(unit / 1,5) pour `unit` ≥ 2,5 : à l'échelle absolue, les géants ressemblent à une éponge vus de loin.

- Le sol orange existe aussi en texture raccordable pour le terrain : `Assets/Terrain/Ground_<Zone>.terrainlayer` (`ground_build.py`, tuile de 16 m), une texture par zone de sol (voir [[Terrain procédural]]).

[[00 - Index Pipeline 3D|Index]] · ← [[08 - Vitres]] · [[10 - Modélisation Blender]] →
