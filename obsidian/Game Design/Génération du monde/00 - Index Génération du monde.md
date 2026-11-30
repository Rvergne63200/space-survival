---
tags: [jeu-colonie, game-design, generation, index]
---

# Génération du monde

Tout ce que la génération procédurale doit placer dans le monde. Ces notes disent **ce qu'on veut voir** ; le fonctionnement du code est dans [[00 - Index Fonctionnalités]] (dossier `Monde`), le style dans [[06 - Environnement]].

## Comment lire
- Une note par élément, rangée dans le dossier de sa catégorie. Son nom commence par la catégorie (`Biome - Dunes`, `Relief - Dunes et étendues de sable`).
- Chaque index de catégorie liste ses notes avec leur état et un résumé d'une ligne : lis l'index, puis seulement les notes utiles.
- Le frontmatter de chaque note donne `categorie` et `etat`.
- Les règles valables pour tous les éléments et l'ordre de la génération (heightmap → biomes → rochers et décors → objets ramassables et structures) : [[Principes de la génération du monde]].

## Catégories
- [[00 - Index Grands biomes]] : les types de paysage de plusieurs kilomètres (plaines, canyons, escarpements, erg…), identifiés sur le relief généré.
- [[00 - Index Biomes]] : les zones du sol (matière, couleur, rochers), déduites du relief, et les sols.
- [[00 - Index Reliefs]] : les grandes formes du terrain (plaines, plateaux, canyons, dunes, cratères, volcans…).
- [[00 - Index Roches]] : les rochers et formations posés sur le relief (éboulis, arches, cheminées de fée…).
- [[00 - Index Souterrain]] : grottes, crevasses, poches de glace.
- [[00 - Index Structures]] : ce qui est fait par l'homme ou tombé du ciel (capsules, épaves…).
- [[00 - Index Ressources]] : gisements, objets ramassables, glace, échantillons scientifiques.

## États
- `dans le jeu` : généré aujourd'hui (lien vers la note `Fonctionnalités`).
- `en partie` : commencé, il reste du travail (lien vers la tâche).
- `prévu` : voulu, rien n'est fait.
- `à préciser` : voulu, mais la forme ou la place dans le monde n'est pas décidée.
- `exclu` : cité quelque part, mais contraire au concept.
- *(proposition)* : idée de Claude, pas encore validée.

## Ajouter un élément
- Une note `<Catégorie> - <Nom>.md` dans le dossier de sa catégorie, avec le même frontmatter et la même forme que ses voisines (ce que c'est, où, d'où vient l'idée, état, code ou tâche).
- Une ligne dans l'index de la catégorie.

Voir aussi : [[00 - Index Game Design]] · [[Paysages de la planète]] · [[Terrain procédural]]
