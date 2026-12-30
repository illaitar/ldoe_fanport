using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.State;
using Assets.Core.Models.Weapon;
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
        public int HitsReceived { get; private set; }
        public bool UsingAi3dModel { get; private set; }
        public Vector3 VisualWorldPosition =>
            _rigRoot != null ? _rigRoot.transform.position :
            (LdoeController != null && LdoeController.CharacterContainer != null && LdoeController.CharacterContainer.Transfrom != null
                ? LdoeController.CharacterContainer.Transfrom.position
                : (Model != null ? Model.Position : transform.position));

        private BattleController _battle;
        private GameObject _rigRoot;
        private readonly List<Renderer> _hiddenZombieRenderers = new List<Renderer>(16);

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

            BuildPatrolLoop(homePos);
            if (!ctrl.StartPositionIsSet)
                ctrl.SetStartPosition(true);
            HideNativeZombieVisuals();
            BuildMinimalProceduralRig();

            Model.OnHit += HandleNativeHit;
            Model.Died += HandleNativeDied;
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

            if (FlightAnim != null)
                FlightAnim.ApplyHitKick(hitDir.normalized, 1.15f);
            if (CrabRig != null)
                CrabRig.ApplyRecoil(hitDir.normalized * 2.2f);

            if (AiState != NativeDroneAiState.Dead)
            {
                AiState = NativeDroneAiState.Combat;
                _investigateTarget = sourcePosition;
                NativeDroneCoordinator.BroadcastAlert(sourcePosition, this);
            }
        }

        private void HandleNativeDied(CharacterModel character)
        {
            AiState = NativeDroneAiState.Dead;
            if (FlightAnim != null)
                FlightAnim.SetState(NativeFlightState.DeadCrash, Vector3.zero, false);
            if (CrabRig != null)
                CrabRig.SetState(NativeCrabAnimState.Dead);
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
            float coneRadius = sneaking ? 5.0f : (Archetype == NativeDroneArchetype.FlyingScout ? 11.2f : 9.2f);
            if (dist <= closeRadius) return true;
            if (dist > coneRadius) return false;

            Vector3 fwd = Quaternion.Euler(0f, Model.Rotation.y, 0f) * Vector3.forward;
            Vector3 toP = new Vector3(playerPos.x - myPos.x, 0f, playerPos.z - myPos.z).normalized;
            float dot = Vector3.Dot(fwd, toP);
            float minDot = sneaking ? 0.55f : 0.20f;
            return dot >= minDot;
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

            if (AiState == NativeDroneAiState.AimTelegraph)
            {
                _telegraphTimer -= dt;
                // Slow micro-drift while locking aim
                Vector3 toP = FlatDir(myPos, playerPos);
                Vector3 strafe = new Vector3(-toP.z, 0f, toP.x) * _strafeSign;
                MoveByDelta(myPos, strafe * (0.95f * dt));

                if (_telegraphTimer <= 0f)
                {
                    if (_burstShotsLeft > 0)
                    {
                        _burstGapTimer -= dt;
                        if (_burstGapTimer <= 0f)
                        {
                            DeliverDroneHit(player, 6);
                            if (FlightAnim != null) FlightAnim.ApplyFireRecoil();
                            _burstShotsLeft--;
                            _burstGapTimer = 0.22f;
                        }
                    }
                    else
                    {
                        AiState = NativeDroneAiState.Combat;
                        _attackCooldown = 2.35f;
                    }
                }
                return;
            }

            // Tactical standoff orbit: keeps 5.0..6.8m range and strafes continuously
            _strafeFlipTimer -= dt;
            if (_strafeFlipTimer <= 0f)
            {
                _strafeSign = -_strafeSign;
                _strafeFlipTimer = UnityEngine.Random.Range(2.4f, 4.4f);
            }

            Vector3 dirToP = FlatDir(myPos, playerPos);
            Vector3 tangent = new Vector3(-dirToP.z, 0f, dirToP.x) * _strafeSign;
            float radialWeight = 0f;
            if (dist > 6.8f) radialWeight = 0.85f;
            else if (dist < 4.5f) radialWeight = -0.85f;

            Vector3 moveDir = (tangent * 0.92f + dirToP * radialWeight).normalized;
            Vector3 prevPos = myPos;
            MoveByDelta(myPos, moveDir * (3.65f * dt));

            // Flip orbit direction if blocked by a tree/rock/wall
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

            if (_attackCooldown <= 0f && dist <= 9.5f)
            {
                AiState = NativeDroneAiState.AimTelegraph;
                _telegraphTimer = 0.45f;
                _burstShotsLeft = 2;
                _burstGapTimer = 0f;
            }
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
            Vector3 next = new Vector3(from.x + delta.x, from.y, from.z + delta.z);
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
}
