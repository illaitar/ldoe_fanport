// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class WeaponContainer : global::UnityEngine.MonoBehaviour
    {
        public enum WeaponAttackAnimation
        {
            Fists = 0,
            Knife = 1,
            OneHand = 2,
            TwoHands = 3,
            Pistol = 4,
            ScoutRifle = 5,
            AutoRifle = 6,
            Heavy = 7,
            Shotgun = 8,
            Minigun = 9,
            Bow = 10,
            DualPistols = 11,
            TwoHandPistols = 12,
            Winchester = 13,
            Harpoon = 14,
            Crossbow = 15,
            RifleButt = 16,
            MinivanTurret = 17,
            ShieldAndPistol = 100,
            ShieldAndShotgun = 101,
            Alebarda = 102,
            Chainsaw = 103,
        }

        public enum WeaponMovementAnimation
        {
            Free = 0,
            OneHand = 1,
            Rifle = 2,
            Heavy = 3,
            SneakFree = 4,
            SneakRifle = 5,
            Piss = 6,
            Minigun = 7,
            Bow = 8,
            Crossbow = 14,
            SneakCrossbow = 15,
            ShieldAndWeapon = 100,
            SneakShieldAndWeapon = 200,
        }

        public enum EWeaponHanding
        {
            Right = 0,
            Left = 1,
            Back = 2,
            ShieldAndWeapon = 100,
            Stationary = 200,
            Nearby = 300,
        }

        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView WeaponGenerationView;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> ChangeLayerObjects =
            new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform RootTransform;
        public global::UnityEngine.Transform LeftMaleHand0TargetIK;
        public global::UnityEngine.Transform LeftMaleHand1TargetIK;
        public global::UnityEngine.Transform LeftFemaleHand0TargetIK;
        public global::UnityEngine.Transform LeftFemaleHand1TargetIK;
        public global::UnityEngine.GameObject WeaponObject;
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer.WeaponAttackAnimation AttackAnimation;
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer.WeaponMovementAnimation MovementAnimation;
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer.WeaponMovementAnimation SneakAnimation;
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer.EWeaponHanding WeaponHanding;
        [global::UnityEngine.SpaceAttribute]
        public bool UseTargetBloodSfx;
        public global::UnityEngine.Animator WeaponAnimator;
        public global::Assets.Core.Any.SfxController WeaponStartAttackSfx;
        public global::Assets.Core.Any.SfxController WeaponAttackSfx;
        public global::Assets.Core.Any.SfxController WeaponBulletShellSfx;
        public global::Assets.Core.Any.SfxController WeaponSpellSfx;
        public global::Assets.Core.Any.SfxController WeaponHitSfx;
        public global::Assets.Core.Any.SfxController WeaponBreakSfx;
        public global::Assets.Core.Any.SfxController WeaponPerkSfx;
        public global::Assets.Core.Any.XWeaponTrail.WeaponTrail WeaponTrail;
        public global::Assets.Core.Game.Battle.Equipment.WeaponFxController WeaponFxController;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer> PhysicsContainers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform WeaponDualTransform;
        public global::Assets.Core.Any.SfxController WeaponDualAttackSfx;
        public int WeaponDualAttackLeftIndex;
        public int WeaponDualAttackRightIndex;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ShootTransform;
        private global::System.Collections.Generic.List<global::UnityEngine.Material> _defaultMaterials =
            new global::System.Collections.Generic.List<global::UnityEngine.Material>();
        public global::UnityEngine.Vector3 WeaponStandOffsetPosition;
        public global::UnityEngine.Vector3 WeaponStantOffsetRotation;

        // PORTED_RVA: 0x4aad9a8
        private void Awake()
        {
            FillDefaultMaterials();
            Prepare();
        }

        // PORTED_RVA: 0x4aad9c0
        private void FillDefaultMaterials()
        {
            _defaultMaterials.Clear();
            if (WeaponGenerationView != null)
            {
                foreach (global::UnityEngine.Renderer renderer in WeaponGenerationView.MeshRenderers)
                {
                    _defaultMaterials.Add(renderer.material);
                }
            }
        }

        // PORTED_RVA: 0x4aadbf8
        public void Prepare()
        {
            ReleaseGeneratedWeapon();
            transform.localPosition = global::UnityEngine.Vector3.zero;
            transform.localRotation = global::UnityEngine.Quaternion.identity;
            if (PhysicsContainers.Count == 0)
            {
                PhysicsContainers.Add(new global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer(WeaponObject));
                if (WeaponDualTransform != null)
                {
                    PhysicsContainers.Add(new global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer(WeaponDualTransform.gameObject));
                }
            }
            foreach (global::Assets.Core.Game.Battle.Equipment.PrefabPhysicsContainer physicsContainer in PhysicsContainers)
            {
                physicsContainer.Prepare();
            }
            RestoreDefaultMaterials();
        }

        // PORTED_RVA: 0x4aadf84
        public void ReleaseGeneratedWeapon()
        {
            if (WeaponGenerationView != null)
            {
                global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.ReleaseView(WeaponGenerationView);
            }
        }

        // PORTED_RVA: 0x4aae194
        public void SetMaterial(global::UnityEngine.Material material)
        {
            if (WeaponGenerationView != null)
            {
                foreach (global::UnityEngine.Renderer renderer in WeaponGenerationView.MeshRenderers)
                {
                    renderer.material = material;
                }
            }
        }

        // PORTED_RVA: 0x4aae024
        public void RestoreDefaultMaterials()
        {
            if (WeaponGenerationView == null)
            {
                return;
            }
            for (int i = 0; i < _defaultMaterials.Count; i++)
            {
                WeaponGenerationView.MeshRenderers[i].material = _defaultMaterials[i];
            }
        }

        // PORTED_RVA: 0x4aae320
        public void StartAction(int trigger)
        {
            if (WeaponAnimator != null)
            {
                WeaponAnimator.SetTrigger(trigger);
            }
        }

        // PORTED_RVA: 0x4aad80c
        public virtual void AddEffect(global::UnityEngine.GameObject go)
        {
        }

        // PORTED_RVA: 0x4aad870
        public virtual void RemoveDestroySFX(global::UnityEngine.GameObject go)
        {
            global::UnityEngine.Object.Destroy(go);
        }

        // PORTED_RVA: 0x4aae3b8
        public global::UnityEngine.Transform GetLeftHand0TargetIK(global::Assets.Core.Models.Characters.CharacterGender gender)
        {
            if (gender == global::Assets.Core.Models.Characters.CharacterGender.Female)
            {
                return LeftFemaleHand0TargetIK;
            }
            if (gender == global::Assets.Core.Models.Characters.CharacterGender.Male)
            {
                return LeftMaleHand0TargetIK;
            }
            return null;
        }

        // PORTED_RVA: 0x4aae3e0
        public global::UnityEngine.Transform GetLeftHand1TargetIK(global::Assets.Core.Models.Characters.CharacterGender gender)
        {
            if (gender == global::Assets.Core.Models.Characters.CharacterGender.Female)
            {
                return LeftFemaleHand1TargetIK;
            }
            if (gender == global::Assets.Core.Models.Characters.CharacterGender.Male)
            {
                return LeftMaleHand1TargetIK;
            }
            return null;
        }

        // PORTED_RVA: 0x4aad8cc
        public WeaponContainer()
        {
        }
    }
}
