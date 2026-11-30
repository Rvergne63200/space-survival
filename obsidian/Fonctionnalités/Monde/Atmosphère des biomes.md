---
tags: [jeu-colonie, fonctionnalite, monde, meteo]
---

# Atmosphère des biomes

Par temps clair, la brume de poussière et la lumière ambiante suivent les [[Biomes du relief]] autour de la caméra (demande de l'utilisateur, 2026-11-26 : une brume propre au biome, pas à la scène).

- `BiomeAtmosphere`, sur l'objet `Weather` de `0_World` à côté du `WeatherSystem` ; dossier `Scripts/Behaviours/Environment`. Réglages : asset `ScriptableObjects/Environment/BiomeAtmosphere` (`BiomeAtmosphereSettings`, menu Environment/Biome Atmosphere).
- **Profil d'un biome** : densité de la brume (exponentielle carrée) et sa couleur, couleurs de la lumière ambiante en dégradé (ciel, horizon, sol). Un biome absent de la liste prend le profil par défaut.
- **Valeurs de départ** *(proposition, d'après le tableau de [[04 - Couleur et lumière]])* :
  - défaut (plaines, collines, piémont, rebords de cratères) : brume 0,0018, couleur poussière, ambiance chaude ;
  - canyon 0,0035, falaises et talus 0,003 : brume un peu plus brune, ciel ambiant bleu-violet (ombres bleu-violet), sol rouge (lumière rebondie rougeâtre) ;
  - plateau 0,0022 ; dunes 0,0024, plus sableuses ; lits secs 0,0018, plus pâles.
- **Fondu** : toutes les 0,5 s, le biome est lu sous la caméra (poids 1) et sur deux anneaux de 8 points à 40 m (poids total 1) et 120 m (0,6) ; le mélange pondéré est atteint en environ `blendTime` (4 s). La brume ne saute donc pas entre une falaise et un talus.
- **Biome d'une position** : `ChunkManager.TryGetBiomeAt` dans le monde généré ; dans une scène faite à la main (sans `ChunkManager`), le composant `SceneBiome` de la scène donne un biome unique (`Exemple_01` : Canyon). Sans l'un ni l'autre, rien ne change (le `WeatherSystem` garde sa propre brume `clearFogDensity` / `hazeColor`).
- **Brume** : donnée au [[Météo|WeatherSystem]] comme brume de temps clair ; une tempête passe par-dessus comme avant.
- **Lumière ambiante** : mode dégradé, couleurs × `DayNightCycle.LightLevel` × `WeatherSystem.AmbientFactor` (un dégradé ignore `RenderSettings.ambientIntensity`, que règle le [[Cycle jour et nuit]]). Les réglages de la scène sont rendus quand le monde est déchargé.
- Le ciel n'est pas encore réglé par biome.

Voir aussi : [[Météo]] · [[Biomes du relief]] · [[Cycle jour et nuit]] · [[04 - Couleur et lumière]]
