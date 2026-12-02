---
tags: [jeu-colonie, fonctionnalite, joueur, camera]
---

# Caméra

Composant `CameraMovement`.

- Rotation à la souris (`sensibility`, 0.15), pitch limité à ±90°. La rotation est faite dans `Update`. La caméra suit `Target.position + offset` dans `LateUpdate`, y compris quand la rotation est verrouillée.
- **FOV au sprint** : le FOV augmente de `sprintFovIncrease` (+10°) quand `PlayerMovement.IsSprinting` est vrai, c'est-à-dire en sprint et plus vite que la marche. La transition est lissée (`fovChangeSpeed`) et le FOV de base est celui de la caméra.
- **Balancement de tête** (head bob, `headBobEnabled`) : quand le joueur marche au sol, la vue descend à chaque pas et se balance sur le côté une fois toutes les deux foulées. La cadence suit la distance parcourue (`walkStepLength` 2 m, `sprintStepLength` 2.5 m). Les amplitudes vont de la marche (`walkBobAmplitude`, 2.6 cm vertical, 3.8 cm latéral) au sprint (`sprintBobAmplitude`, 4.5 cm et 6.5 cm), et sont réduites en dessous de la vitesse de marche. Le balancement apparaît et disparaît en fondu (`bobFadeSpeed`) au démarrage, à l'arrêt et au saut. Il utilise `PlayerMovement.Grounded` (état au sol du dernier pas physique) et `PlayerMovement.HorizontalSpeed`, et s'ajoute à la position suivie dans `LateUpdate`.
- Peut être bloquée par l'option de mode `camera_movement_locked`.
- **Post-traitement** (Post Processing v2, projet en espace linéaire) : le prefab `PlayerCamera` porte un `PostProcessLayer` (HDR, anti-crénelage SMAA, MSAA coupé) qui lit les volumes de la couche `PostProcessing`, et un enfant `PostProcessVolume` global avec le profil `PlayerCamera_PostProfile` : tonemapping ACES, exposition +0,25, contraste +14, bloom et vignette légers ; **occlusion ambiante désactivée** (2026-12-02, décision de l'utilisateur). La MSVO fait des bandes bruitées sur le terrain lointain qui glissent en haut de l'écran quand la caméra s'inclinait (signalé le 2026-12-02) : zBias monté de 0,0001 à 0,001 sans effet ; la SAO (rayon en mètres) les supprimait mais assombrissait le sol proche ; l'intensité baissée de 0,7 à 0,35 ne suffisait pas : désactivée (la MSVO reste réglée dans le profil, intensité 0,35, zBias 0,001). Piste si besoin : effacer l'occlusion avec la distance dans une copie du shader de composition du package. Le profil de test `PostProfile_DesertTest` d'`Exemple_01` garde la MSVO. Le rendu est donc le même dans toutes les scènes ; un volume local d'une scène (couche `PostProcessing`, priorité > 0) peut le modifier. Le contour de l'objet pointé (`InteractableOutline`, `BeforeImageEffects`) passe avant le tonemapping.

Voir aussi : [[Déplacement du joueur]] · [[Modes de jeu et interfaces]]
