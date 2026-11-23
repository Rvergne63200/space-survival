---
tags: [jeu-colonie, a-faire, bug, mouvement]
id: B07
categorie: Bug
feature: Mouvement
statut: en cours
---

# B07 - Ressenti des déplacements

Donner une vraie sensation de déplacement quand on marche ou qu'on court.

- [x] Balancement de tête (head bob) léger à la marche, plus marqué au sprint : voir [[Caméra]].
- [ ] À tester en jeu et régler si besoin : amplitudes (`walkBobAmplitude`, `sprintBobAmplitude`), longueur de pas (`walkStepLength`, `sprintStepLength`), fondu (`bobFadeSpeed`) sur `CameraMovement`.
- [ ] Ensuite, si besoin : `baseSpeed`, `sprintSpeed`, `acceleration`, `jumpHeight`, `gravityMultiplier`, FOV de base (60° vertical).
- Bras et corps visibles : tâche à part, [[F68 - Bras et corps du joueur|F68]].

Voir aussi : [[Déplacement du joueur]]
