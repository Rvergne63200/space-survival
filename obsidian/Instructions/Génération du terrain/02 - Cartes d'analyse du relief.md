---
tags: [jeu-colonie, instructions, generation]
---

# 02 - Cartes d'analyse du relief

Calculées sur la heightmap générée, sans la modifier. Elles servent aux biomes ([[Biomes du relief]]) et au placement ([[04 - Placement des rochers]]).

- **Pente** : angle de la normale du terrain avec la verticale (différences finies au mètre). Au-delà de 35 à 40° : falaise à habiller.
- **Courbure** (convexité / concavité, laplacien de la hauteur sur quelques mètres) : convexe = arêtes et rebords, où vont les arêtes rocheuses ; concave = creux et pieds de pente, où s'accumulent les éboulis.
- **Hauteur relative** : hauteur par rapport aux alentours (quelques dizaines de mètres) : sommets, pieds de falaise, fonds.
- **Distance à la falaise** : distance au bord le plus proche de la zone de forte pente, pour les talus et la densité des éboulis.
- Toutes sont des fonctions pures de la position (même résultat dans chaque chunk, aux bords compris).

Voir aussi : [[00 - Index Génération du terrain]]
