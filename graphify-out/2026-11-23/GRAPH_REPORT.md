# Graph Report - Space Survival  (2026-11-23)

## Corpus Check
- 413 files · ~198,713 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1654 file(s) not represented in the graph (top: .meta 1032, .mat 212, .asset 95)
- WARNING: 1654 of 2204 files seen (75%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3927 nodes · 9638 edges · 212 communities (157 shown, 55 thin omitted)
- Extraction: 85% EXTRACTED · 15% INFERRED · 0% AMBIGUOUS · INFERRED: 1403 edges (avg confidence: 0.89)
- Token cost: 497,038 input · 0 output

## Graph Freshness
- Built from commit: `2ed5387d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- 00 - Index À faire.md
- StructureData
- PlayerInventory
- CoalGeneratorAnimator
- TMP_Text
- Builder Placement
- LandingCapsule
- ItemData
- Corridor
- NotificationUI.Show
- VisualElement
- Distribution Panel Core
- InteractableOutline
- SaveManager
- Scripts de référence
- add_revolve
- Energy Network Manager
- Network Map UI
- system_collections
- pill
- Landing Capsule Blender Build
- CablePlacer
- Package Lock A
- Drill
- TerrainNoise
- Map Utility & Minimap
- Package Lock B
- Package Lock C
- Tunnel Blender Build
- ElectricCable
- Package Lock D
- Input Actions
- Label
- ItemCollectionUI
- IInterractable.GetInfo
- SaveableObject
- oct_cyl
- ChunkManager
- PlayerMovement
- Airlock Animator
- Distribution Panel UI
- dp_build.py
- TextMeshProFloatingText
- Transform
- al_build.py
- TMP_TextEventHandler
- UI Manager
- CraftingStationUI
- ModeManager
- cp_build.py
- Vector3
- PlayerInputActions
- wt_build.py
- SolarPanelAnimator
- ModelImportSetup
- 00 - Index Pipeline 3D.md
- st_build (2)
- DrillAnimator
- Sauvegarde
- Scripts (`Assets/Scripts/`)
- dependencies
- bmesh
- TMP_TextSelector_B
- Material
- DayNightCycle
- ParentedUI
- 00 - Index Fonctionnalités.md
- BuildingPowerPanel
- GameObject
- WeatherSystem
- Code Unity
- ws_build.py
- La planète.md
- RelayAntennaAnimator
- PlayerManager
- EnergyDevice
- CameraMovement
- packages-lock (2)
- rk_build.py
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
- EnergyConsumer
- PlayerContext
- Item
- 00 - Index Game Design.md
- packages-lock (3)
- packages-lock (4)
- packages-lock (5)
- UIDocument
- ControlPanelAnimator
- dp_hd.py
- BuildUtility
- ItemStorageUI
- Historique - Refontes
- ConnectorPreview.Destroy
- TerrainCraters
- SubclassPicker
- PlayerInputActions (4)
- EnergyStorage
- dp_v3.py
- com.unity.performance.profile-analyzer@1.3.3
- packages-lock (7)
- DunesSettings
- LandingCapsuleAnimator
- SolarPanel
- TerrainMask
- PlainsSettings
- Technologie humaine
- PlaceableItemData
- TMPro
- ObjectSpin
- ground_build.py
- BenchmarkType
- Fonctionnalités implémentées
- WallScreenAnimator
- com.unity.modules.adaptiveperformance@1.0.0
- dependencies
- packages-lock (8)
- PlateausSettings
- Stat
- DeathScreenUI
- CorridorPieces.Build
- ItemStorage
- dependencies
- packages-lock (11)
- Game design
- CameraController
- EnergyStorage
- Déplacement du joueur.md
- geodesic.py
- DryRiversSettings
- PauseMenuUI
- À faire
- StatBarUI
- TerrainNoise
- Ressources vitales
- TMP_TextSelector_A
- À éviter et check-list
- TerrainDryLakes
- DistributionPanel
- com.unity.settings-manager
- make_cracks
- TerrainShape.Sample
- PlayerInventory
- Sommaire
- com.unity.modules.ai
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
- manifest (20)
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
- TerrainPreview.Render3D
- Appareils électriques.md
- CLAUDE
- al_anim.py
- Couleur et lumière
- Prompts IA
- TerrainShape.TerrainShape
- ItemGaugeUnit
- ToolData.cs

## God Nodes (most connected - your core abstractions)
1. `Builder` - 90 edges
2. `DistributionPanel` - 78 edges
3. `EnergyDevice` - 76 edges
4. `SaveManager` - 69 edges
5. `PlayerInventory` - 66 edges
6. `EnergyNetworkManager` - 58 edges
7. `Historique - Features` - 53 edges
8. `Item` - 51 edges
9. `CoalGeneratorAnimator` - 51 edges
10. `Dome` - 48 edges

## Surprising Connections (you probably didn't know these)
- `Inventaire du joueur` --references--> `PlayerInventory`  [INFERRED]
  obsidian/Fonctionnalités/Inventaire/Inventaire du joueur.md → Assets/Scripts/Behaviours/Entities/Player/PlayerInventory.cs
- `CablePlacer` --references--> `CableItemData`  [INFERRED]
  obsidian/Fonctionnalités/Énergie/Câble électrique.md → Assets/Scripts/Utilities/Item/CableItemData.cs
- `DistributionPanelUI` --references--> `DistributionPanelSettingsView`  [INFERRED]
  obsidian/Fonctionnalités/Énergie/Tableau de distribution.md → Assets/Scripts/Behaviours/UI/Energy/DistributionPanelSettingsView.cs
- `Fichiers et import` --references--> `ModelImportSetup`  [INFERRED]
  obsidian/Instructions/Pipeline 3D/09 - Textures.md → Assets/Scripts/Editor/ModelImportSetup.cs
- `Historique - Features` --references--> `BuildingInterior`  [INFERRED]
  obsidian/A faire/Historique/Historique - Features.md → Assets/Scripts/Behaviours/Build/BuildingInterior.cs

## Import Cycles
- None detected.

## Communities (212 total, 55 thin omitted)

### Community 0 - "00 - Index À faire.md"
Cohesion: 0.06
Nodes (27): B21 - Curseur visible après Échap, B26 - Flag identified des objets ramassables, F06 - Vrai glisser-déposer, F17 - Contour masqué par les obstacles, F20 - Recettes à plusieurs résultats, F27 - Réseau d'oxygène, F38 - Position du sac de mort, F50 - Réseau électrique complet (+19 more)

### Community 1 - "StructureData"
Cohesion: 0.08
Nodes (27): AirlockData, SnapDistance, CorridorData, ExtensionLength, ExtensionPiece, MaxExtension, MaxLength, MinExtensionLength (+19 more)

### Community 2 - "PlayerInventory"
Cohesion: 0.12
Nodes (22): HeldAction, AbstractModifier, EnduranceModifier, LifeModifier, StatModifier, ConsummableData, ApplyModifiersAction, HoldItemAction (+14 more)

### Community 3 - "CoalGeneratorAnimator"
Cohesion: 0.06
Nodes (22): CoalGeneratorAnimator, ChimneyHeight, CollarRotation, IsBusy, IsHatchOpen, IsRunning, MinChimneyHeight, SmokePoint (+14 more)

### Community 4 - "TMP_Text"
Cohesion: 0.04
Nodes (18): Benchmark04, ChatController, EnvMapAnimator, SkewTextExample, TeleType, TextConsoleSimulator, TMP_ExampleScript_01, objectType (+10 more)

### Community 5 - "Builder Placement"
Cohesion: 0.06
Nodes (16): Builder, CorridorStructure, Inventory, IsActive, Mode, Airlock, Building, Corridor (+8 more)

### Community 6 - "LandingCapsule"
Cohesion: 0.20
Nodes (6): LandingCapsule, IsOpen, SaveKey, SaveState, LandingCapsuleDoor, Capsule

### Community 7 - "ItemData"
Cohesion: 0.07
Nodes (25): Crafter, CraftingStation, Current, IsUsable, Output, Power, Progress, Recipes (+17 more)

### Community 8 - "Corridor"
Cohesion: 0.05
Nodes (23): Airlock, All, DoorsBusy, IsBuilt, SaveKey, State, Corridor, All (+15 more)

### Community 9 - "NotificationUI.Show"
Cohesion: 0.20
Nodes (7): NotificationType, Info, Warning, NotificationUI, Instance, Message, Messages au joueur

### Community 10 - "VisualElement"
Cohesion: 0.18
Nodes (3): MainMenuUI, SaveSlotInfo, Menu principal

### Community 11 - "Distribution Panel Core"
Cohesion: 0.04
Nodes (47): DistributionPanel, BatteryChargeSupplied, BatteryThreshold, Building, ChargeRequest, ChargeRoom, ChargeSupplied, ConsumedEnergy (+39 more)

### Community 12 - "InteractableOutline"
Cohesion: 0.10
Nodes (8): CameraManager, Camera, Instance, Target, CameraContext, CameraManager, InteractableOutline, Contour de l'objet pointé

### Community 13 - "SaveManager"
Cohesion: 0.09
Nodes (14): ComponentSaveData, ObjectSaveData, PlayerSaveData, SaveData, WorldTimeSaveData, SaveManager, HasSave, Instance (+6 more)

### Community 14 - "Scripts de référence"
Cohesion: 0.16
Nodes (18): aim(), bank_body(), belt(), boss(), build(), cabinet_body(), clear(), export() (+10 more)

### Community 15 - "add_revolve"
Cohesion: 0.13
Nodes (26): add_box(), add_cyl(), add_revolve(), add_screw(), finish(), zone_mats(), build_holo(), sbox() (+18 more)

### Community 16 - "Energy Network Manager"
Cohesion: 0.15
Nodes (4): EnergyNetworkManager, HasInstance, Instance, Appareils électriques

### Community 19 - "pill"
Cohesion: 0.13
Nodes (26): beam(), pill(), prism_x(), animate(), arm_k(), mast_k(), build_arm(), build_base() (+18 more)

### Community 20 - "Landing Capsule Blender Build"
Cohesion: 0.13
Nodes (24): animate(), build_body(), build_door(), build_door_frames(), build_exterior(), q(), build_interior(), q() (+16 more)

### Community 21 - "CablePlacer"
Cohesion: 0.15
Nodes (3): CablePlacer, Inventory, Source

### Community 22 - "Package Lock A"
Cohesion: 0.08
Nodes (28): dependencies, depth, source, version, dependencies, depth, source, version (+20 more)

### Community 23 - "Drill"
Cohesion: 0.12
Nodes (10): Drill, CanSwitchMachine, Gauge, GaugeText, IsFull, MachineName, MachineOn, Ore (+2 more)

### Community 25 - "Map Utility & Minimap"
Cohesion: 0.19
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
Cohesion: 0.12
Nodes (9): ElectricCable, End, SaveKey, Start, State, CableItemData, Material, MetersPerItem (+1 more)

### Community 30 - "Package Lock D"
Cohesion: 0.06
Nodes (34): dependencies, depth, source, version, dependencies, depth, source, version (+26 more)

### Community 31 - "Input Actions"
Cohesion: 0.08
Nodes (8): @PlayerInputActions, asset, bindingMask, bindings, controlSchemes, devices, ICameraActions, R06 - PlayerInputActions jamais libérés

### Community 32 - "Label"
Cohesion: 0.12
Nodes (7): ClockUI, ItemTooltip, BuildWheelUI, Instance, IsOpen, F54 - Cycle jour nuit et météo, Horloge

### Community 33 - "ItemCollectionUI"
Cohesion: 0.18
Nodes (5): ItemCollectionUI, SlotsUI, ItemSlotUI, Element, PlayerInventoryContentUI

### Community 35 - "SaveableObject"
Cohesion: 0.16
Nodes (7): SaveId, SaveableObject, Id, IsRegistered, IsRuntime, PrefabKey, ChunkManager (singleton, scène Monde)

### Community 36 - "oct_cyl"
Cohesion: 0.17
Nodes (18): animate(), build_body(), build_chimney_base(), build_collar(), build_fan(), build_hatch(), build_head(), build_hopper() (+10 more)

### Community 37 - "ChunkManager"
Cohesion: 0.13
Nodes (4): ChunkManager, Instance, Seed, TerrainEdits

### Community 38 - "PlayerMovement"
Cohesion: 0.06
Nodes (9): IActionsActions, IMovementActions, PlayerMovement, forwardDirection, Grounded, HorizontalSpeed, IsSprinting, Stats (+1 more)

### Community 39 - "Airlock Animator"
Cohesion: 0.19
Nodes (6): AirlockAnimator, InnerOpen, IsBusy, OuterOpen, Pressurized, Scripts d'animation C# (runtime)

### Community 40 - "Distribution Panel UI"
Cohesion: 0.15
Nodes (4): DistributionPanelSettingsView, Target, DistributionPanelUI, Instance

### Community 41 - "dp_build.py"
Cohesion: 0.22
Nodes (13): bake_positions(), bilinear(), build(), build_mesh(), build_textures(), fields(), lerp(), paint() (+5 more)

### Community 42 - "TextMeshProFloatingText"
Cohesion: 0.13
Nodes (8): Benchmark01, Benchmark02, Benchmark03, ShaderPropAnimator, SimpleScript, TextMeshProFloatingText, TextMeshSpawner, ConnectionPoint

### Community 43 - "Transform"
Cohesion: 0.10
Nodes (9): CraftingStationAnimator, HologramScreen, IsPowered, IsPrinting, StorageAnimator, CanOpen, IsBusy, IsOpen (+1 more)

### Community 44 - "al_build.py"
Cohesion: 0.16
Nodes (17): build_airlock_body(), build_connector(), build_fan(), build_leaf(), densify(), dome_surface_y(), door_leaf_poly(), finish2() (+9 more)

### Community 46 - "TMP_TextEventHandler"
Cohesion: 0.12
Nodes (11): TMP_TextEventHandler, CharacterSelectionEvent, LineSelectionEvent, LinkSelectionEvent, onCharacterSelection, onLineSelection, onLinkSelection, onSpriteSelection (+3 more)

### Community 47 - "UI Manager"
Cohesion: 0.11
Nodes (15): UIManager, ev_updatePlayerContext, Instance, PlayerContext, PlayerInventory, PlayerStats, UI, ParentUI (+7 more)

### Community 48 - "CraftingStationUI"
Cohesion: 0.20
Nodes (4): CraftingStationUI, RecipeSlotUI, Element, Recipe

### Community 49 - "ModeManager"
Cohesion: 0.09
Nodes (17): InterfaceManager, HasOpenInterface, ModeManager, Instance, Mode, PlayingMode, Build, Default (+9 more)

### Community 50 - "cp_build.py"
Cohesion: 0.14
Nodes (15): animate(), build_body(), build_hologram(), sbox(), sp(), build_projector(), cham(), clear() (+7 more)

### Community 51 - "Vector3"
Cohesion: 0.09
Nodes (10): Dome, ConnectorPrefab, Connectors, InnerWallRadius, Model, Radius, Structure, ConnectorPreview (+2 more)

### Community 52 - "PlayerInputActions"
Cohesion: 0.14
Nodes (11): @Actions, ActionsActions, @Build, @ChangeHandedItem, @CloseInterfaces, @Drop, enabled, @Interract (+3 more)

### Community 53 - "wt_build.py"
Cohesion: 0.32
Nodes (11): animate(), fold(), mast(), build_base(), build_blade(), build_mast(), build_nacelle(), build_rotor() (+3 more)

### Community 54 - "SolarPanelAnimator"
Cohesion: 0.14
Nodes (7): SolarPanelAnimator, DeployProgress, HeadingAngle, IsDeployed, IsRotating, PanelFront, PanelUp

### Community 55 - "ModelImportSetup"
Cohesion: 0.14
Nodes (6): ModelImportSetup, Fichiers et import, Méthode qui marche (gisements, 2026-11-23), Rochers (volumes fermés, `rk_build.py`, 2026-11-23), Textures, Export FBX

### Community 56 - "00 - Index Pipeline 3D.md"
Cohesion: 0.07
Nodes (24): Bible de direction artistique : [NOM DU JEU], Légende, Sommaire, Intention, Intention et piliers du style, Les piliers du style, Formes et silhouettes, Matériaux et textures (+16 more)

### Community 57 - "st_build (2)"
Cohesion: 0.18
Nodes (15): _bevel_tmp(), build(), cabinet_body(), cabinet_doors(), cham(), clear(), collisions(), crate_body() (+7 more)

### Community 58 - "DrillAnimator"
Cohesion: 0.19
Nodes (5): DrillAnimator, DustPoint, IsBusy, IsDrilling, Powered

### Community 59 - "Sauvegarde"
Cohesion: 0.38
Nodes (4): TerrainEditSaveData, TerrainFlattening, Sauvegarde, Terrain sous les constructions

### Community 60 - "Scripts (`Assets/Scripts/`)"
Cohesion: 0.09
Nodes (15): SubclassPicker, Bootstrapper, PlayerModeOptions, Options, EnvironmentSpawner, F31 - Structures générées, Assets, Organisation des dossiers (+7 more)

### Community 61 - "dependencies"
Cohesion: 0.08
Nodes (26): dependencies, depth, source, version, dependencies, depth, source, url (+18 more)

### Community 62 - "bmesh"
Cohesion: 0.22
Nodes (8): build_all(), build_size(), check(), check2(), faces_of(), islands_of(), overlap_area(), Erreurs à ne pas refaire

### Community 64 - "Material"
Cohesion: 0.07
Nodes (20): Benchmark01_UGUI, DropdownSample, TMP_FrameRateCounter, FpsCounterAnchorPositions, BottomLeft, BottomRight, TopLeft, TopRight (+12 more)

### Community 66 - "DayNightCycle"
Cohesion: 0.06
Nodes (23): Root, SceneContext, FlashlightBeam, DayNightCycle, Day, Hour, Instance, IsDay (+15 more)

### Community 68 - "00 - Index Fonctionnalités.md"
Cohesion: 0.10
Nodes (6): F11 - Données propres à chaque exemplaire, F37 - Oxygène hors des zones respirables, R01 - Refonte du chargement de scènes, R02 - Persistance entre scènes, Objets posés, Inventaire du joueur

### Community 69 - "BuildingPowerPanel"
Cohesion: 0.12
Nodes (14): BuildingOutlet, Building, OptionalDemand, SaveKey, BuildingPanelTerminal, Panel, BuildingPowerPanel, Building (+6 more)

### Community 70 - "GameObject"
Cohesion: 0.09
Nodes (10): AirlockDoor, Airlock, Outer, BuildingInterior, Radius, Zone, Searcher, CurrentSearchedStorage (+2 more)

### Community 71 - "WeatherSystem"
Cohesion: 0.07
Nodes (20): WeatherSystem, AmbientFactor, Instance, IsStorm, IsStormComing, Seed, SkyFactor, SolarFactor (+12 more)

### Community 72 - "Code Unity"
Cohesion: 0.67
Nodes (3): Code Unity, Point ouvert, Sommaire

### Community 73 - "ws_build.py"
Cohesion: 0.20
Nodes (11): arc_pt(), build_body(), build_screen(), clear(), rect(), rho(), screen_uv(), setup() (+3 more)

### Community 74 - "La planète.md"
Cohesion: 0.12
Nodes (12): F30 - Biomes, F32 - Ressources générées, Avancement, Choix de l'utilisateur (2026-11-23), F67 - Éléments naturels 3D, O03 - Monde infini, R15 - Ids uniques des objets de scène, Objets du décor (+4 more)

### Community 75 - "RelayAntennaAnimator"
Cohesion: 0.18
Nodes (4): RelayAntennaAnimator, IsAntennaExtended, IsDishDeployed, IsRotating

### Community 76 - "PlayerManager"
Cohesion: 0.11
Nodes (16): PlayerManager, Instance, Inventory, IsDead, Player, SpawnedFromSave, Stats, ViewSource (+8 more)

### Community 77 - "EnergyDevice"
Cohesion: 0.13
Nodes (12): DisplayName, EnergyDevice, Cables, CanSwitch, DeviceState, DisplayName, ForcedOff, IsOn (+4 more)

### Community 78 - "CameraMovement"
Cohesion: 0.15
Nodes (5): CameraMovement, Pitch, Target, Yaw, Caméra

### Community 79 - "packages-lock (2)"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 80 - "rk_build.py"
Cohesion: 0.18
Nodes (18): apply_mod(), bake(), build(), fbm(), high_poly(), hp_material(), low_poly(), make_material() (+10 more)

### Community 82 - "BatteryAnimator"
Cohesion: 0.20
Nodes (6): BatteryAnimator, IsCharging, IsPowered, Level, BatteryIndicator, Batteries

### Community 83 - "WindTurbineAnimator"
Cohesion: 0.12
Nodes (7): WindTurbineAnimator, IsDeployed, WindStrength, WindTurbine, Generation, Protecting, Wind

### Community 85 - "BuiltStructure"
Cohesion: 0.08
Nodes (16): BuiltStructure, CostMultiplier, Data, Structure, ControlPanel, Consumer, DisplayName, IsPowered (+8 more)

### Community 86 - "cs_anim"
Cohesion: 0.33
Nodes (13): build_anim(), clear(), head_clearance(), ik(), k_arm(), k_head(), k_laser(), k_plate() (+5 more)

### Community 87 - "dr_build"
Cohesion: 0.19
Nodes (14): animate(), build_body(), build_carriage(), build_head(), build_hologram(), sbox(), sp(), collisions() (+6 more)

### Community 88 - "StorageContainer"
Cohesion: 0.13
Nodes (12): StorageContainer, Above, Below, SaveKey, Stackable, StackPoint, StackSize, State (+4 more)

### Community 89 - "PlayerInputActions (3)"
Cohesion: 0.22
Nodes (6): @Movement, MovementActions, enabled, @Jump, @Move, @Sprint

### Community 90 - "ItemSlot"
Cohesion: 0.15
Nodes (7): ItemCollection, MaxSize, Slots, ItemSlot, ev_update, Item, Quantity

### Community 91 - "EnergyConsumer"
Cohesion: 0.11
Nodes (10): EnergyConsumer, Consumption, Demand, IsPowered, State, Network, TestMachine, Items du réseau (+2 more)

### Community 92 - "PlayerContext"
Cohesion: 0.12
Nodes (9): Pickuper, PlayerContext, Interractable, PlayerManager, PointedObject, PlayerInterractor, PlayerPointer, Source (+1 more)

### Community 94 - "Item"
Cohesion: 0.10
Nodes (15): EquipmentSlot, Back, Body, Feet, Hands, Head, OxygenTank, Item (+7 more)

### Community 95 - "00 - Index Game Design.md"
Cohesion: 0.08
Nodes (31): F47 - Relais radio, Colons et spécialités, Dans le jeu aujourd'hui, Dans le jeu aujourd'hui, Les scientifiques, Dans le jeu aujourd'hui, Production de nourriture, Boucle de jeu principale (+23 more)

### Community 96 - "packages-lock (3)"
Cohesion: 0.10
Nodes (21): dependencies, depth, source, url, version, depth, source, version (+13 more)

### Community 97 - "packages-lock (4)"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 98 - "packages-lock (5)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 99 - "UIDocument"
Cohesion: 0.12
Nodes (7): HandedCursorUI, HeldItemUI, HeldItem, PlayerToolBarUI, BuildModeUI, Instance, Clics de l'inventaire

### Community 100 - "ControlPanelAnimator"
Cohesion: 0.22
Nodes (5): ControlPanelAnimator, HologramScreen, IsBusy, IsPowered, Modèle

### Community 101 - "dp_hd.py"
Cohesion: 0.20
Nodes (11): make_material(), bake(), build_hd(), grid_mesh(), hp_fields(), hp_material(), new_img(), pixels() (+3 more)

### Community 102 - "BuildUtility"
Cohesion: 0.15
Nodes (6): BuildUtility, BlueprintMaterial, InteractionDistance, Structures et catalogue, L'objet, Règles communes

### Community 103 - "ItemStorageUI"
Cohesion: 0.15
Nodes (9): ItemStorageUI, IStorageMachine, CanSwitchMachine, Gauge, GaugeText, MachineName, MachineOn, MachineState (+1 more)

### Community 104 - "Historique - Refontes"
Cohesion: 0.09
Nodes (26): Pickupable, SaveKey, SaveState, EquipmentData, Slot, ItemGauge, EmptyText, Label (+18 more)

### Community 105 - "ConnectorPreview.Destroy"
Cohesion: 0.11
Nodes (6): DomeConnector, MaskMatrix, Owner, MeshCutter, Connecteurs de dôme, Dômes

### Community 107 - "TerrainCraters"
Cohesion: 0.23
Nodes (7): CraterScale, CellSize, Chance, CratersSettings, MaxRadius, Scales, TerrainCraters

### Community 109 - "PlayerInputActions (4)"
Cohesion: 0.26
Nodes (4): @Camera, CameraActions, enabled, @Rotation

### Community 111 - "EnergyStorage"
Cohesion: 0.15
Nodes (12): EnergyDeviceInfo, EnergyGenerator, Generation, Output, Production, EnergyValue, Value, Panneau solaire (+4 more)

### Community 112 - "dp_v3.py"
Cohesion: 0.18
Nodes (9): blur(), Noise, box_uv(), build_ore_geo(), chunk(), ore_textures(), rock_hp(), seam_fields() (+1 more)

### Community 113 - "com.unity.performance.profile-analyzer@1.3.3"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.performance.profile-analyzer@1.3.3, com.unity.performance.profile-analyzer

### Community 114 - "packages-lock (7)"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 115 - "DunesSettings"
Cohesion: 0.29
Nodes (6): DunesSettings, BasinDepth, BasinThreshold, Height, Wavelength, WindAngle

### Community 116 - "LandingCapsuleAnimator"
Cohesion: 0.27
Nodes (4): LandingCapsuleAnimator, IsBusy, IsOpen, Capsule de départ

### Community 117 - "SolarPanel"
Cohesion: 0.18
Nodes (3): SolarPanel, Generation, F49 - Génération d'énergie

### Community 118 - "TerrainMask"
Cohesion: 0.29
Nodes (5): TerrainMask, Matrix, Shape, Box, Cylinder

### Community 119 - "PlainsSettings"
Cohesion: 0.29
Nodes (7): PlainsSettings, BaseHeight, HillAreaSize, HillHeight, HillSize, Relief, ReliefSize

### Community 120 - "Technologie humaine"
Cohesion: 0.20
Nodes (10): Dômes de verre et tunnels, La capsule, Outils du joueur, Principes, Production, Rations, Robots et IA, Serres (+2 more)

### Community 121 - "PlaceableItemData"
Cohesion: 0.15
Nodes (14): PlacedObject, Data, IPlacementPreview, PreviewModel, PlaceableItemData, NotInCorridors, OutdoorOnly, PlacedPrefab (+6 more)

### Community 122 - "TMPro"
Cohesion: 0.18
Nodes (3): TMP_DigitValidator, TMP_PhoneNumberValidator, TMPro

### Community 123 - "ObjectSpin"
Cohesion: 0.25
Nodes (5): ObjectSpin, MotionType, Rotation, SearchLight, Translation

### Community 124 - "ground_build.py"
Cohesion: 0.19
Nodes (7): build(), cyc(), lerp(), save_png(), srgb(), sstep(), TileNoise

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
Cohesion: 0.08
Nodes (17): PlayerStats, StatName, Endurance, Health, Hunger, Oxygen, Thirst, StatSaveData (+9 more)

### Community 134 - "DeathScreenUI"
Cohesion: 0.11
Nodes (6): SceneLoadingManager, SceneLoader, DeathScreenUI, Instance, IsOpen, Écran de mort

### Community 135 - "CorridorPieces.Build"
Cohesion: 0.22
Nodes (3): CorridorPieces, Piece, OwnedMeshes

### Community 136 - "ItemStorage"
Cohesion: 0.09
Nodes (15): ChargingStation, Consumption, Storage, Equipment, DeathBag, IInterractable, Searchable, ItemSlotSaveData (+7 more)

### Community 137 - "dependencies"
Cohesion: 0.10
Nodes (20): dependencies, depth, hash, source, version, dependencies, depth, source (+12 more)

### Community 138 - "packages-lock (11)"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 139 - "Game design"
Cohesion: 0.25
Nodes (8): Colonie, Concept, Exploration et science, Game design, Légende, Monde, Survie, À décider

### Community 140 - "CameraController"
Cohesion: 0.22
Nodes (5): CameraController, CameraModes, Follow, Free, Isometric

### Community 141 - "EnergyStorage"
Cohesion: 0.15
Nodes (9): EnergyStorage, Capacity, Charge, Discharge, InputRate, OutputRate, SaveKey, State (+1 more)

### Community 142 - "Déplacement du joueur.md"
Cohesion: 0.22
Nodes (4): B03 - Décollage en haut des pentes, F03 - Accroupissement, F68 - Bras et corps du joueur, R07 - CharacterController

### Community 143 - "geodesic.py"
Cohesion: 0.39
Nodes (5): geodesic_sphere(), hemisphere(), icosahedron(), orient_matrix(), stats()

### Community 144 - "DryRiversSettings"
Cohesion: 0.29
Nodes (6): DryRiversSettings, AreaSize, Depth, Size, Width, TerrainDryRivers

### Community 145 - "PauseMenuUI"
Cohesion: 0.21
Nodes (5): Blocked, PauseMenuUI, Instance, IsOpen, Menu pause

### Community 146 - "À faire"
Cohesion: 0.25
Nodes (8): Bugs, Features, Historique, Identifiants, Optimisations, Prochains numéros libres, Refontes, À faire

### Community 147 - "StatBarUI"
Cohesion: 0.26
Nodes (5): PlayerStatsUI, StatBarUI, StatUIData, R05 - Prefab asset modifié au runtime, Stats du joueur

### Community 149 - "Ressources vitales"
Cohesion: 0.40
Nodes (5): Eau, Nourriture, Oxygène, Ressources vitales, Électricité

### Community 151 - "À éviter et check-list"
Cohesion: 0.50
Nodes (3): Check-list de validation pour chaque asset, À éviter, À éviter et check-list

### Community 152 - "TerrainDryLakes"
Cohesion: 0.33
Nodes (5): DryLakesSettings, Depth, Size, Threshold, TerrainDryLakes

### Community 153 - "DistributionPanel"
Cohesion: 0.25
Nodes (8): PanelState, Fused, Loop, NoInput, Off, On, Shed, Starting

### Community 154 - "com.unity.settings-manager"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.settings-manager, com.unity.settings-manager

### Community 155 - "make_cracks"
Cohesion: 0.47
Nodes (4): make_cracks(), extend(), lip_cracks(), polyline()

### Community 157 - "PlayerInventory"
Cohesion: 0.10
Nodes (8): PlayerInventory, HandedIndex, HandedSlot, HasPlayer, IsOpen, ToolBar, Historique - Bugs, Équipement et jetpack

### Community 158 - "Sommaire"
Cohesion: 0.50
Nodes (4): Construction des modèles, Méthode technique, Pipeline 3D (Blender → Unity), Sommaire

### Community 159 - "com.unity.modules.ai"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.ai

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

### Community 196 - "Fiche du jeu"
Cohesion: 0.40
Nodes (5): En bref, Fiche du jeu, Pitch, Production, Ton

### Community 199 - "Progression de la partie"
Cohesion: 0.40
Nodes (5): Au départ, Développement, Fin de partie, Progression de la partie, Ressenti

### Community 212 - "Appareils électriques.md"
Cohesion: 0.25
Nodes (3): R12 - Intégration des constructions au terrain, Base de dômes, Dans le jeu aujourd'hui

### Community 214 - "al_anim.py"
Cohesion: 0.62
Nodes (5): build(), doors(), fans(), key(), state()

### Community 218 - "Couleur et lumière"
Cohesion: 0.50
Nodes (4): Couleur et lumière, Extérieur, par zone, Intérieur des dômes, Le cycle jour / nuit est un outil émotionnel

### Community 219 - "Prompts IA"
Cohesion: 0.50
Nodes (3): Conseils, Prompt de base (image), Prompts IA

### Community 220 - "TerrainShape.TerrainShape"
Cohesion: 0.16
Nodes (13): TerrainDunes, TerrainPlains, RegionsSettings, Size, WarpSize, WarpStrength, TerrainRegions, ITerrainFeature (+5 more)

### Community 223 - "ItemGaugeUnit"
Cohesion: 0.50
Nodes (4): ItemGaugeUnit, Energy, Oxygen, Wear

### Community 224 - "ToolData.cs"
Cohesion: 0.50
Nodes (3): ToolConsumptionMode, Continuous, PerUse

## Knowledge Gaps
- **492 isolated node(s):** `Radius`, `Instance`, `IsOpen`, `SnapDistance`, `ExtensionLength` (+487 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1134 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **55 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Airlock` connect `Corridor` to `StructureData`, `IInterractable.GetInfo`, `TMP_Text`, `Builder Placement`, `GameObject`, `BuildUtility`, `Airlock Animator`, `ConnectorPreview.Destroy`, `CorridorPieces.Build`, `Historique - Refontes`, `al_build.py`, `system`, `Vector3`, `BuiltStructure`, `Drill`, `Map Utility & Minimap`, `Scripts (`Assets/Scripts/`)`?**
  _High betweenness centrality (0.163) - this node is a cross-community bridge._
- **Are the 10 inferred relationships involving `Builder` (e.g. with `Historique - Bugs` and `Historique - Optimisations`) actually correct?**
  _`Builder` has 10 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Radius`, `Instance`, `IsOpen` to the rest of the system?**
  _492 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `00 - Index À faire.md` be split into smaller, more focused modules?**
  _Cohesion score 0.061343204653622425 - nodes in this community are weakly interconnected._
- **Why does `Modélisation Blender` connect `al_build.py` to `oct_cyl`, `Corridor`, `add_revolve`, `pill`, `SolarPanel`, `00 - Index Pipeline 3D.md`, `Tunnel Blender Build`?**
  _High betweenness centrality (0.143) - this node is a cross-community bridge._
- **Should `StructureData` be split into smaller, more focused modules?**
  _Cohesion score 0.07661290322580645 - nodes in this community are weakly interconnected._
- **Why does `add_revolve()` connect `add_revolve` to `oct_cyl`, `al_build.py`, `Scripts de référence`, `pill`, `Landing Capsule Blender Build`, `wt_build.py`, `dr_build`, `st_build (2)`?**
  _High betweenness centrality (0.063) - this node is a cross-community bridge._