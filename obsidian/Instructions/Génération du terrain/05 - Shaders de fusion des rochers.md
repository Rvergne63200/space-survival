---
tags: [jeu-colonie, instructions, generation]
---

# 05 - Shaders de fusion des rochers

Sans eux, les rochers ont l'air posés comme des autocollants. Projet en Built-in Render Pipeline : shaders écrits à la main (surface shaders).

- **Projection triplanaire** : la texture des rochers (et du terrain, déjà fait sur les pentes, voir [[Terrain procédural]]) projetée depuis les 3 axes, nette même sur une paroi à 90°.
- **Fusion avec le terrain** (terrain blending), l'étape la plus importante : le shader des rochers lit la couleur du sol du terrain sous eux et fait un dégradé doux à leur base (poussière accumulée) : le rocher sort du sol.
- **Texture de détail** haute fréquence (micro-fissures, grain) par-dessus, pour ne pas être lisse de près.
- **Strates en coordonnées du monde** : bandes horizontales de couleur (et de relief par la normal map) calculées à l'altitude du pixel, les mêmes partout : des rochers voisins partagent les mêmes couches, quelle que soit leur rotation.
  - Pas de lignes sombres nettes et régulières : sur le test d'assemblage du 2026-11-25, des lignes horizontales foncées tous les 9 m ont été jugées « horriblement laides et pas réalistes » par l'utilisateur. Les couches doivent varier en épaisseur et en teinte, de façon discrète.
- **Garder la texture cuite** de chaque modèle comme base, mais l'adoucir sur les objets agrandis : sa densité y tombe à 4-10 px/m et ses sillons ne se raccordent pas d'un pan à l'autre. Le détail en coordonnées du monde et les strates prennent le relais.
- **Rendu mat** : brillance 0,04 à 0,14 au plus, poussière plus mate encore.

## Mise en œuvre (2026-11-26)

- Shader `Nature/Rock World Blend` et composant `RockGroundBlend`, décrits dans [[Rendu des rochers]]. En essai sur `Exemple_01` ; passage dans le jeu : [[F71 - Fusion des rochers dans le jeu|F71]].
- Repère tangent : le calculer dans la fonction `vertex` (normale, tangente, bitangente du monde passées dans `Input`) et repasser la normale en espace tangent à la main. L'astuce `WorldNormalVector(IN, (1,0,0))` / `(0,1,0)` avec `INTERNAL_DATA` a donné des NaN (rochers noirs).
- Couleur du sol : lue dans la splatmap et les calques du terrain (valeurs globales), pas une couleur fixe : le pied du rocher prend la texture exacte du sol, puis sa couleur moyenne plus haut (projection depuis le haut étirée sur une paroi).

Voir aussi : [[00 - Index Génération du terrain]] · [[05 - Matériaux et textures]]
