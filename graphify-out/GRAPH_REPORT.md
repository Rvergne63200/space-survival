# Graph Report - Space Survival  (2026-11-23)

## Corpus Check
- 414 files · ~196,456 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1645 file(s) not represented in the graph (top: .meta 1026, .mat 211, .asset 95)
- WARNING: 1645 of 2190 files seen (75%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3903 nodes · 9580 edges · 220 communities (162 shown, 58 thin omitted)
- Extraction: 85% EXTRACTED · 15% INFERRED · 0% AMBIGUOUS · INFERRED: 1403 edges (avg confidence: 0.89)
- Token cost: 497,038 input · 0 output

## Graph Freshness
- Built from commit: `f5e4b906`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- 00 - Index À faire.md
- StructureData
- PlayerInventory
- CoalGeneratorAnimator
- TMP_Text
- Builder Placement
- Material
- SolarPanel
- Corridor
- NotificationUI.Show
- VisualElement
- Distribution Panel Core
- InteractableOutline
- Save System
- Scripts de référence
- dome_build.py
- Energy Network Manager
- Network Map UI
- system_collections
- pill
- Landing Capsule Blender Build
- CablePlacer
- Package Lock A
- Drill
- TerrainShape.TerrainShape
- Map Utility & Minimap
- Package Lock B
- Package Lock C
- Tunnel Blender Build
- ElectricCable
- Package Lock D
- Input Actions
- ground_build.py
- Label
- IInterractable.GetInfo
- cbox
- ControlPanel
- ChunkManager
- PlayerMovement
- Airlock Animator
- Distribution Panel UI
- Scripts de référence
- TextMeshProFloatingText
- CraftingStationAnimator
- al_build.py
- TMP_TextEventHandler
- UI Manager
- CraftingStationUI
- ModeManager
- cp_build.py
- Vector3
- PlayerInputActions
- Item
- SolarPanelAnimator
- ModelImportSetup
- 00 - Index Pipeline 3D.md
- st_build (2)
- DrillAnimator
- SaveableObject
- ChatController
- dependencies
- bmesh
- TMP_TextSelector_B
- TMP_FrameRateCounter
- Scripts (`Assets/Scripts/`)
- DayNightCycle
- Transform
- 00 - Index Fonctionnalités.md
- BuildingPowerPanel
- BuildingInterior
- WeatherSystem
- 00 - Index Code.md
- ws_build.py
- Terrain procédural.md
- RelayAntennaAnimator
- PlayerManager
- EnergyDevice
- CameraMovement
- packages-lock (2)
- FlashlightBeam
- TMP_TextInfoDebugTool
- BatteryAnimator
- WindTurbineAnimator
- SubclassPicker.cs
- BuiltStructure
- cs_anim
- dr_build
- StorageContainer
- PlayerInputActions (3)
- ItemSlot
- TestMachine
- SkewTextExample
- 00 - Index Game Design.md
- packages-lock (3)
- packages-lock (4)
- packages-lock (5)
- TMP_UiFrameRateCounter
- ControlPanelAnimator
- Menaces et lisibilité
- PlaceableItemData
- PlayerStats
- Données des items
- ConnectorPreview.Destroy
- TerrainCraters
- SubclassPicker
- PlayerInputActions (4)
- EnergyStorage
- Root
- com.unity.performance.profile-analyzer@1.3.3
- packages-lock (7)
- DunesSettings
- LandingCapsuleAnimator
- TerrainNoise
- TerrainMask
- PlainsSettings
- Technologie humaine
- InterfaceManager
- TMPro
- CoalGenerator
- Déplacement du joueur.md
- BenchmarkType
- Fonctionnalités implémentées
- WallScreenAnimator
- com.unity.modules.adaptiveperformance@1.0.0
- dependencies
- packages-lock (8)
- PlateausSettings
- Stat
- DeathScreenUI
- PlayerSpawnPoint
- ItemStorage
- dependencies
- packages-lock (11)
- zfight (2)
- CameraController
- Game design
- SceneLoadingManager
- ObjectSpin
- Scripts (`Assets/Scripts/`)
- PauseMenuUI
- À faire
- StatBarUI
- Points ouverts du game design
- ParentedUI
- Space Survival (nom provisoire)
- Bible de direction artistique : [NOM DU JEU]
- Intention et piliers du style
- DistributionPanel
- com.unity.settings-manager
- 14 - Production Unity.md
- TerrainShape
- PlayerInventory
- Outils scientifiques
- com.unity.modules.ai
- À éviter et check-list
- com.unity.modules.androidjni
- com.coplaydev.unity-mcp@https://github.com/CoplayDev/unity-mc...
- com.unity.collab-proxy@2.12.4
- EnergyNetworkManager
- PickupInfoGroupUI
- com.unity.modules.accessibility@1.0.0
- packages-lock (14)
- com.unity.modules.assetbundle@1.0.0
- Assembly-CSharp
- Direction
- com.unity.modules.imageconversion@1.0.0
- com.unity.modules.ui@1.0.0
- TerrainShapeSettings
- com.unity.modules.unitywebrequest@1.0.0
- manifest (3)
- manifest (4)
- manifest (5)
- com.unity.modules.unitywebrequestaudio@1.0.0
- manifest.json
- manifest (8)
- com.unity.modules.vr@1.0.0
- manifest (10)
- manifest (11)
- manifest (12)
- com.unity.timeline@1.8.12
- manifest (14)
- manifest (15)
- com.unity.modules.screencapture@1.0.0
- manifest (17)
- manifest (18)
- ChargingStation
- manifest (20)
- Instructions
- manifest (22)
- Fiche du jeu
- manifest (24)
- manifest (25)
- Progression de la partie
- manifest (27)
- manifest (28)
- TerrainGenerator
- manifest (30)
- manifest (31)
- manifest (32)
- IStorageMachine
- Mode
- TerrainPreview.Render3D
- Ressources vitales
- CLAUDE
- math
- TMP_ExampleScript_01
- Couleur et lumière
- Prompts IA
- DryRiversSettings
- ItemGaugeUnit
- ToolData.cs
- DryLakesSettings
- RegionsSettings

## God Nodes (most connected - your core abstractions)
1. `Builder` - 90 edges
2. `DistributionPanel` - 78 edges
3. `EnergyDevice` - 76 edges
4. `SaveManager` - 69 edges
5. `PlayerInventory` - 66 edges
6. `EnergyNetworkManager` - 58 edges
7. `Historique - Features` - 53 edges
8. `CoalGeneratorAnimator` - 51 edges
9. `Item` - 51 edges
10. `Dome` - 48 edges

## Surprising Connections (you probably didn't know these)
- `Inventaire du joueur` --references--> `PlayerInventory`  [INFERRED]
  obsidian/Fonctionnalités/Inventaire/Inventaire du joueur.md → Assets/Scripts/Behaviours/Entities/Player/PlayerInventory.cs
- `CablePlacer` --references--> `CableItemData`  [INFERRED]
  obsidian/Fonctionnalités/Énergie/Câble électrique.md → Assets/Scripts/Utilities/Item/CableItemData.cs
- `DistributionPanelUI` --references--> `DistributionPanelSettingsView`  [INFERRED]
  obsidian/Fonctionnalités/Énergie/Tableau de distribution.md → Assets/Scripts/Behaviours/UI/Energy/DistributionPanelSettingsView.cs
- `Scripts de référence` --references--> `aim()`  [INFERRED]
  obsidian/Instructions/Pipeline 3D/17 - Scripts de référence.md → ArtPipeline/Blender/bt_build.py
- `Scripts de référence` --references--> `export()`  [INFERRED]
  obsidian/Instructions/Pipeline 3D/17 - Scripts de référence.md → ArtPipeline/Blender/bt_build.py

## Import Cycles
- None detected.

## Communities (220 total, 58 thin omitted)

### Community 0 - "00 - Index À faire.md"
Cohesion: 0.08
Nodes (18): B21 - Curseur visible après Échap, B26 - Flag identified des objets ramassables, F06 - Vrai glisser-déposer, F17 - Contour masqué par les obstacles, F20 - Recettes à plusieurs résultats, F27 - Réseau d'oxygène, F38 - Position du sac de mort, F50 - Réseau électrique complet (+10 more)

### Community 1 - "StructureData"
Cohesion: 0.06
Nodes (29): BuildWheelUI, Instance, IsOpen, AirlockData, SnapDistance, CorridorData, ExtensionLength, ExtensionPiece (+21 more)

### Community 2 - "PlayerInventory"
Cohesion: 0.09
Nodes (30): SubclassPicker, HeldAction, AbstractModifier, EnduranceModifier, LifeModifier, StatModifier, ConsummableData, ApplyModifiersAction (+22 more)

### Community 3 - "CoalGeneratorAnimator"
Cohesion: 0.11
Nodes (9): CoalGeneratorAnimator, ChimneyHeight, CollarRotation, IsBusy, IsHatchOpen, IsRunning, MinChimneyHeight, SmokePoint (+1 more)

### Community 4 - "TMP_Text"
Cohesion: 0.05
Nodes (10): EnvMapAnimator, TeleType, TextConsoleSimulator, TMP_TextEventCheck, VertexColorCycler, VertexJitter, VertexAnim, VertexShakeA (+2 more)

### Community 5 - "Builder Placement"
Cohesion: 0.06
Nodes (10): Builder, CorridorStructure, Inventory, IsActive, Source, Blocked, R13 - Snapping entre points de connexion, CablePlacer (+2 more)

### Community 6 - "Material"
Cohesion: 0.10
Nodes (10): BuildUtility, BlueprintMaterial, Socket, InteractionDistance, CorridorPieces, Piece, OwnedMeshes, Historique - Refontes (+2 more)

### Community 7 - "SolarPanel"
Cohesion: 0.13
Nodes (8): SolarPanel, Generation, WindTurbine, Generation, Protecting, Wind, F49 - Génération d'énergie, Panneau solaire

### Community 8 - "Corridor"
Cohesion: 0.07
Nodes (21): Airlock, All, DoorsBusy, IsBuilt, SaveKey, State, Corridor, All (+13 more)

### Community 9 - "NotificationUI.Show"
Cohesion: 0.14
Nodes (8): NotificationType, Info, Warning, NotificationUI, Instance, Message, Messages au joueur, Équipement et jetpack

### Community 10 - "VisualElement"
Cohesion: 0.17
Nodes (3): MainMenuUI, SaveSlotInfo, Menu principal

### Community 11 - "Distribution Panel Core"
Cohesion: 0.04
Nodes (47): DistributionPanel, BatteryChargeSupplied, BatteryThreshold, Building, ChargeRequest, ChargeRoom, ChargeSupplied, ConsumedEnergy (+39 more)

### Community 12 - "InteractableOutline"
Cohesion: 0.10
Nodes (8): CameraManager, Camera, Instance, Target, CameraContext, CameraManager, InteractableOutline, Contour de l'objet pointé

### Community 13 - "Save System"
Cohesion: 0.07
Nodes (18): ItemSlotSaveData, PlayerSaveData, SaveData, StatSaveData, TerrainEditSaveData, WorldTimeSaveData, SaveManager, HasSave (+10 more)

### Community 14 - "Scripts de référence"
Cohesion: 0.16
Nodes (14): aim(), bank_body(), boss(), build(), cabinet_body(), clear(), export(), louvers() (+6 more)

### Community 15 - "dome_build.py"
Cohesion: 0.24
Nodes (13): add_box(), build_base(), build_frame(), build_glass(), build_wall(), curved_slab(), dome_sphere(), make_mats() (+5 more)

### Community 16 - "Energy Network Manager"
Cohesion: 0.16
Nodes (4): EnergyNetworkManager, HasInstance, Instance, Network

### Community 19 - "pill"
Cohesion: 0.13
Nodes (26): beam(), pill(), prism_x(), animate(), arm_k(), mast_k(), build_arm(), build_base() (+18 more)

### Community 20 - "Landing Capsule Blender Build"
Cohesion: 0.11
Nodes (27): belt(), _copy_into(), _bevel_tmp(), animate(), build_body(), build_door(), build_door_frames(), build_exterior() (+19 more)

### Community 21 - "CablePlacer"
Cohesion: 0.13
Nodes (5): CablePlacer, Inventory, Source, BuildModeUI, Instance

### Community 22 - "Package Lock A"
Cohesion: 0.08
Nodes (28): dependencies, depth, source, version, dependencies, depth, source, version (+20 more)

### Community 23 - "Drill"
Cohesion: 0.13
Nodes (9): Drill, CanSwitchMachine, Gauge, GaugeText, IsFull, MachineName, MachineOn, Ore (+1 more)

### Community 24 - "TerrainShape.TerrainShape"
Cohesion: 0.15
Nodes (11): TerrainCraters, TerrainDryLakes, TerrainDryRivers, TerrainDunes, TerrainPlains, TerrainPlateaus, TerrainRegions, ITerrainFeature (+3 more)

### Community 25 - "Map Utility & Minimap"
Cohesion: 0.18
Nodes (4): MapUtility, ContourSegment, MinimapUI, Minimap

### Community 26 - "Package Lock B"
Cohesion: 0.07
Nodes (30): dependencies, depth, source, version, dependencies, depth, source, version (+22 more)

### Community 27 - "Package Lock C"
Cohesion: 0.07
Nodes (31): dependencies, depth, source, url, version, dependencies, depth, source (+23 more)

### Community 28 - "Tunnel Blender Build"
Cohesion: 0.18
Nodes (24): add_body(), add_flange(), add_rib(), f_dir(), glass_poly(), hollow_sweep(), pane(), path_frame() (+16 more)

### Community 29 - "ElectricCable"
Cohesion: 0.11
Nodes (9): ElectricCable, End, SaveKey, Start, State, CableItemData, Material, MetersPerItem (+1 more)

### Community 30 - "Package Lock D"
Cohesion: 0.06
Nodes (34): dependencies, depth, source, version, dependencies, depth, source, version (+26 more)

### Community 31 - "Input Actions"
Cohesion: 0.08
Nodes (8): @PlayerInputActions, asset, bindingMask, bindings, controlSchemes, devices, ICameraActions, R06 - PlayerInputActions jamais libérés

### Community 32 - "ground_build.py"
Cohesion: 0.19
Nodes (7): build(), cyc(), lerp(), save_png(), srgb(), sstep(), TileNoise

### Community 33 - "Label"
Cohesion: 0.07
Nodes (14): ClockUI, HeldItemUI, HeldItem, ItemCollectionUI, SlotsUI, ItemSlotUI, Element, ItemStorageUI (+6 more)

### Community 35 - "cbox"
Cohesion: 0.13
Nodes (30): animate(), build_body(), build_chimney_base(), build_collar(), build_fan(), build_hatch(), build_head(), build_hopper() (+22 more)

### Community 36 - "ControlPanel"
Cohesion: 0.20
Nodes (4): ControlPanel, Consumer, DisplayName, IsPowered

### Community 37 - "ChunkManager"
Cohesion: 0.17
Nodes (4): ChunkManager, Instance, Seed, TerrainEdits

### Community 38 - "PlayerMovement"
Cohesion: 0.06
Nodes (10): IActionsActions, IMovementActions, PlayerInterractor, PlayerMovement, forwardDirection, Grounded, HorizontalSpeed, IsSprinting (+2 more)

### Community 39 - "Airlock Animator"
Cohesion: 0.19
Nodes (6): AirlockAnimator, InnerOpen, IsBusy, OuterOpen, Pressurized, Scripts d'animation C# (runtime)

### Community 40 - "Distribution Panel UI"
Cohesion: 0.10
Nodes (6): ControlPanelUI, Instance, DistributionPanelSettingsView, Target, DistributionPanelUI, Instance

### Community 41 - "Scripts de référence"
Cohesion: 0.09
Nodes (34): bake_positions(), bilinear(), blur(), build(), build_mesh(), build_textures(), fields(), lerp() (+26 more)

### Community 42 - "TextMeshProFloatingText"
Cohesion: 0.11
Nodes (10): Benchmark01, Benchmark02, Benchmark03, Benchmark04, ShaderPropAnimator, SimpleScript, TextMeshProFloatingText, TextMeshSpawner (+2 more)

### Community 43 - "CraftingStationAnimator"
Cohesion: 0.21
Nodes (4): CraftingStationAnimator, HologramScreen, IsPowered, IsPrinting

### Community 44 - "al_build.py"
Cohesion: 0.10
Nodes (30): build_airlock_body(), build_connector(), build_fan(), build_leaf(), densify(), dome_surface_y(), door_leaf_poly(), finish2() (+22 more)

### Community 46 - "TMP_TextEventHandler"
Cohesion: 0.12
Nodes (11): TMP_TextEventHandler, CharacterSelectionEvent, LineSelectionEvent, LinkSelectionEvent, onCharacterSelection, onLineSelection, onLinkSelection, onSpriteSelection (+3 more)

### Community 47 - "UI Manager"
Cohesion: 0.12
Nodes (15): UIManager, ev_updatePlayerContext, Instance, PlayerContext, PlayerInventory, PlayerStats, UI, ParentUI (+7 more)

### Community 48 - "CraftingStationUI"
Cohesion: 0.07
Nodes (23): Crafter, Pickuper, CraftingStation, Current, IsUsable, Output, Power, Progress (+15 more)

### Community 49 - "ModeManager"
Cohesion: 0.15
Nodes (9): ModeManager, Instance, Mode, PlayingMode, Build, Default, Interface, Menu (+1 more)

### Community 50 - "cp_build.py"
Cohesion: 0.14
Nodes (15): animate(), build_body(), build_hologram(), sbox(), sp(), build_projector(), cham(), clear() (+7 more)

### Community 51 - "Vector3"
Cohesion: 0.11
Nodes (9): Dome, ConnectorPrefab, Connectors, InnerWallRadius, Model, Radius, Structure, DomeConnection (+1 more)

### Community 52 - "PlayerInputActions"
Cohesion: 0.14
Nodes (11): @Actions, ActionsActions, @Build, @ChangeHandedItem, @CloseInterfaces, @Drop, enabled, @Interract (+3 more)

### Community 53 - "Item"
Cohesion: 0.07
Nodes (17): DeathBag, Pickupable, SaveKey, SaveState, Item, Data, Gauge, GaugeRatio (+9 more)

### Community 54 - "SolarPanelAnimator"
Cohesion: 0.12
Nodes (8): SolarPanelAnimator, DeployProgress, HeadingAngle, IsDeployed, IsRotating, PanelFront, PanelUp, F65 - Intégration des modèles 3D

### Community 55 - "ModelImportSetup"
Cohesion: 0.15
Nodes (5): ModelImportSetup, Fichiers et import, Méthode qui marche (gisements, 2026-11-23), Textures, Export FBX

### Community 56 - "00 - Index Pipeline 3D.md"
Cohesion: 0.12
Nodes (13): Construction des modèles, Méthode technique, Pipeline 3D (Blender → Unity), Sommaire, Façon de travailler, Palette des matériaux, Dimensions de référence, Stockage et empilage (+5 more)

### Community 57 - "st_build (2)"
Cohesion: 0.20
Nodes (13): build(), cabinet_body(), cabinet_doors(), cham(), clear(), collisions(), crate_body(), crate_lids() (+5 more)

### Community 58 - "DrillAnimator"
Cohesion: 0.18
Nodes (5): DrillAnimator, DustPoint, IsBusy, IsDrilling, Powered

### Community 59 - "SaveableObject"
Cohesion: 0.10
Nodes (9): SaveId, SaveableObject, Id, IsRegistered, IsRuntime, PrefabKey, ComponentSaveData, ObjectSaveData (+1 more)

### Community 61 - "dependencies"
Cohesion: 0.08
Nodes (26): dependencies, depth, source, version, dependencies, depth, source, url (+18 more)

### Community 62 - "bmesh"
Cohesion: 0.22
Nodes (8): build_all(), build_size(), check(), check2(), faces_of(), islands_of(), overlap_area(), Erreurs à ne pas refaire

### Community 64 - "TMP_FrameRateCounter"
Cohesion: 0.13
Nodes (12): TMP_FrameRateCounter, FpsCounterAnchorPositions, BottomLeft, BottomRight, TopLeft, TopRight, TMPro_InstructionOverlay, FpsCounterAnchorPositions (+4 more)

### Community 65 - "Scripts (`Assets/Scripts/`)"
Cohesion: 0.25
Nodes (7): PlayerModeOptions, Options, Commentaires, Conventions de code, Gameplay et modèles, Nommage, Robustesse

### Community 66 - "DayNightCycle"
Cohesion: 0.11
Nodes (13): DayNightCycle, Day, Hour, Instance, IsDay, LightLevel, NightBrightness, NoonSunHeight (+5 more)

### Community 68 - "00 - Index Fonctionnalités.md"
Cohesion: 0.11
Nodes (6): F11 - Données propres à chaque exemplaire, F37 - Oxygène hors des zones respirables, Objets posés, Inventaire du joueur, Base de dômes, Dans le jeu aujourd'hui

### Community 69 - "BuildingPowerPanel"
Cohesion: 0.10
Nodes (16): BuildingOutlet, Building, OptionalDemand, SaveKey, BuildingPanelTerminal, Panel, BuildingPowerPanel, Building (+8 more)

### Community 70 - "BuildingInterior"
Cohesion: 0.29
Nodes (4): BuildingInterior, Radius, Zone, Intérieur des bâtiments

### Community 71 - "WeatherSystem"
Cohesion: 0.07
Nodes (20): WeatherSystem, AmbientFactor, Instance, IsStorm, IsStormComing, Seed, SkyFactor, SolarFactor (+12 more)

### Community 72 - "00 - Index Code.md"
Cohesion: 0.14
Nodes (7): R01 - Refonte du chargement de scènes, R02 - Persistance entre scènes, R05 - Prefab asset modifié au runtime, R09 - Système d'interaction extensible, Code Unity, Point ouvert, Sommaire

### Community 73 - "ws_build.py"
Cohesion: 0.20
Nodes (11): arc_pt(), build_body(), build_screen(), clear(), rect(), rho(), screen_uv(), setup() (+3 more)

### Community 74 - "Terrain procédural.md"
Cohesion: 0.12
Nodes (9): B10 - Pivot de ReplaceObject trop haut, F30 - Biomes, F32 - Ressources générées, F67 - Éléments naturels 3D, O03 - Monde infini, R15 - Ids uniques des objets de scène, Objets du décor, Dans le jeu aujourd'hui (+1 more)

### Community 75 - "RelayAntennaAnimator"
Cohesion: 0.20
Nodes (4): RelayAntennaAnimator, IsAntennaExtended, IsDishDeployed, IsRotating

### Community 76 - "PlayerManager"
Cohesion: 0.08
Nodes (17): PlayerManager, Instance, Inventory, IsDead, Player, SpawnedFromSave, Stats, ViewSource (+9 more)

### Community 77 - "EnergyDevice"
Cohesion: 0.08
Nodes (18): DisplayName, EnergyConsumer, Consumption, Demand, IsPowered, State, EnergyDevice, Cables (+10 more)

### Community 78 - "CameraMovement"
Cohesion: 0.14
Nodes (6): CameraMovement, Pitch, Target, Yaw, B07 - Ressenti des déplacements, Caméra

### Community 79 - "packages-lock (2)"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 80 - "FlashlightBeam"
Cohesion: 0.27
Nodes (3): FlashlightBeam, FlashlightAction, Lampe torche

### Community 82 - "BatteryAnimator"
Cohesion: 0.20
Nodes (6): BatteryAnimator, IsCharging, IsPowered, Level, BatteryIndicator, Batteries

### Community 83 - "WindTurbineAnimator"
Cohesion: 0.18
Nodes (3): WindTurbineAnimator, IsDeployed, WindStrength

### Community 85 - "BuiltStructure"
Cohesion: 0.19
Nodes (9): BuiltStructure, CostMultiplier, Data, Queue, Carte, ControlPanelUI, Panneau de contrôle, Portée (+1 more)

### Community 86 - "cs_anim"
Cohesion: 0.33
Nodes (13): build_anim(), clear(), head_clearance(), ik(), k_arm(), k_head(), k_laser(), k_plate() (+5 more)

### Community 87 - "dr_build"
Cohesion: 0.19
Nodes (14): animate(), build_body(), build_carriage(), build_head(), build_hologram(), sbox(), sp(), collisions() (+6 more)

### Community 88 - "StorageContainer"
Cohesion: 0.12
Nodes (14): StorageAnimator, CanOpen, IsBusy, IsOpen, StackPoint, StorageContainer, Above, Below (+6 more)

### Community 89 - "PlayerInputActions (3)"
Cohesion: 0.22
Nodes (6): @Movement, MovementActions, enabled, @Jump, @Move, @Sprint

### Community 90 - "ItemSlot"
Cohesion: 0.10
Nodes (15): Equipment, ItemCollection, MaxSize, Slots, ItemData, Description, Id, Model (+7 more)

### Community 91 - "TestMachine"
Cohesion: 0.22
Nodes (4): TestMachine, Items du réseau, Objets de test, Objets du réseau électrique

### Community 95 - "00 - Index Game Design.md"
Cohesion: 0.07
Nodes (33): F47 - Relais radio, Formes et silhouettes, Matériaux et textures, Environnement, Traces de vie ancienne, Colons, Direction artistique, La chaleur qui s'installe (+25 more)

### Community 96 - "packages-lock (3)"
Cohesion: 0.10
Nodes (21): dependencies, depth, source, url, version, depth, source, version (+13 more)

### Community 97 - "packages-lock (4)"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 98 - "packages-lock (5)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 99 - "TMP_UiFrameRateCounter"
Cohesion: 0.12
Nodes (8): Benchmark01_UGUI, DropdownSample, TMP_UiFrameRateCounter, FpsCounterAnchorPositions, BottomLeft, BottomRight, TopLeft, TopRight

### Community 100 - "ControlPanelAnimator"
Cohesion: 0.22
Nodes (5): ControlPanelAnimator, HologramScreen, IsBusy, IsPowered, Modèle

### Community 101 - "Menaces et lisibilité"
Cohesion: 0.67
Nodes (3): Les menaces, Menaces et lisibilité, Règles de lisibilité

### Community 102 - "PlaceableItemData"
Cohesion: 0.12
Nodes (15): PlacedObject, Data, IPlacementPreview, PreviewModel, PlaceableItemData, NotInCorridors, OutdoorOnly, PlacedPrefab (+7 more)

### Community 103 - "PlayerStats"
Cohesion: 0.18
Nodes (10): PlayerStats, StatName, Endurance, Health, Hunger, Oxygen, Thirst, SerializableKeyValuePair (+2 more)

### Community 104 - "Données des items"
Cohesion: 0.12
Nodes (18): EquipmentData, Slot, EquipmentSlot, Back, Body, Feet, Hands, Head (+10 more)

### Community 107 - "TerrainCraters"
Cohesion: 0.25
Nodes (6): CraterScale, CellSize, Chance, CratersSettings, MaxRadius, Scales

### Community 109 - "PlayerInputActions (4)"
Cohesion: 0.26
Nodes (4): @Camera, CameraActions, enabled, @Rotation

### Community 111 - "EnergyStorage"
Cohesion: 0.08
Nodes (19): EnergyGenerator, Generation, Output, Production, EnergyStorage, Capacity, Charge, Discharge (+11 more)

### Community 112 - "Root"
Cohesion: 0.22
Nodes (7): Root, SceneContext, Objets persistants, Ce que l'IA vérifie, Ce que l'utilisateur teste, Outils de test, Vérifier son travail

### Community 113 - "com.unity.performance.profile-analyzer@1.3.3"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.performance.profile-analyzer@1.3.3, com.unity.performance.profile-analyzer

### Community 114 - "packages-lock (7)"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 115 - "DunesSettings"
Cohesion: 0.33
Nodes (6): DunesSettings, BasinDepth, BasinThreshold, Height, Wavelength, WindAngle

### Community 116 - "LandingCapsuleAnimator"
Cohesion: 0.12
Nodes (10): LandingCapsuleAnimator, IsBusy, IsOpen, LandingCapsule, IsOpen, SaveKey, SaveState, LandingCapsuleDoor (+2 more)

### Community 118 - "TerrainMask"
Cohesion: 0.25
Nodes (6): TerrainMask, Matrix, Shape, Box, Cylinder, Terrain sous les constructions

### Community 119 - "PlainsSettings"
Cohesion: 0.29
Nodes (7): PlainsSettings, BaseHeight, HillAreaSize, HillHeight, HillSize, Relief, ReliefSize

### Community 120 - "Technologie humaine"
Cohesion: 0.20
Nodes (10): Dômes de verre et tunnels, La capsule, Outils du joueur, Principes, Production, Rations, Robots et IA, Serres (+2 more)

### Community 121 - "InterfaceManager"
Cohesion: 0.19
Nodes (8): InterfaceManager, HasOpenInterface, Modes de jeu et interfaces, Créer une interface, Interface du jeu (fenêtre qu'on ouvre), Mise en page, Textes, Éléments du HUD

### Community 122 - "TMPro"
Cohesion: 0.18
Nodes (3): TMP_DigitValidator, TMP_PhoneNumberValidator, TMPro

### Community 123 - "CoalGenerator"
Cohesion: 0.12
Nodes (12): CoalGenerator, CanSwitchMachine, CoalCount, Fuel, Gauge, GaugeText, Generation, MachineName (+4 more)

### Community 124 - "Déplacement du joueur.md"
Cohesion: 0.23
Nodes (4): B03 - Décollage en haut des pentes, F03 - Accroupissement, F68 - Bras et corps du joueur, R07 - CharacterController

### Community 125 - "BenchmarkType"
Cohesion: 0.33
Nodes (6): BenchmarkType, TEXTMESH_BITMAP, TMP_BITMAP_MOBILE, TMP_SDF, TMP_SDF_MOBILE, TMP_SDF__MOBILE_SSD

### Community 126 - "Fonctionnalités implémentées"
Cohesion: 0.20
Nodes (10): Bootstrap, Construction, Crafting, Fonctionnalités implémentées, Interaction, Interfaces, Inventaire, Joueur (+2 more)

### Community 127 - "WallScreenAnimator"
Cohesion: 0.30
Nodes (3): WallScreenAnimator, IsPowered, ScreenSurface

### Community 129 - "dependencies"
Cohesion: 0.17
Nodes (12): dependencies, com.unity.modules.ai@1.0.0, com.unity.modules.cloth@1.0.0, com.unity.modules.tilemap@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unitywebrequestassetbundle@1.0.0, com.unity.modules.vectorgraphics@1.0.0, com.unity.modules.unitywebrequestassetbundle (+4 more)

### Community 130 - "packages-lock (8)"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 132 - "PlateausSettings"
Cohesion: 0.29
Nodes (7): PlateausSettings, CanyonSize, CanyonWidth, EdgeWidth, Height, Strata, Threshold

### Community 133 - "Stat"
Cohesion: 0.16
Nodes (6): Stat, MaxValue, Value, StatMarker, Duration, Modifier

### Community 134 - "DeathScreenUI"
Cohesion: 0.17
Nodes (4): DeathScreenUI, Instance, IsOpen, Écran de mort

### Community 135 - "PlayerSpawnPoint"
Cohesion: 0.24
Nodes (6): PlayerSpawnPoint, SceneLoader, Fonctionnement actuel, Scènes, Scènes et chargement, Mort et réapparition

### Community 136 - "ItemStorage"
Cohesion: 0.11
Nodes (15): AirlockDoor, Airlock, Outer, EnergyDeviceInfo, Searcher, CurrentSearchedStorage, IInterractable, Searchable (+7 more)

### Community 137 - "dependencies"
Cohesion: 0.10
Nodes (20): dependencies, depth, hash, source, version, dependencies, depth, source (+12 more)

### Community 138 - "packages-lock (11)"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 139 - "zfight (2)"
Cohesion: 0.39
Nodes (5): geodesic_sphere(), hemisphere(), icosahedron(), orient_matrix(), stats()

### Community 140 - "CameraController"
Cohesion: 0.22
Nodes (5): CameraController, CameraModes, Follow, Free, Isometric

### Community 141 - "Game design"
Cohesion: 0.25
Nodes (8): Colonie, Concept, Exploration et science, Game design, Légende, Monde, Survie, À décider

### Community 143 - "ObjectSpin"
Cohesion: 0.25
Nodes (5): ObjectSpin, MotionType, Rotation, SearchLight, Translation

### Community 144 - "Scripts (`Assets/Scripts/`)"
Cohesion: 0.09
Nodes (16): StructureBlueprint, CostMultiplier, Data, SaveKey, SaveState, ISaveableComponent, SaveKey, EnvironmentSpawner (+8 more)

### Community 145 - "PauseMenuUI"
Cohesion: 0.23
Nodes (4): PauseMenuUI, Instance, IsOpen, Menu pause

### Community 146 - "À faire"
Cohesion: 0.25
Nodes (8): Bugs, Features, Historique, Identifiants, Optimisations, Prochains numéros libres, Refontes, À faire

### Community 147 - "StatBarUI"
Cohesion: 0.25
Nodes (4): PlayerStatsUI, StatBarUI, StatUIData, Stats du joueur

### Community 148 - "Points ouverts du game design"
Cohesion: 0.50
Nodes (4): Décisions en attente, Points ouverts du game design, Questions relevées en documentant le concept *(proposition)*, Écarts entre le concept et le jeu actuel

### Community 150 - "Space Survival (nom provisoire)"
Cohesion: 0.50
Nodes (4): Décisions en attente, Les parties du coffre, Pour commencer, Space Survival (nom provisoire)

### Community 151 - "Bible de direction artistique : [NOM DU JEU]"
Cohesion: 0.67
Nodes (3): Bible de direction artistique : [NOM DU JEU], Légende, Sommaire

### Community 152 - "Intention et piliers du style"
Cohesion: 0.67
Nodes (3): Intention, Intention et piliers du style, Les piliers du style

### Community 153 - "DistributionPanel"
Cohesion: 0.25
Nodes (8): PanelState, Fused, Loop, NoInput, Off, On, Shed, Starting

### Community 154 - "com.unity.settings-manager"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.settings-manager, com.unity.settings-manager

### Community 156 - "TerrainShape"
Cohesion: 0.24
Nodes (5): TerrainSample, TerrainShape, ChunkManager (singleton, scène Monde), Terrain procédural, TerrainGenerator (sur le prefab `Chunk`)

### Community 157 - "PlayerInventory"
Cohesion: 0.10
Nodes (7): PlayerInventory, HandedIndex, HandedSlot, HasPlayer, IsOpen, ToolBar, Historique - Bugs

### Community 158 - "Outils scientifiques"
Cohesion: 0.67
Nodes (3): Outils scientifiques, Scanner, Table d'observation

### Community 159 - "com.unity.modules.ai"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.ai

### Community 160 - "À éviter et check-list"
Cohesion: 0.50
Nodes (3): Check-list de validation pour chaque asset, À éviter, À éviter et check-list

### Community 161 - "com.unity.modules.androidjni"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.androidjni

### Community 164 - "EnergyNetworkManager"
Cohesion: 0.40
Nodes (5): NetworkState, NotLinked, Powered, SwitchedOff, Tripped

### Community 165 - "PickupInfoGroupUI"
Cohesion: 0.31
Nodes (3): PickupInfoGroupUI, Group, PickupInfoUI

### Community 167 - "packages-lock (14)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 170 - "Direction"
Cohesion: 0.50
Nodes (3): Direction, In, Out

### Community 173 - "TerrainShapeSettings"
Cohesion: 0.12
Nodes (8): TerrainShapeSettings, Craters, DryLakes, DryRivers, Dunes, Plains, Plateaus, Regions

### Community 180 - "manifest.json"
Cohesion: 0.17
Nodes (11): com.unity.modules.androidjni@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.particlesystem@1.0.0, com.unity.modules.wind@1.0.0, com.unity.visualscripting@1.9.11, com.unity.modules.audio, com.unity.modules.particlesystem, com.unity.modules.androidjni (+3 more)

### Community 192 - "ChargingStation"
Cohesion: 0.39
Nodes (3): ChargingStation, Consumption, Storage

### Community 194 - "Instructions"
Cohesion: 0.67
Nodes (3): Domaines, Instructions, Règles communes

### Community 196 - "Fiche du jeu"
Cohesion: 0.40
Nodes (5): En bref, Fiche du jeu, Pitch, Production, Ton

### Community 199 - "Progression de la partie"
Cohesion: 0.40
Nodes (5): Au départ, Développement, Fin de partie, Progression de la partie, Ressenti

### Community 206 - "IStorageMachine"
Cohesion: 0.20
Nodes (7): IStorageMachine, CanSwitchMachine, Gauge, GaugeText, MachineName, MachineOn, MachineState

### Community 208 - "Mode"
Cohesion: 0.29
Nodes (7): Mode, Airlock, Building, Corridor, Destroying, None, Placing

### Community 212 - "Ressources vitales"
Cohesion: 0.40
Nodes (5): Eau, Nourriture, Oxygène, Ressources vitales, Électricité

### Community 214 - "math"
Cohesion: 0.25
Nodes (9): build(), doors(), fans(), key(), state(), make_cracks(), extend(), lip_cracks() (+1 more)

### Community 215 - "TMP_ExampleScript_01"
Cohesion: 0.33
Nodes (4): TMP_ExampleScript_01, objectType, TextMeshPro, TextMeshProUGUI

### Community 218 - "Couleur et lumière"
Cohesion: 0.50
Nodes (4): Couleur et lumière, Extérieur, par zone, Intérieur des dômes, Le cycle jour / nuit est un outil émotionnel

### Community 219 - "Prompts IA"
Cohesion: 0.50
Nodes (3): Conseils, Prompt de base (image), Prompts IA

### Community 220 - "DryRiversSettings"
Cohesion: 0.40
Nodes (5): DryRiversSettings, AreaSize, Depth, Size, Width

### Community 223 - "ItemGaugeUnit"
Cohesion: 0.50
Nodes (4): ItemGaugeUnit, Energy, Oxygen, Wear

### Community 224 - "ToolData.cs"
Cohesion: 0.50
Nodes (3): ToolConsumptionMode, Continuous, PerUse

### Community 225 - "DryLakesSettings"
Cohesion: 0.50
Nodes (4): DryLakesSettings, Depth, Size, Threshold

### Community 226 - "RegionsSettings"
Cohesion: 0.50
Nodes (4): RegionsSettings, Size, WarpSize, WarpStrength

## Knowledge Gaps
- **492 isolated node(s):** `Instance`, `Seed`, `TerrainEdits`, `Instance`, `IsOpen` (+487 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1128 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **58 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Modélisation Blender` connect `al_build.py` to `cbox`, `SolarPanel`, `Corridor`, `pill`, `00 - Index Pipeline 3D.md`, `Tunnel Blender Build`?**
  _High betweenness centrality (0.130) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `Builder` (e.g. with `Historique - Bugs` and `Historique - Optimisations`) actually correct?**
  _`Builder` has 10 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Instance`, `Seed`, `TerrainEdits` to the rest of the system?**
  _492 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `00 - Index À faire.md` be split into smaller, more focused modules?**
  _Cohesion score 0.07510204081632653 - nodes in this community are weakly interconnected._
- **Why does `Airlock` connect `Corridor` to `Label`, `StructureData`, `Builder Placement`, `Material`, `Airlock Animator`, `ItemStorage`, `ConnectorPreview.Destroy`, `TextMeshProFloatingText`, `al_build.py`, `system`, `Scripts (`Assets/Scripts/`)`, `BuiltStructure`, `SolarPanelAnimator`, `Map Utility & Minimap`, `SaveableObject`, `PlayerInventory`?**
  _High betweenness centrality (0.127) - this node is a cross-community bridge._
- **Should `StructureData` be split into smaller, more focused modules?**
  _Cohesion score 0.06463414634146342 - nodes in this community are weakly interconnected._
- **Why does `add_revolve()` connect `al_build.py` to `cbox`, `Scripts de référence`, `Scripts de référence`, `dome_build.py`, `pill`, `Landing Capsule Blender Build`, `math`, `dr_build`, `st_build (2)`?**
  _High betweenness centrality (0.062) - this node is a cross-community bridge._