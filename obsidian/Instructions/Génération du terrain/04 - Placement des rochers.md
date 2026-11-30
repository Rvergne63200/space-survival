---
tags: [jeu-colonie, instructions, generation]
---

# 04 - Placement des rochers

Déterministe (seed et position), par cellules, chaque rocher appartenant à la cellule qui contient son origine.

## Où
- **Les sources d'abord** : la topologie décide où il peut y avoir des rochers (falaises, arêtes, pieds de pente, rebords de cratères, lits secs…), à partir des [[02 - Cartes d'analyse du relief]] et des biomes. Un **bruit (Perlin ou simplex)** ne fait que varier la densité à l'intérieur de ces zones : des amas denses, des zones dégagées (sable, roche mère).
- **Les plaines ne sont pas vides** : quelques rochers, à faible densité. Mais jamais de formation spectaculaire (cheminée de fée, arche, aiguille) au milieu d'une plaine : elles n'existent que là où leur source existe.

## Falaises : remplacer le mur par des blocs (kitbashing)
- **Méthode validée (2026-11-26)** : [[07 - Habillage des falaises]]. Elle remplace les règles ci-dessous quand elles diffèrent : une seule rangée de très grands pans pleine hauteur, aucun chevauchement entre modèles, éboulis en cônes.
- Pente au-delà du seuil (35 à 40°) : placer les **gros blocs** du kit **dans** la pente, enfoncés à moitié et qui se chevauchent : le but n'est pas de poser la roche sur le mur, mais de remplacer visuellement le mur de la heightmap par un empilement de blocs.
- **Courbure** : convexe → arêtes rocheuses ; concave → éboulis.

## Trois passes de tailles
1. **Gros** : d'énormes formations qui cassent la silhouette de la falaise.
2. **Moyens** : dans les interstices entre les gros.
3. **Petits** : éboulis à la base ([[06 - Talus et éboulis]]).

## Orientation et variation
- Rotation alignée **à moitié** (environ 50 %) sur la normale du terrain, plus une rotation aléatoire contrôlée sur les 3 axes : jamais tous droits ni parallèles.
- Échelle de 0,5 à 3 selon la passe.
- Un rocher ne passe pas sous un autre de la même passe s'il en disparaît entièrement ; les chevauchements entre gros blocs sont voulus.

Voir aussi : [[00 - Index Génération du terrain]] · [[Principes de la génération du monde]]
