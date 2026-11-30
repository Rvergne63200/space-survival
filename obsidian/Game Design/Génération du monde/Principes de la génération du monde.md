---
tags: [jeu-colonie, game-design, generation]
---

# Principes de la génération du monde

Règles valables pour tous les éléments générés, reprises des choix de l'utilisateur, du game design et de la DA.

## Ordre de la génération

Choix de l'utilisateur (2026-11-24). Chaque étape lit le résultat des précédentes et ne les modifie jamais :

1. **Heightmap** : le relief ([[00 - Index Reliefs]]), sans rien savoir des étapes suivantes.
2. **Biomes** : identifiés sur la topologie du relief généré ([[00 - Index Biomes]], [[00 - Index Grands biomes]]).
3. **Rochers et décors** : posés selon le relief et les biomes ([[00 - Index Roches]]).
4. **Objets ramassables et structures** : posés en dernier, selon tout ce qui précède ([[00 - Index Ressources]], [[00 - Index Structures]]).

## Règles

- **Une géologie logique** : chaque élément a une cause (volcanisme, impacts, érosion, anciens cours d'eau), sans répétition visible ([[02 - Intention et piliers du style]]).
- **Les sources d'abord, le bruit ensuite** (choix de l'utilisateur, 2026-11-24) : la topologie décide où il peut y avoir des rochers (falaises, arêtes, pieds de pente, rebords de cratères, lits secs…) ; un bruit ne fait que varier la densité dans ces zones. Les plaines ont quelques rochers, à faible densité, mais jamais de formation spectaculaire (cheminée de fée, arche, aiguille) au milieu d'une plaine.
- **Planète morte** : aucune flore ni faune sauvage, pas d'eau liquide en surface ([[La planète]]). Les seules plantes sont celles que le joueur cultive en dôme.
- **Le relief d'abord** (confirmé par l'utilisateur, 2026-11-24) : les biomes sont une **conséquence de la topologie du terrain**, jamais l'inverse. La génération crée le relief sans rien savoir des biomes ; ils sont identifiés ensuite sur le terrain généré, les zones de sol comme les grands biomes ([[00 - Index Biomes]], [[00 - Index Grands biomes]], [[Biomes du relief]]).
- **Pas de formes fines dans la heightmap** : le terrain ne fait ni bosses ni pics. Une forme fine (aiguille, petite butte) est un modèle 3D.
- **Limite de la heightmap** : un point par mètre, pas de pente au-delà de 60 à 70° ni de cavité. Les parois verticales et les surplombs sont habillés par un kit de gros rochers modulaires, les arches et grottes sont des modèles ; jamais de paroi générée par le code ([[00 - Index Génération du terrain]]).
- **Déterministe** : tout est tiré de la seed et de la position ; un même monde est toujours le même, seuls les changements du joueur sont sauvegardés.
- **Monde infini** : à confirmer ([[O03 - Monde infini|O03]]).

Voir aussi : [[00 - Index Génération du monde]]
