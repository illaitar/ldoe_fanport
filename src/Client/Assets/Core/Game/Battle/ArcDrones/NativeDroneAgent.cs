using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.State;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;
using UnityEngine.Rendering;
using LdoeCharCtrl = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.ArcDrones
{
    public enum NativeDroneArchetype
    {
        FlyingScout = 0,
        ProceduralCrab = 1
    }

    public enum NativeDroneAiState
    {
        Patrol = 0,
        Investigate = 1,
        Combat = 2,
        AimTelegraph = 3,
        Dead = 4
    }

    /// <summary>
    /// Runs native ARC drone internal AI + stripped procedural-only flight jitter / IK rig
    /// directly on a real LDOE enemy CharacterModel &amp; CharacterController.
    /// Zero neon VFX, zero scanner cones, zero custom HUD — 100% native LDOE targeting, HP, damage, stealth &amp; loot.
    /// </summary>
    public sealed class NativeDroneAgent : MonoBehaviour
    {
        public NativeDroneArchetype Archetype { get; private set; }
        public NativeDroneAiState AiState { get; private set; } = NativeDroneAiState.Patrol;
        public CharacterModel Model { get; private set; }
        public LdoeCharCtrl LdoeController { get; private set; }
        public NativeDroneFlightAnim FlightAnim { get; private set; }
        public NativeCrabProceduralRig CrabRig { get; private set; }

        public int AttacksDelivered { get; private set; }
        public int TurretShotsFired { get; private set; }
        public int WallBlockedShots { get; private set; }
        public int NoFlyViolations { get; private set; }
        public bool TurretAudioLoaded => _turretFire != null && _turretFire.HasTurretAudio;
        public int HitsReceived { get; private set; }
        public bool UsingAi3dModel { get; private set; }
        public int SpawnedDebrisCount => _debrisScatter != null ? _debrisScatter.PieceCount : 0;
        public float DebrisSpreadMeters => _debrisScatter != null ? _debrisScatter.ComputeSpreadMeters() : 0f;
        public Vector3 DebrisCentroid => _debrisScatter != null ? _debrisScatter.ComputeCentroid() : VisualWorldPosition;
        public bool DebrisSettled => (_debrisScatter == null || _debrisScatter.AllSettled) && (_wreckCarcass == null || _wreckCarcass.Settled);
        public float DebrisMaxY => _debrisScatter != null ? _debrisScatter.ComputeMaxY() : VisualWorldPosition.y;
        public float DebrisMinY => _debrisScatter != null ? _debrisScatter.ComputeMinY() : VisualWorldPosition.y;
        public Vector3 WreckCarcassPosition => _wreckCarcass != null ? _wreckCarcass.transform.position : VisualWorldPosition;
        public bool IsCarcassBurning => _wreckCarcass != null && _wreckCarcass.IsBurning;
        public bool IsLootableCorpse =>
            Model != null && Model.IsDead &&
            Model.Inventories != null && !Model.Inventories.IsEmpty() &&
            LdoeController != null && LdoeController.CharacterContainer != null &&
            LdoeController.CharacterContainer.UseMarckController != null &&
            LdoeController.CharacterContainer.UseMarckController.CheckUse();
        public int LootItemCount
        {
            get
            {
                if (Model == null || Model.Inventories == null) return 0;
                int n = 0;
                foreach (IInventoryStack s in Model.Inventories.Stacks)
                    if (s != null) n++;
                return n;
            }
        }
        public float WreckDistanceToLootSpot
        {
            get
            {
                Vector3 lootPos = GetLootAnchorWorldPos();
                Vector3 wPos = WreckCarcassPosition;
                return FlatDist(lootPos, wPos);
            }
        }
        public Vector3 VisualWorldPosition =>
            _rigRoot != null ? _rigRoot.transform.position :
            (LdoeController != null && LdoeController.CharacterContainer != null && LdoeController.CharacterContainer.Transfrom != null
                ? LdoeController.CharacterContainer.Transfrom.position
                : (Model != null ? Model.Position : transform.position));

        private BattleController _battle;
        private GameObject _rigRoot;
        private GameObject _debrisRoot;
        private NativeDroneDebrisScatter _debrisScatter;
        private GameObject _wreckRoot;
        private NativeDroneWreckCarcass _wreckCarcass;
        private NativeDroneTurretFireController _turretFire;
        private int _obstacleLayerMask;
        private Vector3 _lastHitDir = Vector3.forward;
        private readonly List<Renderer> _hiddenZombieRenderers = new List<Renderer>(16);
        private static readonly HashSet<CharacterModel> _lootSeededModels = new HashSet<CharacterModel>();

        private Vector3 _homePos;
        private Vector3[] _patrolWaypoints;
        private int _patrolIdx;
        private Vector3 _investigateTarget;
        private float _investigateTimer;
        private float _strafeSign = 1f;
        private float _strafeFlipTimer = 2.4f;
        private float _attackCooldown = 1.2f;
        private float _telegraphTimer;
        private int _burstShotsLeft;
        private float _burstGapTimer;
        private float _stuckTimer;
        private Vector3 _lastProgressPos;
        private bool _initialized;

        private static Material _matteHullMat;
        private static Material _matteDarkMat;

        public void Initialize(BattleController battle, LdoeCharCtrl ctrl, NativeDroneArchetype archetype, Vector3 homePos)
        {
            if (_initialized) return;
            _initialized = true;
            _battle = battle;
            LdoeController = ctrl;
            Model = ctrl.Model;
            Archetype = archetype;
            _homePos = homePos;
            _lastProgressPos = homePos;
            _strafeSign = UnityEngine.Random.value > 0.5f ? 1f : -1f;
            int obsLayer = LayerMask.NameToLayer("Obstacle");
            _obstacleLayerMask = obsLayer >= 0 ? (1 << obsLayer) : (1 << 9);

            BuildPatrolLoop(homePos);
            if (!ctrl.StartPositionIsSet)
                ctrl.SetStartPosition(true);
            HideNativeZombieVisuals();
            BuildMinimalProceduralRig();
            SeedRoboticLoot();

            Model.OnHit += HandleNativeHit;
            Model.Died += HandleNativeDied;

            if (Model.IsDead || LdoeController.IsDead)
            {
                AiState = NativeDroneAiState.Dead;
                SpawnGuttedBurningWreck(instantSettled: true);
            }
        }

        private void OnDestroy()
        {
            if (Model != null)
            {
                Model.OnHit -= HandleNativeHit;
                Model.Died -= HandleNativeDied;
            }
            if (_rigRoot != null)
                Destroy(_rigRoot);
            if (_debrisRoot != null)
                Destroy(_debrisRoot);
            if (_wreckRoot != null)
                Destroy(_wreckRoot);
        }

        private void SeedRoboticLoot()
        {
            if (Model == null || Model.IsDead || Model.Inventories == null || Model.Context == null || Model.Context.References == null)
                return;
            if (!_lootSeededModels.Add(Model))
                return;

            try
            {
                foreach (IInventoryCell cell in Model.Inventories.Cells)
                {
                    if (cell != null && !cell.IsEmpty())
                        cell.Clear();
                }

                string[] lootIds = Archetype == NativeDroneArchetype.FlyingScout
                    ? new[] { "resource_metalscraps", "wire", "transistor", "rubber_parts" }
                    : new[] { "resource_metalscraps", "rubber_parts", "wire", "transistor" };
                int[] counts = Archetype == NativeDroneArchetype.FlyingScout
                    ? new[] { UnityEngine.Random.Range(2, 5), UnityEngine.Random.Range(1, 3), 1, 1 }
                    : new[] { UnityEngine.Random.Range(3, 6), UnityEngine.Random.Range(1, 3), UnityEngine.Random.Range(1, 3), 1 };

                var stacksRef = Model.Context.References.InventoryStacks;
                for (int i = 0; i < lootIds.Length; i++)
                {
                    if (!stacksRef.TryGetValue(lootIds[i], out InventoryStackDescription desc) || desc == null)
                        continue;
                    IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(desc.Type, desc.Id, desc, EmptyRaw.Default);
                    if (stack != null)
                    {
                        stack.SetAmount(counts[i]);
                        Model.Inventories.Add(stack);
                    }
                }
            }
            catch (Exception)
            {
                // Preserve native zombie drop if references lack custom stack IDs
            }
        }

        private Vector3 GetLootAnchorWorldPos()
        {
            if (LdoeController != null && LdoeController.CharacterContainer != null)
            {
                if (LdoeController.CharacterContainer.UseMarckController != null)
                    return LdoeController.CharacterContainer.UseMarckController.transform.position;
                Transform useT = LdoeController.GetUseTransform();
                if (useT != null) return useT.position;
            }
            return Model != null ? Model.Position : VisualWorldPosition;
        }

        private void BuildPatrolLoop(Vector3 origin)
        {
            float r = Archetype == NativeDroneArchetype.FlyingScout ? 4.2f : 3.4f;
            float baseAng = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            _patrolWaypoints = new Vector3[4];
            for (int i = 0; i < 4; i++)
            {
                float a = baseAng + i * (Mathf.PI * 0.5f);
                _patrolWaypoints[i] = origin + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            }
        }

        private void HideNativeZombieVisuals()
        {
            _hiddenZombieRenderers.Clear();
            CharacterContainer container = LdoeController.CharacterContainer;
            if (container == null) return;

            if (container.Animator != null)
                container.Animator.enabled = false;

            Transform root = container.Transfrom != null ? container.Transfrom : transform;
            Renderer[] allRenderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < allRenderers.Length; i++)
            {
                Renderer r = allRenderers[i];
                if (r == null) continue;
                // Preserve native LDOE enemy target ring, minimap icon, and name text
                if (IsNativeUiOrMarkerRenderer(container, r)) continue;
                r.enabled = false;
                _hiddenZombieRenderers.Add(r);
            }
        }

        private static bool IsNativeUiOrMarkerRenderer(CharacterContainer c, Renderer r)
        {
            Transform t = r.transform;
            if (c.EnemyMarckController != null && t.IsChildOf(c.EnemyMarckController.transform)) return true;
            if (c.UseMarckController != null && t.IsChildOf(c.UseMarckController.transform)) return true;
            if (c.MiniMapIconLive != null && t.IsChildOf(c.MiniMapIconLive.transform)) return true;
            if (c.MiniMapIconLoot != null && t.IsChildOf(c.MiniMapIconLoot.transform)) return true;
            if (c.MiniMapIconTombstone != null && t.IsChildOf(c.MiniMapIconTombstone.transform)) return true;
            if (c.MiniMapIconCustom != null && t.IsChildOf(c.MiniMapIconCustom.transform)) return true;
            if (c.TextNameGameObject != null && t.IsChildOf(c.TextNameGameObject.transform)) return true;
            if (c.NameTransform != null && t.IsChildOf(c.NameTransform)) return true;
            return false;
        }

        private static void EnsureMaterials()
        {
            if (_matteHullMat != null && _matteDarkMat != null) return;
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            _matteHullMat = new Material(sh);
            _matteHullMat.name = "NativeDrone_MatteGrey";
            if (_matteHullMat.HasProperty("_BaseColor")) _matteHullMat.SetColor("_BaseColor", new Color(0.56f, 0.58f, 0.55f, 1f));
            if (_matteHullMat.HasProperty("_Color")) _matteHullMat.SetColor("_Color", new Color(0.56f, 0.58f, 0.55f, 1f));
            if (_matteHullMat.HasProperty("_Smoothness")) _matteHullMat.SetFloat("_Smoothness", 0.22f);

            _matteDarkMat = new Material(sh);
            _matteDarkMat.name = "NativeDrone_MatteDark";
            if (_matteDarkMat.HasProperty("_BaseColor")) _matteDarkMat.SetColor("_BaseColor", new Color(0.24f, 0.26f, 0.25f, 1f));
            if (_matteDarkMat.HasProperty("_Color")) _matteDarkMat.SetColor("_Color", new Color(0.24f, 0.26f, 0.25f, 1f));
            if (_matteDarkMat.HasProperty("_Smoothness")) _matteDarkMat.SetFloat("_Smoothness", 0.28f);
        }

        private void BuildMinimalProceduralRig()
        {
            Transform parent = LdoeController.CharacterContainer != null && LdoeController.CharacterContainer.Transfrom != null
                ? LdoeController.CharacterContainer.Transfrom
                : transform;

            string resPath = Archetype == NativeDroneArchetype.FlyingScout
                ? "ArcDrones/ArcDrone1_Visual"
                : "ArcDrones/ArcCrab1_Visual";

            GameObject prefab = Resources.Load<GameObject>(resPath);
            if (prefab != null)
            {
                _rigRoot = UnityEngine.Object.Instantiate(prefab, parent, false);
                _rigRoot.name = Archetype == NativeDroneArchetype.FlyingScout ? "NativeArcDrone_ScoutRig" : "NativeArcDrone_CrabRig";
                _rigRoot.transform.localPosition = Vector3.zero;
                _rigRoot.transform.localRotation = Quaternion.identity;
                SetLayerRecursive(_rigRoot, 0);
                UsingAi3dModel = true;

                if (Archetype == NativeDroneArchetype.FlyingScout)
                    BindAi3dFlyingRig(_rigRoot);
                else
                    BindAi3dCrabRig(_rigRoot);
                return;
            }

            // Fallback only if Resources prefab is missing
            EnsureMaterials();
            _rigRoot = new GameObject(Archetype == NativeDroneArchetype.FlyingScout ? "NativeArcDrone_ScoutRig" : "NativeArcDrone_CrabRig");
            _rigRoot.transform.SetParent(parent, false);
            _rigRoot.transform.localPosition = Vector3.zero;
            _rigRoot.transform.localRotation = Quaternion.identity;

            if (Archetype == NativeDroneArchetype.FlyingScout)
                BuildMinimalFlyingRig(_rigRoot);
            else
                BuildMinimalCrabRig(_rigRoot);
        }

        private void BindAi3dFlyingRig(GameObject root)
        {
            Transform hullPivot = root.transform.Find("HullPivot");
            if (hullPivot == null) hullPivot = root.transform;

            List<Transform> rotors = new List<Transform>(4);
            for (int i = 0; i < 4; i++)
            {
                Transform r = hullPivot.Find("RotorDisc_" + i);
                if (r != null) rotors.Add(r);
            }
            Transform eye = hullPivot.Find("EyeGimbal");

            FlightAnim = root.AddComponent<NativeDroneFlightAnim>();
            FlightAnim.HullPivot = hullPivot;
            FlightAnim.RotorDiscs = rotors.ToArray();
            FlightAnim.SensorGimbal = eye;
            FlightAnim.HoverAltitude = 1.75f;

            Transform muzzleParent = eye != null ? eye : hullPivot;
            _turretFire = root.AddComponent<NativeDroneTurretFireController>();
            _turretFire.Init(muzzleParent);
        }

        private void BindAi3dCrabRig(GameObject root)
        {
            Transform chassisPivot = root.transform.Find("ChassisPivot");
            if (chassisPivot == null) chassisPivot = root.transform;

            string[] legNames = { "Leg_FL", "Leg_FR", "Leg_RL", "Leg_RR" };
            int[] groups = { 0, 1, 1, 0 };
            Vector3[] restFeet =
            {
                new Vector3(-0.98f, 0f,  0.76f),
                new Vector3( 0.98f, 0f,  0.76f),
                new Vector3(-0.98f, 0f, -0.76f),
                new Vector3( 0.98f, 0f, -0.76f),
            };

            NativeCrabProceduralRig.LegSlot[] slots = new NativeCrabProceduralRig.LegSlot[4];
            for (int i = 0; i < 4; i++)
            {
                string ln = legNames[i];
                Transform hip = chassisPivot.Find(ln + "_Hip");
                Transform coxa = hip != null ? hip.Find(ln + "_CoxaPivot") : null;
                Transform femur = coxa != null ? coxa.Find(ln + "_FemurPivot") : null;
                Transform tibia = femur != null ? femur.Find(ln + "_TibiaPivot") : null;

                slots[i] = new NativeCrabProceduralRig.LegSlot
                {
                    HipSocket = hip,
                    Coxa = coxa,
                    Femur = femur,
                    Tibia = tibia,
                    RestOffsetLocal = restFeet[i],
                    GaitGroup = groups[i]
                };
            }

            CrabRig = root.AddComponent<NativeCrabProceduralRig>();
            CrabRig.ChassisPivot = chassisPivot;
            CrabRig.Legs = slots;
            CrabRig.FemurLength = 0.55f;
            CrabRig.TibiaLength = 0.72f;
            CrabRig.NominalRideHeight = 0.56f;
            CrabRig.InitializeFeet();
        }

        private void BuildMinimalFlyingRig(GameObject root)
        {
            var hullPivot = new GameObject("HullPivot").transform;
            hullPivot.SetParent(root.transform, false);
            hullPivot.localPosition = new Vector3(0f, 1.75f, 0f);

            // Clean neutral greybox silhouette — zero VFX, zero neon, purely to read flight jitter & banking!
            CreateBlock(hullPivot, "CoreBody", Vector3.zero, new Vector3(0.56f, 0.22f, 0.72f), Vector3.zero, _matteHullMat);
            CreateBlock(hullPivot, "UpperPod", new Vector3(0f, 0.14f, -0.05f), new Vector3(0.36f, 0.10f, 0.44f), Vector3.zero, _matteDarkMat);

            var gimbal = new GameObject("SensorGimbal").transform;
            gimbal.SetParent(hullPivot, false);
            gimbal.localPosition = new Vector3(0f, -0.04f, 0.36f);
            CreateBlock(gimbal, "SensorHousing", new Vector3(0f, 0f, 0.06f), new Vector3(0.16f, 0.12f, 0.16f), Vector3.zero, _matteDarkMat);

            Transform[] rotors = new Transform[4];
            Vector3[] armDirs =
            {
                new Vector3( 0.56f, 0.04f,  0.52f),
                new Vector3(-0.56f, 0.04f,  0.52f),
                new Vector3( 0.56f, 0.04f, -0.52f),
                new Vector3(-0.56f, 0.04f, -0.52f)
            };

            for (int i = 0; i < 4; i++)
            {
                Vector3 tip = armDirs[i];
                Vector3 mid = tip * 0.55f;
                float yaw = Mathf.Atan2(tip.x, tip.z) * Mathf.Rad2Deg;
                CreateBlock(hullPivot, "Arm_" + i, mid, new Vector3(0.065f, 0.055f, tip.magnitude * 0.92f), new Vector3(0f, yaw, 0f), _matteDarkMat);

                var hub = new GameObject("Rotor_" + i).transform;
                hub.SetParent(hullPivot, false);
                hub.localPosition = tip + new Vector3(0f, 0.05f, 0f);
                CreateBlock(hub, "BladeA", Vector3.zero, new Vector3(0.46f, 0.015f, 0.055f), Vector3.zero, _matteDarkMat);
                CreateBlock(hub, "BladeB", Vector3.zero, new Vector3(0.055f, 0.015f, 0.46f), Vector3.zero, _matteDarkMat);
                rotors[i] = hub;
            }

            FlightAnim = root.AddComponent<NativeDroneFlightAnim>();
            FlightAnim.HullPivot = hullPivot;
            FlightAnim.RotorDiscs = rotors;
            FlightAnim.SensorGimbal = gimbal;
            FlightAnim.HoverAltitude = 1.75f;
        }

        private void BuildMinimalCrabRig(GameObject root)
        {
            var chassisPivot = new GameObject("ChassisPivot").transform;
            chassisPivot.SetParent(root.transform, false);
            chassisPivot.localPosition = new Vector3(0f, 0.66f, 0f);

            // Clean neutral matte-grey crab chassis + 4 articulated 3-DOF procedural IK legs
            CreateBlock(chassisPivot, "ChassisBody", Vector3.zero, new Vector3(0.68f, 0.28f, 0.78f), Vector3.zero, _matteHullMat);
            CreateBlock(chassisPivot, "HeadSensor", new Vector3(0f, 0.06f, 0.40f), new Vector3(0.32f, 0.16f, 0.16f), Vector3.zero, _matteDarkMat);

            float femurLen = 0.62f;
            float tibiaLen = 0.78f;

            Vector3[] hips =
            {
                new Vector3(-0.34f, -0.02f,  0.30f), // FL (group 0)
                new Vector3( 0.34f, -0.02f,  0.30f), // FR (group 1)
                new Vector3(-0.34f, -0.02f, -0.30f), // BL (group 1)
                new Vector3( 0.34f, -0.02f, -0.30f), // BR (group 0)
            };
            Vector3[] restFeet =
            {
                new Vector3(-0.92f, 0f,  0.76f),
                new Vector3( 0.92f, 0f,  0.76f),
                new Vector3(-0.92f, 0f, -0.76f),
                new Vector3( 0.92f, 0f, -0.76f),
            };
            int[] groups = { 0, 1, 1, 0 };

            NativeCrabProceduralRig.LegSlot[] slots = new NativeCrabProceduralRig.LegSlot[4];
            for (int i = 0; i < 4; i++)
            {
                var hipSocket = new GameObject("HipSocket_" + i).transform;
                hipSocket.SetParent(chassisPivot, false);
                hipSocket.localPosition = hips[i];

                var coxa = new GameObject("Coxa_" + i).transform;
                coxa.SetParent(hipSocket, false);
                coxa.localPosition = Vector3.zero;

                var femur = new GameObject("Femur_" + i).transform;
                femur.SetParent(coxa, false);
                femur.localPosition = Vector3.zero;
                CreateBlock(femur, "HipJoint", Vector3.zero, new Vector3(0.11f, 0.11f, 0.11f), Vector3.zero, _matteHullMat);
                CreateBlock(femur, "FemurMesh", new Vector3(0f, 0f, femurLen * 0.5f), new Vector3(0.085f, 0.085f, femurLen), Vector3.zero, _matteDarkMat);

                var tibia = new GameObject("Tibia_" + i).transform;
                tibia.SetParent(femur, false);
                tibia.localPosition = new Vector3(0f, 0f, femurLen);
                CreateBlock(tibia, "KneeJoint", Vector3.zero, new Vector3(0.10f, 0.10f, 0.10f), Vector3.zero, _matteDarkMat);
                CreateBlock(tibia, "TibiaMesh", new Vector3(0f, 0f, tibiaLen * 0.5f), new Vector3(0.065f, 0.065f, tibiaLen), Vector3.zero, _matteHullMat);

                slots[i] = new NativeCrabProceduralRig.LegSlot
                {
                    HipSocket = hipSocket,
                    Coxa = coxa,
                    Femur = femur,
                    Tibia = tibia,
                    RestOffsetLocal = restFeet[i],
                    GaitGroup = groups[i]
                };
            }

            CrabRig = root.AddComponent<NativeCrabProceduralRig>();
            CrabRig.ChassisPivot = chassisPivot;
            CrabRig.Legs = slots;
            CrabRig.FemurLength = femurLen;
            CrabRig.TibiaLength = tibiaLen;
            CrabRig.NominalRideHeight = 0.66f;
            CrabRig.InitializeFeet();
        }

        private static GameObject CreateBlock(Transform parent, string name, Vector3 localPos, Vector3 localScale, Vector3 localEuler, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.On;
                mr.receiveShadows = true;
            }
            return go;
        }

        private void HandleNativeHit(CharacterModel target, int damage, Vector3 sourcePosition, WeaponDescription weapon, int hitState, string avatarId)
        {
            HitsReceived++;
            Vector3 hitDir = (Model.Position - sourcePosition);
            hitDir.y = 0f;
            if (hitDir.sqrMagnitude < 1e-4f)
                hitDir = _rigRoot != null ? -_rigRoot.transform.forward : -transform.forward;
            _lastHitDir = hitDir.normalized;

            if (FlightAnim != null)
                FlightAnim.ApplyHitKick(_lastHitDir, 1.15f);
            if (CrabRig != null)
                CrabRig.ApplyRecoil(_lastHitDir * 2.2f);
            if (_turretFire != null)
                _turretFire.PlayDamageSound();

            if (AiState != NativeDroneAiState.Dead)
            {
                AiState = NativeDroneAiState.Combat;
                _investigateTarget = sourcePosition;
                NativeDroneCoordinator.BroadcastAlert(sourcePosition, this);
            }
        }

        private void HandleNativeDied(CharacterModel character)
        {
            if (AiState == NativeDroneAiState.Dead) return;
            AiState = NativeDroneAiState.Dead;
            if (FlightAnim != null)
                FlightAnim.SetState(NativeFlightState.DeadCrash, Vector3.zero, false);
            if (CrabRig != null)
                CrabRig.SetState(NativeCrabAnimState.Dead);
            if (_turretFire != null)
                _turretFire.PlayDeathSoundAt(VisualWorldPosition);

            EnsureDeadLootNotEmpty();
            SpawnGuttedBurningWreck(instantSettled: false);
        }

        private void EnsureDeadLootNotEmpty()
        {
            if (Model == null || Model.Inventories == null || !Model.Inventories.IsEmpty()) return;
            try
            {
                var refs = Model.Context?.References;
                if (refs == null) return;
                if (refs.InventoryStacks.TryGetValue("resource_metalscraps", out InventoryStackDescription desc) && desc != null)
                {
                    IInventoryStack s = FactoryManager.Factory.Build<IInventoryStack>(desc.Type, desc.Id, desc, EmptyRaw.Default);
                    s?.SetAmount(3);
                    if (s != null) Model.Inventories.Add(s);
                }
            }
            catch (Exception) { }
        }

        private bool IsCarcassPartName(string partName)
        {
            if (Archetype == NativeDroneArchetype.FlyingScout)
            {
                // Cut off TopCeramicShell, NoseSensor, RotorLeft, RotorRight -> keep gutted CoreChassis + 1 bent RotorTail!
                return string.Equals(partName, "Part_CoreChassis", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(partName, "Part_RotorTail", StringComparison.OrdinalIgnoreCase);
            }
            // Cut off TopArmor + CyanCore -> keep gutted charred CoreFrame + NoseVisor!
            return string.Equals(partName, "CrabPart_CoreFrame", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(partName, "CrabPart_NoseVisor", StringComparison.OrdinalIgnoreCase);
        }

        private void SpawnGuttedBurningWreck(bool instantSettled)
        {
            if (_wreckRoot != null) return;

            Transform origin = Archetype == NativeDroneArchetype.FlyingScout
                ? (FlightAnim != null && FlightAnim.HullPivot != null ? FlightAnim.HullPivot : (_rigRoot != null ? _rigRoot.transform : transform))
                : (CrabRig != null && CrabRig.ChassisPivot != null ? CrabRig.ChassisPivot : (_rigRoot != null ? _rigRoot.transform : transform));

            Vector3 blastCenter = origin.position;
            Quaternion blastRot = origin.rotation;
            float baseGroundY = VisualWorldPosition.y;
            const int renderLayer = 0; // LDOE LocationCamera renders Default layer (0)

            // 1. Create the lootable gutted & burning carcass ("тушка") anchored onto LDOE's native loot spot!
            _wreckRoot = new GameObject(Archetype == NativeDroneArchetype.FlyingScout ? "ArcDrone_LootableWreck" : "ArcCrab_LootableWreck");
            _wreckRoot.layer = renderLayer;
            _wreckRoot.transform.position = blastCenter;
            _wreckRoot.transform.rotation = blastRot;

            if (!instantSettled)
            {
                _debrisRoot = new GameObject(Archetype == NativeDroneArchetype.FlyingScout ? "ArcDrone_CutDebris" : "ArcCrab_CutDebris");
                _debrisRoot.layer = renderLayer;
                _debrisScatter = _debrisRoot.AddComponent<NativeDroneDebrisScatter>();
                _debrisScatter.Init(baseGroundY, _battle != null ? _battle.LocationController : null);
            }

            // 2. For Crab: cut off 3 articulated IK legs + 2 snapped shins as flying debris; keep 1 charred crumpled leg on carcass!
            Material charredLegMat = Resources.Load<Material>("ArcDrones/ArcCrab1_LegCharred");
            if (CrabRig != null && CrabRig.Legs != null)
            {
                CrabRig.enabled = false;
                for (int i = 0; i < CrabRig.Legs.Length; i++)
                {
                    NativeCrabProceduralRig.LegSlot slot = CrabRig.Legs[i];
                    if (slot == null || slot.Coxa == null) continue;

                    if (i == 2) // Leg_RL stays attached to the gutted crab carcass as a charred dead crumpled leg
                    {
                        slot.Coxa.SetParent(_wreckRoot.transform, true);
                        SetLayerRecursive(slot.Coxa.gameObject, renderLayer);
                        if (charredLegMat != null)
                        {
                            foreach (MeshRenderer mr in slot.Coxa.GetComponentsInChildren<MeshRenderer>(true))
                                mr.sharedMaterial = charredLegMat;
                        }
                        continue;
                    }

                    if (instantSettled)
                    {
                        slot.Coxa.gameObject.SetActive(false);
                        continue;
                    }

                    if ((i == 0 || i == 3) && slot.Tibia != null)
                    {
                        slot.Tibia.SetParent(_debrisRoot.transform, true);
                        SetLayerRecursive(slot.Tibia.gameObject, renderLayer);
                        _debrisScatter.RegisterPiece(slot.Tibia, blastCenter, _lastHitDir, 2.05f, 2.25f, 0.055f, layFlatOnGround: true);
                    }
                    slot.Coxa.SetParent(_debrisRoot.transform, true);
                    SetLayerRecursive(slot.Coxa.gameObject, renderLayer);
                    if (i == 0 && charredLegMat != null)
                    {
                        foreach (MeshRenderer mr in slot.Coxa.GetComponentsInChildren<MeshRenderer>(true))
                            mr.sharedMaterial = charredLegMat;
                    }
                    _debrisScatter.RegisterPiece(slot.Coxa, blastCenter, _lastHitDir, 1.80f, 1.95f, 0.07f, layFlatOnGround: true);
                }
            }

            // 3. Split pre-sliced AI3D fractured prefab into (A) gutted charred carcass parts vs (B) cut-off flying debris!
            string fracPath = Archetype == NativeDroneArchetype.FlyingScout
                ? "ArcDrones/ArcDrone1_Fractured"
                : "ArcDrones/ArcCrab1_Fractured";
            GameObject fracPrefab = Resources.Load<GameObject>(fracPath);

            if (fracPrefab != null)
            {
                GameObject fracInst = UnityEngine.Object.Instantiate(fracPrefab, blastCenter, blastRot, _wreckRoot.transform);
                SetLayerRecursive(fracInst, renderLayer);

                List<Transform> allPieces = new List<Transform>();
                MeshRenderer[] mrs = fracInst.GetComponentsInChildren<MeshRenderer>(true);
                for (int i = 0; i < mrs.Length; i++)
                {
                    if (mrs[i] != null && !allPieces.Contains(mrs[i].transform))
                        allPieces.Add(mrs[i].transform);
                }

                float radialSpeed = Archetype == NativeDroneArchetype.FlyingScout ? 1.95f : 1.85f;
                float upPop = Archetype == NativeDroneArchetype.FlyingScout ? 1.95f : 2.35f;

                for (int i = 0; i < allPieces.Count; i++)
                {
                    Transform p = allPieces[i];
                    if (IsCarcassPartName(p.name))
                    {
                        // Keep attached to the lootable gutted carcass!
                        p.SetParent(_wreckRoot.transform, true);
                        SetLayerRecursive(p.gameObject, renderLayer);
                    }
                    else if (!instantSettled && _debrisScatter != null)
                    {
                        // Cut off and blast away!
                        p.SetParent(_debrisRoot.transform, true);
                        SetLayerRecursive(p.gameObject, renderLayer);
                        MeshRenderer mr = p.GetComponent<MeshRenderer>();
                        float halfH = mr != null ? Mathf.Clamp(mr.bounds.extents.y * 0.42f, 0.045f, 0.14f) : 0.07f;
                        _debrisScatter.RegisterPiece(p, blastCenter, _lastHitDir, radialSpeed, upPop, halfH, layFlatOnGround: false);
                    }
                }
                UnityEngine.Object.Destroy(fracInst);

                // Hide intact rig renderers cleanly now that the gutted carcass + blown-off parts replaced them!
                if (_rigRoot != null)
                {
                    foreach (Renderer r in _rigRoot.GetComponentsInChildren<Renderer>(true))
                        r.enabled = false;
                }
                if (FlightAnim != null) FlightAnim.enabled = false;
            }

            // 4. Attach LDOE-native burning fire + black smoke + ground scorch mark right inside the ripped-open carcass cavity!
            GameObject firePrefab = Resources.Load<GameObject>("ArcDrones/ArcWreck_FireVfx");
            GameObject fireInst = null;
            if (firePrefab != null)
            {
                fireInst = UnityEngine.Object.Instantiate(firePrefab, _wreckRoot.transform, false);
                fireInst.name = "WreckFireVfx";
                fireInst.transform.localPosition = Vector3.zero;
                fireInst.transform.localRotation = Quaternion.identity;
                SetLayerRecursive(fireInst, renderLayer);
            }

            _wreckCarcass = _wreckRoot.AddComponent<NativeDroneWreckCarcass>();
            _wreckCarcass.Init(
                this,
                baseGroundY,
                _battle != null ? _battle.LocationController : null,
                fireInst,
                Archetype == NativeDroneArchetype.FlyingScout,
                instantSettled);
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            if (go == null) return;
            go.layer = layer;
            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
                SetLayerRecursive(t.GetChild(i).gameObject, layer);
        }

        public void OnSquadAlert(Vector3 playerPos)
        {
            if (AiState == NativeDroneAiState.Dead || Model == null || Model.IsDead) return;
            _investigateTarget = playerPos;
            if (AiState == NativeDroneAiState.Patrol)
            {
                AiState = NativeDroneAiState.Investigate;
                _investigateTimer = 5.5f;
            }
        }

        private void Update()
        {
            if (!_initialized || Model == null || _battle == null || !_battle.IsSystemsWorking) return;

            if (Model.IsDead || LdoeController.IsDead)
            {
                if (AiState != NativeDroneAiState.Dead)
                    HandleNativeDied(Model);
                if (_wreckCarcass != null)
                    _wreckCarcass.SyncLootAnchor(GetLootAnchorWorldPos(), Model.Inventories != null && !Model.Inventories.IsEmpty());
                return;
            }

            float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
            if (_attackCooldown > 0f) _attackCooldown -= dt;

            CharacterModel player = _battle.Character;
            bool playerAlive = player != null && !player.IsDead;
            Vector3 playerPos = playerAlive ? player.Position : _homePos;
            Vector3 myPos = Model.Position;
            float distToPlayer = FlatDist(myPos, playerPos);

            bool playerSneaking = false;
            if (playerAlive && player.States != null)
            {
                IState stealth = player.States["player_stealth"];
                if (stealth != null && stealth.Activated) playerSneaking = true;
            }

            bool seesPlayer = playerAlive && CanDetectPlayer(myPos, playerPos, distToPlayer, playerSneaking);
            bool hearsPlayer = playerAlive && !playerSneaking && player.CurrentSpeed > 2.2f && distToPlayer <= 8.0f;

            if (seesPlayer)
            {
                if (AiState == NativeDroneAiState.Patrol || AiState == NativeDroneAiState.Investigate)
                {
                    AiState = NativeDroneAiState.Combat;
                    NativeDroneCoordinator.BroadcastAlert(playerPos, this);
                }
                _investigateTarget = playerPos;
            }
            else if (hearsPlayer && AiState == NativeDroneAiState.Patrol)
            {
                AiState = NativeDroneAiState.Investigate;
                _investigateTarget = playerPos;
                _investigateTimer = 4.2f;
            }

            if (AiState == NativeDroneAiState.Patrol)
            {
                TickPatrol(myPos, dt);
            }
            else if (AiState == NativeDroneAiState.Investigate)
            {
                TickInvestigate(myPos, dt);
            }
            else if (AiState == NativeDroneAiState.Combat || AiState == NativeDroneAiState.AimTelegraph)
            {
                if (!playerAlive || distToPlayer > 22f)
                {
                    AiState = NativeDroneAiState.Patrol;
                }
                else if (Archetype == NativeDroneArchetype.FlyingScout)
                {
                    TickFlyingScoutCombat(myPos, player, playerPos, distToPlayer, dt);
                }
                else
                {
                    TickCrabCombat(myPos, player, playerPos, distToPlayer, dt);
                }
            }

            // Update procedural anim state
            if (FlightAnim != null)
            {
                NativeFlightState fState = AiState == NativeDroneAiState.AimTelegraph
                    ? NativeFlightState.AimLock
                    : (AiState == NativeDroneAiState.Combat ? NativeFlightState.AlertOrbit : NativeFlightState.HoverPatrol);
                FlightAnim.SetState(fState, playerPos + Vector3.up * 1.1f, AiState == NativeDroneAiState.Combat || AiState == NativeDroneAiState.AimTelegraph);
            }
            if (CrabRig != null)
            {
                CrabRig.SetState(AiState == NativeDroneAiState.Combat ? NativeCrabAnimState.Combat : NativeCrabAnimState.Normal);
            }
        }

        private void LateUpdate()
        {
            // Guarantee original zombie renderers remain hidden even if LDOE dissolve/skin scripts touch them
            for (int i = 0; i < _hiddenZombieRenderers.Count; i++)
            {
                Renderer r = _hiddenZombieRenderers[i];
                if (r != null && r.enabled) r.enabled = false;
            }
        }

        private bool CanDetectPlayer(Vector3 myPos, Vector3 playerPos, float dist, bool sneaking)
        {
            float closeRadius = sneaking ? 2.4f : 4.6f;
            float coneRadius = sneaking ? 5.0f : (Archetype == NativeDroneArchetype.FlyingScout ? 12.2f : 9.6f);
            if (dist > coneRadius) return false;

            if (!HasLineOfSightTo(playerPos + Vector3.up * 1.15f, out _))
                return false;

            if (dist <= closeRadius) return true;

            Vector3 fwd = Quaternion.Euler(0f, Model.Rotation.y, 0f) * Vector3.forward;
            Vector3 toP = new Vector3(playerPos.x - myPos.x, 0f, playerPos.z - myPos.z).normalized;
            float dot = Vector3.Dot(fwd, toP);
            float minDot = sneaking ? 0.55f : 0.20f;
            return dot >= minDot;
        }

        private Vector3 GetMuzzleWorldPosition()
        {
            if (_turretFire != null && _turretFire.MuzzleTransform != null)
                return _turretFire.MuzzleTransform.position;
            if (FlightAnim != null && FlightAnim.SensorGimbal != null)
                return FlightAnim.SensorGimbal.position;
            Vector3 basePos = Model != null ? Model.Position : VisualWorldPosition;
            return basePos + Vector3.up * (Archetype == NativeDroneArchetype.FlyingScout ? 1.60f : 0.72f);
        }

        private bool HasLineOfSightTo(Vector3 targetWorldPoint, out RaycastHit obstacleHit)
        {
            Vector3 origin = GetMuzzleWorldPosition();
            if (Physics.Linecast(origin, targetWorldPoint, out obstacleHit, _obstacleLayerMask, QueryTriggerInteraction.Ignore))
                return false;
            return true;
        }

        private void TickPatrol(Vector3 myPos, float dt)
        {
            if (_patrolWaypoints == null || _patrolWaypoints.Length == 0) return;
            Vector3 wp = _patrolWaypoints[_patrolIdx % _patrolWaypoints.Length];
            float speed = Archetype == NativeDroneArchetype.FlyingScout ? 2.35f : 1.85f;
            if (MoveToward(myPos, wp, speed, 0.75f, dt))
                _patrolIdx = (_patrolIdx + 1) % _patrolWaypoints.Length;
        }

        private void TickInvestigate(Vector3 myPos, float dt)
        {
            _investigateTimer -= dt;
            float speed = Archetype == NativeDroneArchetype.FlyingScout ? 3.1f : 2.6f;
            bool arrived = MoveToward(myPos, _investigateTarget, speed, 1.4f, dt);
            if (arrived || _investigateTimer <= 0f)
                AiState = NativeDroneAiState.Patrol;
        }

        private void TickFlyingScoutCombat(Vector3 myPos, CharacterModel player, Vector3 playerPos, float dist, float dt)
        {
            FacePoint(myPos, playerPos);
            Vector3 playerChest = playerPos + Vector3.up * 1.15f;
            bool hasLos = HasLineOfSightTo(playerChest, out _);
            bool playerIndoors = NativeIndustrialTestArena.IsPointInNoFlyZone(playerPos, 0.0f);

            if (AiState == NativeDroneAiState.AimTelegraph)
            {
                _telegraphTimer -= dt;
                Vector3 toP = FlatDir(myPos, playerPos);
                Vector3 strafe = new Vector3(-toP.z, 0f, toP.x) * _strafeSign;
                MoveByDelta(myPos, strafe * (0.75f * dt));

                if (_telegraphTimer <= 0f)
                {
                    if (_burstShotsLeft > 0)
                    {
                        _burstGapTimer -= dt;
                        if (_burstGapTimer <= 0f)
                        {
                            FireTurretRoundAtPlayer(player, playerChest);
                            _burstShotsLeft--;
                            _burstGapTimer = 0.13f;
                        }
                    }
                    else
                    {
                        AiState = NativeDroneAiState.Combat;
                        _attackCooldown = 2.05f;
                    }
                }
                return;
            }

            _strafeFlipTimer -= dt;
            if (_strafeFlipTimer <= 0f)
            {
                _strafeSign = -_strafeSign;
                _strafeFlipTimer = UnityEngine.Random.Range(2.4f, 4.4f);
            }

            Vector3 prevPos = myPos;
            if (playerIndoors && NativeIndustrialTestArena.Active != null && !hasLos)
            {
                Vector3 southDoor = NativeIndustrialTestArena.Active.SouthDoorwayOutside;
                Vector3 eastDoor = NativeIndustrialTestArena.Active.EastDoorwayOutside;
                Vector3 vantage = FlatDist(myPos, southDoor) <= FlatDist(myPos, eastDoor) ? southDoor : eastDoor;
                Vector3 toVantage = FlatDir(myPos, vantage);
                Vector3 sway = new Vector3(-toVantage.z, 0f, toVantage.x) * (_strafeSign * 0.45f);
                MoveByDelta(myPos, (toVantage + sway).normalized * (3.45f * dt));
            }
            else
            {
                Vector3 dirToP = FlatDir(myPos, playerPos);
                Vector3 tangent = new Vector3(-dirToP.z, 0f, dirToP.x) * _strafeSign;
                float radialWeight = 0f;
                if (!hasLos) radialWeight = 0.20f;
                else if (dist > 7.2f) radialWeight = 0.85f;
                else if (dist < 4.8f) radialWeight = -0.85f;

                Vector3 moveDir = (tangent * 0.94f + dirToP * radialWeight).normalized;
                MoveByDelta(myPos, moveDir * (3.65f * dt));
            }

            if (FlatDist(prevPos, Model.Position) < 0.015f)
            {
                _stuckTimer += dt;
                if (_stuckTimer > 0.35f)
                {
                    _strafeSign = -_strafeSign;
                    _stuckTimer = 0f;
                }
            }
            else
            {
                _stuckTimer = 0f;
            }

            if (_attackCooldown <= 0f && dist <= 11.0f && hasLos)
            {
                AiState = NativeDroneAiState.AimTelegraph;
                _telegraphTimer = 0.36f;
                _burstShotsLeft = 4;
                _burstGapTimer = 0f;
            }
        }

        private void FireTurretRoundAtPlayer(CharacterModel player, Vector3 playerChest)
        {
            Vector3 muzzle = GetMuzzleWorldPosition();
            Vector3 aimPoint = playerChest + new Vector3(
                UnityEngine.Random.Range(-0.18f, 0.18f),
                UnityEngine.Random.Range(-0.12f, 0.12f),
                UnityEngine.Random.Range(-0.18f, 0.18f));

            bool hitWall = Physics.Linecast(muzzle, aimPoint, out RaycastHit wallHit, _obstacleLayerMask, QueryTriggerInteraction.Ignore);
            Vector3 impactPoint = hitWall ? wallHit.point : aimPoint;
            Vector3 impactNormal = hitWall ? wallHit.normal : (muzzle - aimPoint).normalized;

            TurretShotsFired++;
            if (_turretFire != null)
                _turretFire.PlayShotVisualsAndSound(muzzle, impactPoint, impactNormal, hitWall);
            if (FlightAnim != null)
                FlightAnim.ApplyFireRecoil();

            if (hitWall)
            {
                WallBlockedShots++;
                return;
            }

            DeliverDroneHit(player, 5);
        }

        private void TickCrabCombat(Vector3 myPos, CharacterModel player, Vector3 playerPos, float dist, float dt)
        {
            FacePoint(myPos, playerPos);

            _strafeFlipTimer -= dt;
            if (_strafeFlipTimer <= 0f)
            {
                _strafeSign = -_strafeSign;
                _strafeFlipTimer = UnityEngine.Random.Range(2.0f, 3.6f);
            }

            Vector3 toP = FlatDir(myPos, playerPos);
            Vector3 flankDir = new Vector3(-toP.z, 0f, toP.x) * _strafeSign;

            if (dist > 2.05f)
            {
                // Flank arc as it approaches rather than walking dead-straight like a zombie
                float flankWeight = dist > 4.2f ? 0.58f : 0.25f;
                Vector3 approach = (toP + flankDir * flankWeight).normalized;
                MoveByDelta(myPos, approach * (3.45f * dt));
            }
            else
            {
                // Slight tactical sidestep while circling at melee range
                MoveByDelta(myPos, flankDir * (1.35f * dt));
                if (_attackCooldown <= 0f)
                {
                    DeliverDroneHit(player, 9);
                    if (CrabRig != null) CrabRig.ApplyRecoil(-toP * 1.4f);
                    _attackCooldown = 1.65f;
                }
            }
        }

        private void DeliverDroneHit(CharacterModel player, int damage)
        {
            if (player == null || player.IsDead || Model == null || Model.IsDead) return;
            player.Hit(
                damage,
                Model.Position,
                BaseElementalAttackDescription.Instance,
                null,
                0,
                Model,
                HitSource.Enemy,
                false,
                null,
                Archetype == NativeDroneArchetype.FlyingScout ? "arc_scout_drone" : "arc_crab_drone");
            AttacksDelivered++;
        }

        private bool MoveToward(Vector3 from, Vector3 dest, float speed, float stopDist, float dt)
        {
            float d = FlatDist(from, dest);
            if (d <= stopDist) return true;
            Vector3 dir = FlatDir(from, dest);
            FacePoint(from, dest);
            MoveByDelta(from, dir * Mathf.Min(speed * dt, d - stopDist));
            if (FlatDist(_lastProgressPos, Model.Position) < 0.01f)
            {
                _stuckTimer += dt;
                if (_stuckTimer > 1.0f)
                {
                    _stuckTimer = 0f;
                    return true;
                }
            }
            else
            {
                _stuckTimer = 0f;
                _lastProgressPos = Model.Position;
            }
            return false;
        }

        private void MoveByDelta(Vector3 from, Vector3 delta)
        {
            float dist = new Vector2(delta.x, delta.z).magnitude;
            if (dist < 1e-5f) return;

            Vector3 next = new Vector3(from.x + delta.x, from.y, from.z + delta.z);

            // 1. Solid tall walls & building walls (Layer 9: Obstacle) physically block BOTH drones!
            float probeY = Archetype == NativeDroneArchetype.FlyingScout ? 1.65f : 0.65f;
            float radius = Archetype == NativeDroneArchetype.FlyingScout ? 0.72f : 0.52f;
            Vector3 flatDir = new Vector3(delta.x, 0f, delta.z) / dist;
            Vector3 castOrigin = new Vector3(from.x, from.y + probeY, from.z);

            if (Physics.SphereCast(castOrigin, radius, flatDir, out RaycastHit hit, dist + 0.14f, _obstacleLayerMask, QueryTriggerInteraction.Ignore))
            {
                Vector3 n = new Vector3(hit.normal.x, 0f, hit.normal.z);
                if (n.sqrMagnitude > 1e-4f)
                {
                    n.Normalize();
                    Vector3 slide = delta - n * Vector3.Dot(delta, n);
                    float slideDist = new Vector2(slide.x, slide.z).magnitude;
                    if (slideDist > 1e-4f && !Physics.SphereCast(castOrigin, radius, new Vector3(slide.x, 0f, slide.z) / slideDist, out _, slideDist + 0.12f, _obstacleLayerMask, QueryTriggerInteraction.Ignore))
                        next = new Vector3(from.x + slide.x, from.y, from.z + slide.z);
                    else
                        next = from;
                }
                else
                {
                    next = from;
                }
            }

            // 2. Hard No-Fly Zone: Flying Scout can NEVER fly inside the Concrete Box Building (even through doorways!)
            if (Archetype == NativeDroneArchetype.FlyingScout)
            {
                if (NativeIndustrialTestArena.IsPointInNoFlyZone(next, 0.90f))
                    next = NativeIndustrialTestArena.ClampOutOfNoFlyZone(from, next, 0.90f);
                if (NativeIndustrialTestArena.IsPointInNoFlyZone(next, 0.0f))
                    NoFlyViolations++;
            }

            Model.SetPosition(next, sendEvent: true, strictConfirm: false, adjustYPosition: true);
        }

        private void FacePoint(Vector3 from, Vector3 target)
        {
            float dx = target.x - from.x;
            float dz = target.z - from.z;
            if (dx * dx + dz * dz < 1e-4f) return;
            float yaw = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
            Model.SetRotation(new Vector3(0f, yaw, 0f), true);
        }

        private static Vector3 FlatDir(Vector3 a, Vector3 b)
        {
            Vector3 d = new Vector3(b.x - a.x, 0f, b.z - a.z);
            float m = d.magnitude;
            return m > 1e-4f ? d / m : Vector3.forward;
        }

        private static float FlatDist(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }

    /// <summary>
    /// Lightweight deterministic physical scatter solver for shattered ARC debris parts.
    /// Flies radially with upward blast pop, 3D angular tumble, real LDOE terrain bounce &amp; sliding friction,
    /// then sleeps cleanly on the ground at 0 CPU cost without snagging the player's CharacterController.
    /// </summary>
    public sealed class NativeDroneDebrisScatter : MonoBehaviour
    {
        private sealed class PieceState
        {
            public Transform Tr;
            public Vector3 Vel;
            public Vector3 AngVelDeg;
            public float HalfHeight;
            public float GroundY;
            public int Bounces;
            public bool LayFlatOnGround;
            public bool Settled;
        }

        private readonly List<PieceState> _pieces = new List<PieceState>(12);
        private float _fallbackGroundY;
        private Location.Generation.LocationTerrain.LocationController _locCtrl;
        private bool _allSettled;

        public int PieceCount => _pieces.Count;
        public bool AllSettled => _allSettled;

        public void Init(float fallbackGroundY, Location.Generation.LocationTerrain.LocationController locCtrl)
        {
            _fallbackGroundY = fallbackGroundY;
            _locCtrl = locCtrl;
        }

        public void RegisterPiece(Transform piece, Vector3 blastCenter, Vector3 hitDir, float radialSpeed, float upSpeed, float halfHeight, bool layFlatOnGround = false)
        {
            if (piece == null) return;
            Vector3 outDir = piece.position - blastCenter;
            outDir.y = 0f;
            if (outDir.sqrMagnitude < 0.002f)
            {
                float ang = (_pieces.Count * 1.17f) + UnityEngine.Random.Range(-0.35f, 0.35f);
                outDir = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
            }
            else
            {
                outDir.Normalize();
            }

            Vector3 spread = (outDir * UnityEngine.Random.Range(0.75f, 1.35f) + hitDir * 0.35f);
            spread.y = 0f;
            if (spread.sqrMagnitude < 0.01f) spread = outDir;
            spread.Normalize();

            Vector3 vel = spread * (radialSpeed * UnityEngine.Random.Range(0.68f, 1.22f));
            vel.y = upSpeed * UnityEngine.Random.Range(0.65f, 1.25f);

            Vector3 angVel = new Vector3(
                UnityEngine.Random.Range(-360f, 360f),
                UnityEngine.Random.Range(-380f, 380f),
                UnityEngine.Random.Range(-360f, 360f));

            _pieces.Add(new PieceState
            {
                Tr = piece,
                Vel = vel,
                AngVelDeg = angVel,
                HalfHeight = halfHeight,
                GroundY = SampleGroundY(piece.position),
                LayFlatOnGround = layFlatOnGround
            });
            _allSettled = false;
        }

        public Vector3 ComputeCentroid()
        {
            if (_pieces.Count == 0) return transform.position;
            Vector3 sum = Vector3.zero;
            int cnt = 0;
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i].Tr != null) { sum += _pieces[i].Tr.position; cnt++; }
            }
            return cnt > 0 ? sum / cnt : transform.position;
        }

        public float ComputeMaxY()
        {
            if (_pieces.Count == 0) return _fallbackGroundY;
            float maxY = float.NegativeInfinity;
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i].Tr != null && _pieces[i].Tr.position.y > maxY)
                    maxY = _pieces[i].Tr.position.y;
            }
            return float.IsNegativeInfinity(maxY) ? _fallbackGroundY : maxY;
        }

        public float ComputeMinY()
        {
            if (_pieces.Count == 0) return _fallbackGroundY;
            float minY = float.PositiveInfinity;
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i].Tr != null && _pieces[i].Tr.position.y < minY)
                    minY = _pieces[i].Tr.position.y;
            }
            return float.IsPositiveInfinity(minY) ? _fallbackGroundY : minY;
        }

        public float ComputeSpreadMeters()
        {
            if (_pieces.Count < 2) return 0f;
            Vector3 min = _pieces[0].Tr != null ? _pieces[0].Tr.position : Vector3.zero;
            Vector3 max = min;
            for (int i = 1; i < _pieces.Count; i++)
            {
                if (_pieces[i].Tr == null) continue;
                Vector3 p = _pieces[i].Tr.position;
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }
            return new Vector2(max.x - min.x, max.z - min.z).magnitude;
        }

        private float SampleGroundY(Vector3 pos)
        {
            // IMPORTANT: In Flat locations (home, forest, rocks), LocationGrounding.TryPutOnTheGround
            // returns `pos` unchanged! Always seed `y` with `_fallbackGroundY` so pieces land on
            // real terrain (y≈0) instead of freezing at their mid-air spawn altitude.
            Vector3 probe = new Vector3(pos.x, _fallbackGroundY, pos.z);
            if (_locCtrl != null)
            {
                Vector3 g = _locCtrl.TryPutOnTheGround(probe);
                return g.y;
            }
            return _fallbackGroundY;
        }

        private void Update()
        {
            if (_allSettled || _pieces.Count == 0) return;
            float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.04f);
            bool anyActive = false;

            for (int i = 0; i < _pieces.Count; i++)
            {
                PieceState p = _pieces[i];
                if (p.Settled || p.Tr == null) continue;

                p.Vel.y -= 16.5f * dt;
                Vector3 next = p.Tr.position + p.Vel * dt;
                p.Tr.Rotate(p.AngVelDeg * dt, Space.World);

                float floorY = p.GroundY + p.HalfHeight;
                if (next.y <= floorY)
                {
                    p.GroundY = SampleGroundY(next);
                    floorY = p.GroundY + p.HalfHeight;
                }

                if (next.y <= floorY)
                {
                    next.y = floorY;
                    if (Mathf.Abs(p.Vel.y) > 0.72f && p.Bounces < 3)
                    {
                        p.Vel.y = -p.Vel.y * 0.32f;
                        p.Vel.x *= 0.62f;
                        p.Vel.z *= 0.62f;
                        p.AngVelDeg *= 0.48f;
                        p.Bounces++;
                    }
                    else
                    {
                        p.Vel.y = 0f;
                        float damp = Mathf.Exp(-8.5f * dt);
                        p.Vel.x *= damp;
                        p.Vel.z *= damp;
                        p.AngVelDeg *= Mathf.Exp(-10.5f * dt);

                        // Gently lay long detached legs horizontally on the grass instead of sticking upright
                        if (p.LayFlatOnGround)
                        {
                            Vector3 e = p.Tr.eulerAngles;
                            float yaw = e.y;
                            Quaternion flatRot = Quaternion.Euler(0f, yaw, 90f);
                            p.Tr.rotation = Quaternion.Slerp(p.Tr.rotation, flatRot, 1f - Mathf.Exp(-10f * dt));
                        }

                        if (p.Vel.x * p.Vel.x + p.Vel.z * p.Vel.z < 0.004f && p.AngVelDeg.sqrMagnitude < 12f)
                        {
                            p.Settled = true;
                        }
                    }
                }

                p.Tr.position = next;
                if (!p.Settled) anyActive = true;
            }

            if (!anyActive) _allSettled = true;
        }
    }

    /// <summary>
    /// Controls the lootable, gutted, charred ARC carcass ("тушка") that crashes straight onto LDOE's
    /// native green loot ring, burns with native LDOE fire/smoke/embers from its torn-open chassis cavity,
    /// and gently dims down to smoldering smoke once looted dry.
    /// </summary>
    public sealed class NativeDroneWreckCarcass : MonoBehaviour
    {
        private NativeDroneAgent _agent;
        private Location.Generation.LocationTerrain.LocationController _locCtrl;
        private float _fallbackGroundY;
        private float _restHeight;
        private float _velY;
        private int _bounces;
        private Quaternion _crashedTargetRot;
        private GameObject _fireRoot;
        private ParticleSystem _flamesPs;
        private ParticleSystem _smokePs;
        private ParticleSystem _embersPs;
        private Light _fireLight;
        private Transform _scorchQuad;
        private float _flickerSeed;
        private bool _hasLoot = true;
        private bool _dimmed;

        public bool Settled { get; private set; }
        public bool IsBurning => _flamesPs != null && _flamesPs.isPlaying && _flamesPs.particleCount > 0;

        public void Init(
            NativeDroneAgent agent,
            float fallbackGroundY,
            Location.Generation.LocationTerrain.LocationController locCtrl,
            GameObject fireRoot,
            bool isFlyingScout,
            bool instantSettled)
        {
            _agent = agent;
            _fallbackGroundY = fallbackGroundY;
            _locCtrl = locCtrl;
            _fireRoot = fireRoot;
            _restHeight = isFlyingScout ? 0.25f : 0.20f;
            _flickerSeed = UnityEngine.Random.Range(0f, 100f);

            float yaw = transform.eulerAngles.y;
            float tiltPitch = isFlyingScout ? UnityEngine.Random.Range(14f, 22f) : UnityEngine.Random.Range(10f, 16f);
            float tiltRoll = (UnityEngine.Random.value > 0.5f ? 1f : -1f) * UnityEngine.Random.Range(12f, 20f);
            _crashedTargetRot = Quaternion.Euler(tiltPitch, yaw, tiltRoll);

            if (_fireRoot != null)
            {
                Transform f = _fireRoot.transform.Find("Flames");
                Transform s = _fireRoot.transform.Find("BlackSmoke");
                Transform e = _fireRoot.transform.Find("HotEmbers");
                Transform l = _fireRoot.transform.Find("FireLight");
                _scorchQuad = _fireRoot.transform.Find("ScorchGroundQuad");
                if (f != null) _flamesPs = f.GetComponent<ParticleSystem>();
                if (s != null) _smokePs = s.GetComponent<ParticleSystem>();
                if (e != null) _embersPs = e.GetComponent<ParticleSystem>();
                if (l != null) _fireLight = l.GetComponent<Light>();
                if (_flamesPs != null) _flamesPs.Play(true);
                if (_smokePs != null) _smokePs.Play(true);
                if (_embersPs != null) _embersPs.Play(true);
            }

            if (instantSettled)
            {
                Vector3 p = transform.position;
                p.y = SampleGroundY(p) + _restHeight;
                transform.position = p;
                transform.rotation = _crashedTargetRot;
                Settled = true;
                AlignFireUpright();
            }
            else
            {
                _velY = isFlyingScout ? -0.8f : 0.6f;
            }
        }

        public void SyncLootAnchor(Vector3 lootWorldPos, bool hasLoot)
        {
            _hasLoot = hasLoot;
            if (_agent == null) return;
            // Smoothly keep the wrecked carcass centered inside LDOE's native green loot circle (x, z)
            Vector3 p = transform.position;
            float dx = lootWorldPos.x - p.x;
            float dz = lootWorldPos.z - p.z;
            if (dx * dx + dz * dz > 0.0004f)
            {
                float k = 1f - Mathf.Exp(-10f * Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f));
                p.x += dx * k;
                p.z += dz * k;
                transform.position = p;
            }
        }

        private float SampleGroundY(Vector3 pos)
        {
            Vector3 probe = new Vector3(pos.x, _fallbackGroundY, pos.z);
            if (_locCtrl != null)
            {
                Vector3 g = _locCtrl.TryPutOnTheGround(probe);
                return g.y;
            }
            return _fallbackGroundY;
        }

        private void AlignFireUpright()
        {
            if (_fireRoot == null) return;
            // Keep fire & smoke plumes rising straight up in world space regardless of carcass crash tilt
            _fireRoot.transform.rotation = Quaternion.identity;
            if (_scorchQuad != null)
            {
                float gy = SampleGroundY(transform.position);
                _scorchQuad.position = new Vector3(transform.position.x, gy + 0.025f, transform.position.z);
                _scorchQuad.rotation = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);
            }
        }

        private void Update()
        {
            float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.04f);

            if (!Settled)
            {
                _velY -= 18.5f * dt;
                Vector3 p = transform.position;
                p.y += _velY * dt;
                transform.rotation = Quaternion.Slerp(transform.rotation, _crashedTargetRot, 1f - Mathf.Exp(-7.5f * dt));

                float floorY = SampleGroundY(p) + _restHeight;
                if (p.y <= floorY)
                {
                    p.y = floorY;
                    if (Mathf.Abs(_velY) > 1.1f && _bounces < 1)
                    {
                        _velY = -_velY * 0.18f;
                        _bounces++;
                    }
                    else
                    {
                        _velY = 0f;
                        transform.rotation = _crashedTargetRot;
                        Settled = true;
                    }
                }
                transform.position = p;
            }

            AlignFireUpright();

            // Flicker warm orange firelight & smoothly calm tall flames to smoldering smoke once looted dry
            if (!_hasLoot && !_dimmed)
            {
                _dimmed = true;
                if (_flamesPs != null)
                {
                    var em = _flamesPs.emission;
                    em.rateOverTime = 2.5f;
                }
                if (_smokePs != null)
                {
                    var em = _smokePs.emission;
                    em.rateOverTime = 3.5f;
                }
                if (_embersPs != null)
                {
                    var em = _embersPs.emission;
                    em.rateOverTime = 1.5f;
                }
            }

            if (_fireLight != null)
            {
                float t = Time.time * 9.5f + _flickerSeed;
                float flicker = 0.80f + 0.22f * Mathf.PerlinNoise(t, _flickerSeed) + 0.12f * Mathf.Sin(t * 2.3f);
                _fireLight.intensity = (_dimmed ? 0.45f : 1.85f) * flicker;
            }
        }
    }

    /// <summary>
    /// Plays authentic LDOE Bunker Turret firing visuals (3D crossed MuzzleFlash1, sparks, muzzle point flash,
    /// high-speed bullet tracer streaks, wall impact sparks) and genuine LDOE bunker turret audio clips.
    /// </summary>
    public sealed class NativeDroneTurretFireController : MonoBehaviour
    {
        public Transform MuzzleTransform { get; private set; }
        public bool HasTurretAudio => _fireClip != null;

        private GameObject _flashQuads;
        private Light _muzzleLight;
        private ParticleSystem _muzzleSparks;
        private GameObject _bulletPrefab;
        private GameObject _impactSparksPrefab;

        private AudioSource _audio;
        private AudioClip _fireClip;
        private AudioClip _damageClip;
        private AudioClip _deathClip;

        private float _flashTimer;
        private float _lastDamageSfxTime;

        public void Init(Transform muzzleParent)
        {
            MuzzleTransform = muzzleParent != null ? muzzleParent : transform;

            GameObject vfxPrefab = Resources.Load<GameObject>("ArcDrones/ArcDrone1_TurretFireVfx");
            if (vfxPrefab != null)
            {
                GameObject inst = UnityEngine.Object.Instantiate(vfxPrefab, MuzzleTransform, false);
                inst.name = "TurretMuzzleVfx";
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.identity;
                Transform fq = inst.transform.Find("FlashQuads");
                Transform ml = inst.transform.Find("MuzzleLight");
                Transform sp = inst.transform.Find("MuzzleSparks");
                if (fq != null) { _flashQuads = fq.gameObject; _flashQuads.SetActive(false); }
                if (ml != null) { _muzzleLight = ml.GetComponent<Light>(); ml.gameObject.SetActive(false); }
                if (sp != null) _muzzleSparks = sp.GetComponent<ParticleSystem>();
            }

            _bulletPrefab = Resources.Load<GameObject>("ArcDrones/ArcDrone1_TurretBullet");
            _impactSparksPrefab = Resources.Load<GameObject>("ArcDrones/ArcDrone1_WallImpactSparks");

            _fireClip = Resources.Load<AudioClip>("ArcDrones/Audio/sounds_other_bunker_turret_fire");
            _damageClip = Resources.Load<AudioClip>("ArcDrones/Audio/sounds_other_bunker_turret_damage");
            _deathClip = Resources.Load<AudioClip>("ArcDrones/Audio/sounds_other_bunker_turret_death");

            _audio = MuzzleTransform.gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0.72f;
            _audio.minDistance = 4f;
            _audio.maxDistance = 30f;
            _audio.rolloffMode = AudioRolloffMode.Linear;
            _audio.volume = 0.85f;
        }

        public void PlayShotVisualsAndSound(Vector3 muzzlePos, Vector3 targetPos, Vector3 hitNormal, bool hitWall)
        {
            Vector3 shotDir = (targetPos - muzzlePos);
            float dist = shotDir.magnitude;
            if (dist < 0.05f) return;
            shotDir /= dist;

            if (MuzzleTransform != null)
                MuzzleTransform.rotation = Quaternion.LookRotation(shotDir, Vector3.up);

            if (_flashQuads != null)
            {
                _flashQuads.SetActive(true);
                _flashQuads.transform.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(0f, 360f));
                float sc = UnityEngine.Random.Range(0.85f, 1.25f);
                _flashQuads.transform.localScale = new Vector3(sc, sc, sc);
            }
            if (_muzzleLight != null) _muzzleLight.gameObject.SetActive(true);
            if (_muzzleSparks != null) _muzzleSparks.Play(true);
            _flashTimer = 0.065f;

            if (_bulletPrefab != null)
            {
                GameObject tracerGo = UnityEngine.Object.Instantiate(_bulletPrefab, muzzlePos, Quaternion.LookRotation(shotDir, Vector3.up));
                var tracer = tracerGo.AddComponent<NativeTurretBulletTracer>();
                tracer.Launch(muzzlePos, targetPos, hitNormal, hitWall ? _impactSparksPrefab : null);
            }

            if (_audio != null && _fireClip != null)
            {
                _audio.pitch = UnityEngine.Random.Range(0.95f, 1.07f);
                _audio.PlayOneShot(_fireClip, 0.88f);
            }
        }

        public void PlayDamageSound()
        {
            if (_audio == null || _damageClip == null) return;
            if (Time.time - _lastDamageSfxTime < 0.14f) return;
            _lastDamageSfxTime = Time.time;
            _audio.pitch = UnityEngine.Random.Range(0.94f, 1.08f);
            _audio.PlayOneShot(_damageClip, 0.72f);
        }

        public void PlayDeathSoundAt(Vector3 worldPos)
        {
            if (_deathClip != null)
                AudioSource.PlayClipAtPoint(_deathClip, worldPos, 0.92f);
        }

        private void Update()
        {
            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f)
                {
                    if (_flashQuads != null) _flashQuads.SetActive(false);
                    if (_muzzleLight != null) _muzzleLight.gameObject.SetActive(false);
                }
            }
        }
    }

    public sealed class NativeTurretBulletTracer : MonoBehaviour
    {
        private Vector3 _end;
        private Vector3 _normal;
        private GameObject _impactPrefab;
        private float _speed = 56f;
        private float _life;
        private float _maxLife;

        public void Launch(Vector3 start, Vector3 end, Vector3 normal, GameObject impactPrefab)
        {
            _end = end;
            _normal = normal;
            _impactPrefab = impactPrefab;
            float dist = Vector3.Distance(start, end);
            _maxLife = Mathf.Clamp(dist / _speed, 0.04f, 0.35f);
            transform.position = start;
            if (dist > 0.01f)
                transform.rotation = Quaternion.LookRotation((end - start) / dist, Vector3.up);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _life += dt;
            transform.position += transform.forward * (_speed * dt);
            if (_life >= _maxLife)
            {
                if (_impactPrefab != null)
                {
                    Quaternion rot = _normal.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(_normal) : Quaternion.identity;
                    UnityEngine.Object.Instantiate(_impactPrefab, _end, rot);
                }
                Destroy(gameObject);
            }
        }
    }
}
