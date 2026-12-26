// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponHelper
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Sync.Controllers.Weapons;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public static class SwitchScreenWeaponHelper
    {
        private static readonly int ParamActionAttackMeleeFists;
        private static readonly int ParamActionAttackMeleeOneHand;
        private static readonly int ParamActionAttackMeleeTwoHands;
        private static readonly int ParamActionAttackRangePistol;
        private static readonly int ParamActionAttackRangeRifle;
        private static readonly int ParamActionAttackRangeShotgun;
        private static readonly int ParamActionAttackRangeHarpoon;
        private static readonly int ParamActionAttackRangeWinchester;
        private static readonly int ParamActionAttackHeavy;
        private static readonly int ParamActionAttackMinigun;
        private static readonly int ParamActionAttackDualPistols;
        private static readonly int ParamActionAttackBowStart;
        private static readonly int ParamActionAttackCrossbowStart;
        private static readonly int AttackShotgunWithShield;

        // PORTED_RVA: 0x4820df8
        public static EquipmentController GetWeaponPlacerPrefab(LoadManager loadManager, References references, string weaponId)
        {
            return loadManager.GetLoader(LoaderType.Equip).GetComponent<EquipmentController>(references.WeaponViews[weaponId].PrefabAddressables);
        }

        // PORTED_RVA: 0x481fcb4
        public static SyncHandItemController GetSyncWeaponPlacerPrefab(LoadManager loadManager, References references, string weaponId)
        {
            return loadManager.GetLoader(LoaderType.Equip).GetComponent<SyncHandItemController>(references.SyncInventoryItemViewDescriptions[weaponId].PrefabAddressables);
        }

        // PORTED_RVA: 0x4820ea0
        public static WeaponGenerationWeaponAsset GetWeaponAsset(LoadManager loadManager, string weaponId)
        {
            return loadManager.GetLoader(LoaderType.Equip).Get<WeaponGenerationWeaponAsset>("asset_" + weaponId);
        }

        // PORTED_RVA: 0x4820f38
        public static void CombineMesh(List<WeaponGenerationView> views, WeaponGenerationData data, WeaponGenerationWeaponAsset weapon, Transform parentTransform)
        {
            DestroyGeneratedMeshes(views);
            if (weapon.IsSkinnedMeshRenderer)
            {
                List<CombineInstance> combineInstances = new List<CombineInstance>();
                List<BoneWeight> boneWeights = new List<BoneWeight>();
                Mesh meshForBindposes = null;
                foreach (WeaponGenerationModule module in weapon.DefaultModules)
                {
                    PrepareCombineInstance(ref combineInstances, ref boneWeights, ref meshForBindposes, module.Mesh);
                }
                Mesh secondWeaponMesh = null;
                foreach (string slotId in data.Modules.Keys)
                {
                    string moduleId = data.Modules[slotId];
                    if (moduleId != "null" && weapon.TryGetSlot(slotId, out WeaponGenerationSlot slot))
                    {
                        WeaponGenerationModule module = slot.GetModule(data.Modules[slotId]);
                        if (slot.SecondWeapon)
                        {
                            secondWeaponMesh = module.Mesh;
                        }
                        else
                        {
                            PrepareCombineInstance(ref combineInstances, ref boneWeights, ref meshForBindposes, module.Mesh);
                        }
                    }
                }
                if (meshForBindposes != null)
                {
                    Mesh combined = new Mesh();
                    combined.CombineMeshes(combineInstances.ToArray(), true, false, false);
                    combined.boneWeights = boneWeights.ToArray();
                    combined.bindposes = meshForBindposes.bindposes;
                    combined.RecalculateBounds();
                    foreach (WeaponGenerationView view in views)
                    {
                        view.SkinnedMeshRenderer.sharedMesh = combined;
                        view.RuntimeGeneratedMainMesh = combined;
                    }
                }
                foreach (WeaponGenerationView view in views)
                {
                    if (view.SecondWeaponMeshFilter != null)
                    {
                        view.SecondWeaponMeshFilter.sharedMesh = secondWeaponMesh;
                    }
                }
            }
            else
            {
                List<CombineInstance> combineInstances = new List<CombineInstance>();
                foreach (WeaponGenerationModule module in weapon.DefaultModules)
                {
                    PrepareCombineInstance(ref combineInstances, module.Mesh, parentTransform);
                }
                Mesh secondWeaponMesh = null;
                foreach (string slotId in data.Modules.Keys)
                {
                    string moduleId = data.Modules[slotId];
                    if (moduleId != "null" && weapon.TryGetSlot(slotId, out WeaponGenerationSlot slot))
                    {
                        WeaponGenerationModule module = slot.GetModule(data.Modules[slotId]);
                        if (slot.SecondWeapon)
                        {
                            secondWeaponMesh = module.Mesh;
                        }
                        else
                        {
                            PrepareCombineInstance(ref combineInstances, module.Mesh, parentTransform);
                        }
                    }
                }
                Mesh combined = new Mesh();
                combined.CombineMeshes(combineInstances.ToArray(), true, false, false);
                combined.RecalculateBounds();
                foreach (WeaponGenerationView view in views)
                {
                    view.MeshFilter.sharedMesh = combined;
                    view.RuntimeGeneratedMainMesh = combined;
                }
                foreach (WeaponGenerationView view in views)
                {
                    if (view.SecondWeaponMeshFilter != null)
                    {
                        view.SecondWeaponMeshFilter.sharedMesh = secondWeaponMesh;
                    }
                }
            }
        }

        // PORTED_RVA: 0x481fff8
        public static void DestroyGeneratedMeshes(IEnumerable<WeaponGenerationView> views)
        {
            Mesh[] meshes = views
                .Where(view => view != null && view.RuntimeGeneratedMainMesh != null)
                .Select(view => view.RuntimeGeneratedMainMesh)
                .Distinct()
                .ToArray();

            foreach (WeaponGenerationView view in views)
            {
                if (view == null || view.RuntimeGeneratedMainMesh == null)
                {
                    continue;
                }
                if (view.SkinnedMeshRenderer != null && view.SkinnedMeshRenderer.sharedMesh == view.RuntimeGeneratedMainMesh)
                {
                    view.SkinnedMeshRenderer.sharedMesh = null;
                }
                if (view.MeshFilter != null && view.MeshFilter.sharedMesh == view.RuntimeGeneratedMainMesh)
                {
                    view.MeshFilter.sharedMesh = null;
                }
                view.RuntimeGeneratedMainMesh = null;
            }

            for (int i = 0; i < meshes.Length; i++)
            {
                UnityEngine.Object.Destroy(meshes[i]);
            }
        }

        // PORTED_RVA: 0x4822340
        private static void PrepareCombineInstance(ref List<CombineInstance> combineInstances, ref List<BoneWeight> boneWeights, ref Mesh meshForBindposes, Mesh mesh)
        {
            if (mesh == null)
            {
                return;
            }
            if (meshForBindposes == null)
            {
                meshForBindposes = mesh;
            }
            CombineInstance combineInstance = default(CombineInstance);
            combineInstance.mesh = mesh;
            combineInstances.Add(combineInstance);
            BoneWeight[] weights = mesh.boneWeights;
            for (int i = 0; i < weights.Length; i++)
            {
                boneWeights.Add(weights[i]);
            }
        }

        // PORTED_RVA: 0x48225b0
        private static void PrepareCombineInstance(ref List<CombineInstance> combineInstances, Mesh mesh, Transform parentTransform)
        {
            if (mesh == null)
            {
                return;
            }
            CombineInstance combineInstance = default(CombineInstance);
            combineInstance.mesh = mesh;
            combineInstance.transform = parentTransform.localToWorldMatrix;
            combineInstances.Add(combineInstance);
        }

        // PORTED_RVA: 0x4822048
        public static int GetWeaponAnimationTrigger(WeaponContainer.WeaponAttackAnimation attackAnimation)
        {
            switch (attackAnimation)
            {
                case WeaponContainer.WeaponAttackAnimation.Fists:
                    return ParamActionAttackMeleeFists;
                case WeaponContainer.WeaponAttackAnimation.Knife:
                    return 0;
                case WeaponContainer.WeaponAttackAnimation.OneHand:
                    return ParamActionAttackMeleeOneHand;
                case WeaponContainer.WeaponAttackAnimation.TwoHands:
                    return ParamActionAttackMeleeTwoHands;
                case WeaponContainer.WeaponAttackAnimation.Pistol:
                case WeaponContainer.WeaponAttackAnimation.TwoHandPistols:
                    return ParamActionAttackRangePistol;
                case WeaponContainer.WeaponAttackAnimation.ScoutRifle:
                case WeaponContainer.WeaponAttackAnimation.AutoRifle:
                case WeaponContainer.WeaponAttackAnimation.RifleButt:
                    return ParamActionAttackRangeRifle;
                case WeaponContainer.WeaponAttackAnimation.Heavy:
                    return ParamActionAttackHeavy;
                case WeaponContainer.WeaponAttackAnimation.Shotgun:
                    return ParamActionAttackRangeShotgun;
                case WeaponContainer.WeaponAttackAnimation.Minigun:
                    return ParamActionAttackMinigun;
                case WeaponContainer.WeaponAttackAnimation.Bow:
                    return ParamActionAttackBowStart;
                case WeaponContainer.WeaponAttackAnimation.DualPistols:
                    return ParamActionAttackDualPistols;
                case WeaponContainer.WeaponAttackAnimation.Winchester:
                    return ParamActionAttackRangeWinchester;
                case WeaponContainer.WeaponAttackAnimation.Harpoon:
                    return ParamActionAttackRangeHarpoon;
                case WeaponContainer.WeaponAttackAnimation.Crossbow:
                    return ParamActionAttackCrossbowStart;
                case WeaponContainer.WeaponAttackAnimation.ShieldAndShotgun:
                    return AttackShotgunWithShield;
                default:
                    return 0;
            }
        }

        // PORTED_RVA: 0x4822748
        static SwitchScreenWeaponHelper()
        {
            ParamActionAttackMeleeFists = Animator.StringToHash("AttackMeleeFists");
            ParamActionAttackMeleeOneHand = Animator.StringToHash("AttackMeleeOneHand");
            ParamActionAttackMeleeTwoHands = Animator.StringToHash("AttackMeleeTwoHands");
            ParamActionAttackRangePistol = Animator.StringToHash("AttackPistol");
            ParamActionAttackRangeRifle = Animator.StringToHash("AttackRifle");
            ParamActionAttackRangeShotgun = Animator.StringToHash("AttackShotgun");
            ParamActionAttackRangeHarpoon = Animator.StringToHash("AttackRifle");
            ParamActionAttackRangeWinchester = Animator.StringToHash("AttackRangeWinchester");
            ParamActionAttackHeavy = Animator.StringToHash("AttackHeavy");
            ParamActionAttackMinigun = Animator.StringToHash("AttackMinigun");
            ParamActionAttackDualPistols = Animator.StringToHash("AttackRangeDual");
            ParamActionAttackBowStart = Animator.StringToHash("AttackBowStart");
            ParamActionAttackCrossbowStart = Animator.StringToHash("AttackCrossbow");
            AttackShotgunWithShield = Animator.StringToHash("AttackShotgunWithShield");
        }
    }
}
