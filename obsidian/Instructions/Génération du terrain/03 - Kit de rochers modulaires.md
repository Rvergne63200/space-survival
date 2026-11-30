---
tags: [jeu-colonie, instructions, generation]
---

# 03 - Kit de rochers modulaires

Le style des roches (fracturées, faces planes, arêtes nettes) est dans la DA ([[03 - Formes et silhouettes]], [[05 - Matériaux et textures]]).

- **Un kit restreint par biome** : 5 à 8 gros blocs très détaillés (« mega-assets »), plus quelques moyens et petits, et des éboulis.
- **Intéressant sous tous les angles** (« 6-sided rock ») : dessus, dessous et côtés sculptés, pour que la génération puisse les tourner sur les 3 axes et les mettre à l'échelle de 0,5 à 3 : un modèle en paraît dix.
- **Pas de strates peintes dans la texture** du modèle : les bandes horizontales viennent du shader en coordonnées du monde ([[05 - Shaders de fusion des rochers]]), pour rester horizontales quelle que soit la rotation.
- Sculpté en haute définition puis cuit (bake) sur un modèle jouable, suivant le [[00 - Index Pipeline 3D]] (export, import, collider).
- Faire valider **un** bloc par l'utilisateur avant de faire le lot.
- Les rochers déjà faits (`Resources/Models/Nature/Rock_*`, `rk_build.py`) conviennent visuellement à l'utilisateur pour la dispersion (petits, moyens, gros) ; leurs textures peuvent être revues. **L'effort de modélisation va aux pièces de falaises et de canyons** (choix de l'utilisateur, 2026-11-24), qui manquent pour remplir les pentes.
- **Une pièce du kit n'est pas une falaise** (méthode validée par l'utilisateur, 2026-11-25) : c'est un gros bloc générique. La falaise vient de l'**assemblage** (règles de [[04 - Placement des rochers]]) et de l'unité donnée par les strates du shader. Modéliser une falaise entière en un modèle a échoué trois fois : marches roche / pente / roche (« escalier », pas réaliste), paroi de dalles empilées (mur en pierres sèches), pan droit.
- **Valider une pièce par un test d'assemblage**, jamais seule : `ArtPipeline/Blender/rk_assembly.py` (`assembly_test`) couvre une falaise de heightmap de 26 m avec des instances de la pièce (trois passes, rotation, échelle, enfoncement) et la rend en Cycles dans le dossier temporaire. Les lignes sombres de ce rendu sont un matériau de test, pas les strates finales.
- **Falaises de craie (Normandie)**, préférence de l'utilisateur : `Rock_Chalk_01` (type `chalk`, graine 1801), environ 11 × 10 × 13 m : un bloc massif à grandes faces de fracture planes (joints presque verticaux, lits presque plats), 2 à 3 cassures obliques sur les angles, une masse secondaire fusionnée qui fait une marche, cannelures verticales légères (`flutes`). Validé en assemblage.
  - Kit complet exporté (`Models/Nature/Rock_Chalk/`, 2026-11-25) : `Rock_Chalk_01` bloc générique (n'importe quelle orientation), `Rock_Chalk_02` grande face plate (16 × 10 × 20 m, face vers −Y), `Rock_Chalk_03` angle (deux faces −Y et −X, arête vers (−1, −1)), `Rock_Chalk_04` rebord sommital (18 × 11 × 7 m, dessus plat, front en léger surplomb vers −Y).
  - **Rôles au placement** : un bloc prend n'importe quelle rotation ; une pièce à face est tournée face vers l'extérieur de la falaise (±20°) ; un rebord est posé sur l'arête du haut. Inclinaison ±7° pour la craie (à pic). Défauts restant au test : arêtes de prismes visibles par endroits, quelques pieds non enfoncés (à régler au placement).
- **Autres familles exportées** (2026-11-25, validées en assemblage) : grès massif Zion (`Rock_Sandstone_01-03`, option `round`, le plus faible), colonnes Charyn (`Rock_Column_01-03`, type `columns`, le plus réussi), calcaire en lits Grand Canyon (`Rock_Limestone_01-03`, `top_jut` = lit du haut en surplomb), grès en dalles (`Rock_Layered_01-02` avec `Rock_Block_01`). Inclinaison au placement : colonnes ±2°, craie et grès massif ±6°, calcaire ±5°, dalles ±9°.
- **Très gros blocs érodés par le vent** (`Rock_Eroded_01-03`, type `eroded`, 35 à 45 m) : demande de l'utilisateur, « peu de roches mais très grosses, moins carrées, érodées par le vent ». Un cœur de 3 à 5 masses hautes côte à côte (bloc taillé + ellipsoïde), arrondi (`round`), alcôves (tafoni, découpes booléennes), encoche au pied (`notch`) et sillons horizontaux qui apparaissent et disparaissent (`grooves`). 5 à 6 blocs font une falaise de 34 m. Exportés (2026-11-25). Défaut signalé par l'utilisateur : des trous entre les blocs laissent voir le terrain.
  - Utilisés pour la méthode validée : [[07 - Habillage des falaises]].
  - **Pans pleine hauteur** (`Rock_Eroded_04-06`, 40 à 58 m de large, ~32 m de haut) : masses toutes proches du sommet (`lump_h`), masse arrière sur toute la largeur (`backfill`), alcôves plus petites (`taf_k`), encoche faible. Une seule rangée, voisins qui se chevauchent (`spacing` 0,45 à 0,6 dans `assembly_test`) : plus aucun jour. Validés et exportés (2026-11-25). Plus lisses que 01-03 (alcôves peu visibles).
- Exportés sans usage décidé : `Rock_Massif_01` (massif à piliers), `Rock_Face_01` (paroi de dalles, rejetée comme falaise).
- Premier bloc du kit : `Rock_Block_01` (`rk_build.py`, type `block`, graine 1404) : empilement de 4 à 6 dalles d'épaisseurs inégales, décalées et un peu tournées, cassées par des joints presque verticaux et des fractures obliques ; environ 12 × 12 × 9 m, 18 000 triangles, origine au centre, sans strates ni poussière cuites. Exporté, usage à décider.

Voir aussi : [[00 - Index Génération du terrain]] · [[F67 - Éléments naturels 3D|F67]]
