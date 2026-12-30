using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using UnityEngine;
using LdoeCharCtrl = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.ArcDrones
{
    /// <summary>
    /// Standalone Industrial Test Location inside LDOE's live Battle scene:
    /// - Cleanly disables all Base_01 terrain, grass, pine trees, berry bushes, rocks &amp; pickup truck
    /// - Spawns a dedicated 76m x 76m industrial asphalt &amp; 36m x 32m enclosed poured-concrete test facility at (0, 0, 0)
    /// - Places the Walk-In Concrete Box Building (8.6m x 7.4m, 3.8m tall, 2 wide open doorways South &amp; East,
    ///   auto-cutaway roof &amp; hard No-Fly Zone for flying drones) + 3 Tall Reinforced Concrete Blast Walls (5.8m x 3.8m)
    /// - Teleports the player straight into the clean industrial test yard holding the original LDOE AK-47.
    /// </summary>
    public sealed class NativeIndustrialTestArena : MonoBehaviour
    {
        public static NativeIndustrialTestArena Active { get; private set; }

        public bool IsSpawned { get; private set; }
        public Vector3 ArenaCenter { get; private set; }
        public Vector3 BuildingCenter { get; private set; }
        public Vector3 PlayerSpawnPoint { get; private set; }
        public Vector3 ScoutSpawnPoint { get; private set; }
        public Vector3 CrabSpawnPoint { get; private set; }
        public Bounds BuildingNoFlyBounds { get; private set; }
        public Bounds BuildingInnerBounds { get; private set; }
        public Vector3 SouthDoorwayOutside { get; private set; }
        public Vector3 EastDoorwayOutside { get; private set; }
        public int TallWallCount { get; private set; }
        public bool RoofHidden { get; private set; }
        public bool IsPlayerInsideBuilding { get; private set; }

        private BattleController _battle;
        private GameObject _roofGroup;
        private readonly List<GameObject> _disabledBaseObjects = new List<GameObject>(32);

        public static void SpawnForBattle(BattleController battle)
        {
            Despawn();
            if (battle == null || battle.Location == null) return;
            if (!string.Equals(battle.Location.Id, "home", StringComparison.OrdinalIgnoreCase)) return;

            var go = new GameObject("NativeIndustrialTestArena");
            Active = go.AddComponent<NativeIndustrialTestArena>();
            Active.Initialize(battle);
        }

        public static void Despawn()
        {
            if (Active != null)
            {
                UnityEngine.Object.Destroy(Active.gameObject);
                Active = null;
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _disabledBaseObjects.Count; i++)
            {
                if (_disabledBaseObjects[i] != null) _disabledBaseObjects[i].SetActive(true);
            }
            _disabledBaseObjects.Clear();
            if (Active == this) Active = null;
        }

        private void Initialize(BattleController battle)
        {
            _battle = battle;

            // 1. Cleanly hide ALL Base_01 terrain chunks, grass, pine trees, berry bushes, stones, logs, and pickup truck!
            HideBase01Environment(battle);

            // 2. Clean world-centered coordinates for the standalone Industrial Concrete Compound (y = 0)
            ArenaCenter = Vector3.zero;
            BuildingCenter = new Vector3(0f, 0f, 4.2f);
            PlayerSpawnPoint = new Vector3(0f, 0f, -8.5f);
            ScoutSpawnPoint = new Vector3(6.8f, 0f, -1.8f);
            CrabSpawnPoint = new Vector3(-6.2f, 0f, -5.2f);

            // 3. Full standalone 76m x 76m asphalt + 36m x 32m poured concrete compound + perimeter walls + Ground collider
            GameObject yardPrefab = Resources.Load<GameObject>("ArcDrones/Arena/IndustrialYard_Ground");
            if (yardPrefab != null)
            {
                GameObject yard = UnityEngine.Object.Instantiate(yardPrefab, ArenaCenter, Quaternion.identity, transform);
                yard.name = "IndustrialYard_Ground";
            }

            // 4. Concrete Box Building (8.6m x 7.4m, 3.8m tall, wide open South & East 2.4m doorways)
            GameObject bldgPrefab = Resources.Load<GameObject>("ArcDrones/Arena/Prop_ConcreteBoxBuilding");
            if (bldgPrefab != null)
            {
                GameObject bldg = UnityEngine.Object.Instantiate(bldgPrefab, BuildingCenter, Quaternion.identity, transform);
                bldg.name = "ConcreteBoxBuilding";
                Transform roofT = bldg.transform.Find("RoofGroup");
                if (roofT != null) _roofGroup = roofT.gameObject;
            }

            BuildingNoFlyBounds = new Bounds(
                new Vector3(BuildingCenter.x, 2.2f, BuildingCenter.z),
                new Vector3(9.8f, 6.0f, 7.4f));
            BuildingInnerBounds = new Bounds(
                new Vector3(BuildingCenter.x, 1.5f, BuildingCenter.z),
                new Vector3(9.0f, 4.0f, 6.6f));
            SouthDoorwayOutside = new Vector3(BuildingCenter.x - 1.2f, 0f, BuildingCenter.z - 5.2f);
            EastDoorwayOutside = new Vector3(BuildingCenter.x + 6.4f, 0f, BuildingCenter.z);

            // 5. Spawn 3 Tall Reinforced Concrete Blast Walls (5.8m x 3.8m) as clean tactical cover lanes
            GameObject wallPrefab = Resources.Load<GameObject>("ArcDrones/Arena/Prop_TallConcreteWall");
            TallWallCount = 0;
            if (wallPrefab != null)
            {
                (Vector3 pos, float yaw)[] wallSpecs =
                {
                    // East courtyard flank blast wall (clear of East doorway)
                    (new Vector3( 10.2f, 0f,  4.2f),  86f),
                    // South-East angled concrete cover wall (between player & Scout lane)
                    (new Vector3(  6.8f, 0f, -6.2f),  24f),
                    // West flank concrete blast wall (framing Crab approach)
                    (new Vector3( -9.4f, 0f,  0.5f), -76f)
                };

                for (int i = 0; i < wallSpecs.Length; i++)
                {
                    GameObject w = UnityEngine.Object.Instantiate(wallPrefab, wallSpecs[i].pos, Quaternion.Euler(0f, wallSpecs[i].yaw, 0f), transform);
                    w.name = "TallConcreteWall_" + i;
                    TallWallCount++;
                }
            }

            // 6. Teleport player directly into the clean Industrial Test Location facing the Concrete Box Building!
            TeleportPlayerToTestYard(battle);
            IsSpawned = true;
        }

        private void HideBase01Environment(BattleController battle)
        {
            if (battle == null || battle.LocationController == null) return;
            try
            {
                battle.LocationController.EnableGrass(false);
            }
            catch (Exception) { }

            Transform locRoot = battle.LocationController.LocationContainer != null
                ? battle.LocationController.LocationContainer.LocationTransform
                : null;
            if (locRoot == null) return;

            for (int i = 0; i < locRoot.childCount; i++)
            {
                GameObject child = locRoot.GetChild(i).gameObject;
                if (child == null || !child.activeSelf) continue;
                // Keep live CharacterControllers (player + ARC drones) and SFX pools active; hide ALL Base_01 terrain, trees, rocks, bushes, pickup truck & exit triggers!
                if (child.GetComponent<LdoeCharCtrl>() != null) continue;
                if (child.GetComponentInChildren<LdoeCharCtrl>(true) != null) continue;
                if (child.name.IndexOf("SfxPool", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                child.SetActive(false);
                _disabledBaseObjects.Add(child);
            }
        }

        private void TeleportPlayerToTestYard(BattleController battle)
        {
            CharacterModel player = battle?.Character;
            if (player == null) return;
            player.SetPosition(PlayerSpawnPoint, sendEvent: true, strictConfirm: true, adjustYPosition: false);
            player.SetRotation(new Vector3(0f, 18f, 0f), true);

            if (battle.Characters != null && battle.Characters.TryGetValue(player, out LdoeCharCtrl pCtrl) && pCtrl != null)
            {
                pCtrl.SetStartPosition(true);
            }
        }

        private void Update()
        {
            if (!IsSpawned || _battle == null || _battle.Character == null) return;
            Vector3 p = _battle.Character.Position;
            bool inside =
                p.x >= BuildingInnerBounds.min.x && p.x <= BuildingInnerBounds.max.x &&
                p.z >= BuildingInnerBounds.min.z && p.z <= BuildingInnerBounds.max.z;
            IsPlayerInsideBuilding = inside;

            if (_roofGroup != null && _roofGroup.activeSelf == inside)
            {
                _roofGroup.SetActive(!inside);
                RoofHidden = inside;
            }
        }

        public static bool IsPointInNoFlyZone(Vector3 worldPos, float padding = 0.85f)
        {
            if (Active == null || !Active.IsSpawned) return false;
            Bounds b = Active.BuildingNoFlyBounds;
            return worldPos.x >= b.min.x - padding && worldPos.x <= b.max.x + padding &&
                   worldPos.z >= b.min.z - padding && worldPos.z <= b.max.z + padding;
        }

        public static Vector3 ClampOutOfNoFlyZone(Vector3 fromPos, Vector3 desiredPos, float padding = 0.85f)
        {
            if (!IsPointInNoFlyZone(desiredPos, padding)) return desiredPos;

            Bounds b = Active.BuildingNoFlyBounds;
            float minX = b.min.x - padding;
            float maxX = b.max.x + padding;
            float minZ = b.min.z - padding;
            float maxZ = b.max.z + padding;

            float dLeft = Mathf.Abs(desiredPos.x - minX);
            float dRight = Mathf.Abs(maxX - desiredPos.x);
            float dBack = Mathf.Abs(desiredPos.z - minZ);
            float dFront = Mathf.Abs(maxZ - desiredPos.z);

            float best = Mathf.Min(Mathf.Min(dLeft, dRight), Mathf.Min(dBack, dFront));
            Vector3 clamped = desiredPos;
            if (best == dLeft) clamped.x = minX - 0.04f;
            else if (best == dRight) clamped.x = maxX + 0.04f;
            else if (best == dBack) clamped.z = minZ - 0.04f;
            else clamped.z = maxZ + 0.04f;
            return clamped;
        }
    }
}
