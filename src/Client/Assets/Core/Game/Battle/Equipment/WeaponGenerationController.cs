// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;

namespace Assets.Core.Game.Battle.Equipment
{
    public class WeaponGenerationController : global::UnityEngine.MonoBehaviour
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset> _cache = new global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset>();
        private readonly global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> _combineInstances = new global::System.Collections.Generic.List<global::UnityEngine.CombineInstance>();
        private readonly global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> _boneWeights = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
        private readonly global::Assets.Core.Any.Addressable.BundleLoader _loader = new global::Assets.Core.Any.Addressable.BundleLoader(string.Empty);
        private global::Assets.Core.Any.SimpleCancellationToken _cancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();

        // PORTED_RVA: 0x4ab0170
        // PORTED_RVA: 0x4ab0178
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationContainerSO GenerationContainer { get; private set; }

        // PORTED_RVA: 0x4ab0180
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _cancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            _manager = manager;
            GenerationContainer = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.WeaponParts)
                .Get<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationContainerSO>("asset_WeaponGeneratorContainer");
            if (!global::Assets.Core.Manager.SystemRequirementHelper.LowMemory() &&
                global::Assets.Core.Manager.SystemRequirementHelper.CanCache(_manager.References))
            {
                CreateCache();
            }
        }

        // PORTED_RVA: 0x4ab04f8
        private global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset GetWeaponGenerationData(string weaponId)
        {
            if (_cache.TryGetValue(weaponId, out var cached))
            {
                return cached;
            }

            return _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.WeaponParts)
                .Get<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset>("asset_" + weaponId);
        }

        // PORTED_RVA: 0x4ab05e0
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset> GetWeaponGenerationDataAsync(string weaponId)
        {
            if (_cache.TryGetValue(weaponId, out var cached))
            {
                return cached;
            }

            return await _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.WeaponParts)
                .GetAsync<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset>("asset_" + weaponId);
        }

        // PORTED_RVA: 0x4ab02a8
        private void CreateCache()
        {
            foreach (string weaponId in GenerationContainer.WeaponsCache)
            {
                if (_cache.ContainsKey(weaponId))
                {
                    continue;
                }

                var loader = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.WeaponParts);
                _cache[weaponId] = loader.Get<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset>("asset_" + weaponId);
            }
        }

        // PORTED_RVA: 0x4ab06c8
        private bool IsCached(string weaponId)
        {
            return _cache.ContainsKey(weaponId);
        }

        // PORTED_RVA: 0x4aaf87c
        public void GenerateWeapon(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, bool createSfx = true)
        {
            var uniqueViews = GetUniqueViews(views);
            if (uniqueViews.Count == 0)
            {
                return;
            }

            var weapon = GetWeaponGenerationData(data.WeaponId);
            var viewsToBind = GetViewsToBind(uniqueViews, data);
            if (global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.TryAcquire(data, viewsToBind.Count, out var meshData))
            {
                BindViews(viewsToBind, data);
                ApplyWeaponAsset(views, data, meshData.Item1, meshData.Item2, createSfx, weapon);
                return;
            }

            InternalGenerateWeapon(views, data, createSfx, weapon, viewsToBind.Count > 0 ? viewsToBind : uniqueViews);
        }

        // PORTED_RVA: 0x4ab1688
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> GenerateWeaponAsync(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, bool createSfx = true)
        {
            var uniqueViews = GetUniqueViews(views);
            if (uniqueViews.Count == 0)
            {
                return global::Models.Unit.Unit.unit;
            }

            var viewsToBind = GetViewsToBind(uniqueViews, data);
            if (IsCached(data.WeaponId))
            {
                if (global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.TryAcquire(data, viewsToBind.Count, out var cachedMeshData))
                {
                    var weapon = GetWeaponGenerationData(data.WeaponId);
                    BindViews(viewsToBind, data);
                    ApplyWeaponAsset(views, data, cachedMeshData.Item1, cachedMeshData.Item2, createSfx, weapon);
                    return global::Models.Unit.Unit.unit;
                }

                var weapon2 = GetWeaponGenerationData(data.WeaponId);
                InternalGenerateWeapon(views, data, createSfx, weapon2, viewsToBind.Count > 0 ? viewsToBind : uniqueViews);
                return global::Models.Unit.Unit.unit;
            }

            var asyncWeapon = await GetWeaponGenerationDataAsync(data.WeaponId);
            if (_cancellationToken.IsCancelled)
            {
                return global::Models.Unit.Unit.unit;
            }

            if (global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.TryAcquire(data, viewsToBind.Count, out var meshData))
            {
                BindViews(viewsToBind, data);
                ApplyWeaponAsset(views, data, meshData.Item1, meshData.Item2, createSfx, asyncWeapon);
                return global::Models.Unit.Unit.unit;
            }

            InternalGenerateWeapon(views, data, createSfx, asyncWeapon, viewsToBind.Count > 0 ? viewsToBind : uniqueViews);
            return global::Models.Unit.Unit.unit;
        }

        // PORTED_RVA: 0x4ab1474
        private void InternalGenerateWeapon(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, bool createSfx, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset weapon, global::System.Collections.Generic.IReadOnlyCollection<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView> viewsToBind)
        {
            if (weapon == null)
            {
                return;
            }

            var combined = CombineMesh(views, data, weapon);
            var stored = global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.StoreGenerated(data, (combined.Item1, combined.Item2), viewsToBind.Count);
            BindViews(viewsToBind, data);
            ApplyWeaponAsset(views, data, stored.Item1, stored.Item2, createSfx, weapon);
        }

        // PORTED_RVA: 0x4ab11ec
        private void ApplyWeaponAsset(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, global::UnityEngine.Mesh mainMesh, global::UnityEngine.Mesh secondMesh, bool createSfx, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset weapon)
        {
            foreach (var pair in views)
            {
                if (weapon.IsSkinnedMeshRenderer)
                {
                    pair.Key.SkinnedMeshRenderer.sharedMesh = mainMesh;
                }
                else
                {
                    pair.Key.MeshFilter.sharedMesh = mainMesh;
                }

                if (pair.Key.SecondWeaponMeshFilter != null)
                {
                    pair.Key.SecondWeaponMeshFilter.sharedMesh = secondMesh;
                }
            }

            SetMaterial(views, data);
            if (createSfx)
            {
                CreateSfxs(views, data, weapon);
            }
        }

        // PORTED_RVA: 0x4ab17ac
        private global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.Mesh> CombineMesh(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset weapon)
        {
            global::UnityEngine.Mesh mainMesh = null;
            global::UnityEngine.Mesh secondMesh = null;

            if (weapon.IsSkinnedMeshRenderer)
            {
                _combineInstances.Clear();
                _boneWeights.Clear();
                global::UnityEngine.Mesh meshForBindposes = null;
                AssertAndLogWeapon(weapon);
                foreach (var module in weapon.DefaultModules)
                {
                    AssertAndLogWeaponGenerationModule(module);
                    PrepareCombineInstance(_combineInstances, _boneWeights, ref meshForBindposes, module.Mesh);
                }

                foreach (string slotId in data.Modules.Keys)
                {
                    if (!data.Modules[slotId].Equals("null") && weapon.TryGetSlot(slotId, out var slot))
                    {
                        var module = slot.GetModule(data.Modules[slotId]);
                        if (slot.SecondWeapon)
                        {
                            secondMesh = module.Mesh;
                        }
                        else
                        {
                            PrepareCombineInstance(_combineInstances, _boneWeights, ref meshForBindposes, module.Mesh);
                        }
                    }
                }

                if (meshForBindposes != null)
                {
                    mainMesh = new global::UnityEngine.Mesh();
                    mainMesh.CombineMeshes(_combineInstances.ToArray(), true, false);
                    mainMesh.boneWeights = _boneWeights.ToArray();
                    mainMesh.bindposes = meshForBindposes.bindposes;
                    mainMesh.RecalculateBounds();
                    foreach (var pair in views)
                    {
                        pair.Key.SkinnedMeshRenderer.sharedMesh = mainMesh;
                    }
                }
            }
            else
            {
                _combineInstances.Clear();
                AssertAndLogWeapon(weapon);
                foreach (var module in weapon.DefaultModules)
                {
                    AssertAndLogWeaponGenerationModule(module);
                    PrepareCombineInstance(_combineInstances, module.Mesh);
                }

                foreach (string slotId in data.Modules.Keys)
                {
                    if (data.Modules[slotId] != "null" && weapon.TryGetSlot(slotId, out var slot))
                    {
                        var module = slot.GetModule(data.Modules[slotId]);
                        if (slot.SecondWeapon)
                        {
                            secondMesh = module.Mesh;
                        }
                        else
                        {
                            PrepareCombineInstance(_combineInstances, module.Mesh);
                        }
                    }
                }

                mainMesh = new global::UnityEngine.Mesh();
                mainMesh.CombineMeshes(_combineInstances.ToArray(), true, false);
                mainMesh.RecalculateBounds();
                foreach (var pair in views)
                {
                    pair.Key.MeshFilter.sharedMesh = mainMesh;
                }
            }

            foreach (var pair in views)
            {
                if (pair.Key.SecondWeaponMeshFilter != null)
                {
                    pair.Key.SecondWeaponMeshFilter.sharedMesh = secondMesh;
                }
            }

            return (mainMesh, secondMesh);
        }

        // PORTED_RVA: 0x4ab0720
        private static global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView> GetUniqueViews(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView>();
            var seen = new global::System.Collections.Generic.HashSet<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView>();
            foreach (var pair in views)
            {
                if (pair.Key != null && seen.Add(pair.Key))
                {
                    result.Add(pair.Key);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4ab0b44
        private static global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView> GetViewsToBind(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView>();
            foreach (var view in views)
            {
                if (!global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.IsBoundTo(view, data))
                {
                    result.Add(view);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4ab0f00
        private static void BindViews(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data)
        {
            foreach (var view in views)
            {
                global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.BindView(view, data);
            }
        }

        // PORTED_RVA: 0x4ab3434
        private void AssertAndLogWeapon(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset weapon)
        {
            if (weapon.DefaultModules == null)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogWeaponGenerationControllerMessage(
                    string.Format("CombineMesh - weapon default modules were null. Stacktrace - {0}", new global::System.Diagnostics.StackTrace()));
            }
        }

        // PORTED_RVA: 0x4ab34fc
        private void AssertAndLogWeaponGenerationModule(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule weaponGenerationModule)
        {
            if (weaponGenerationModule == null)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogWeaponGenerationControllerMessage(
                    string.Format("CombineMesh - weapon generation module was null. Stacktrace - {0}", new global::System.Diagnostics.StackTrace()));
            }
        }

        // PORTED_RVA: 0x4ab35b8
        private void PrepareCombineInstance(global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> combineInstances, global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> boneWeights, ref global::UnityEngine.Mesh meshForBindposes, global::UnityEngine.Mesh mesh)
        {
            if (mesh == null)
            {
                return;
            }

            if (meshForBindposes == null)
            {
                meshForBindposes = mesh;
            }

            global::UnityEngine.CombineInstance item = default;
            item.mesh = mesh;
            combineInstances.Add(item);

            global::UnityEngine.BoneWeight[] meshBoneWeights = mesh.boneWeights;
            if (meshBoneWeights == null)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogWeaponGenerationControllerMessage(
                    string.Format("PrepareCombineInstance[List, List, ref Mesh, Mesh] - boneweights was null. Stacktrace - {0}", new global::System.Diagnostics.StackTrace()));
            }

            foreach (var boneWeight in meshBoneWeights)
            {
                boneWeights.Add(boneWeight);
            }
        }

        // PORTED_RVA: 0x4ab3a5c
        private void PrepareCombineInstance(global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> combineInstances, global::UnityEngine.Mesh mesh)
        {
            if (mesh == null)
            {
                return;
            }

            if (transform == null)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogWeaponGenerationControllerMessage(
                    string.Format("PrepareCombineInstance[List, Mesh] - transform was null. Stacktrace - {0}", new global::System.Diagnostics.StackTrace()));
            }

            global::UnityEngine.CombineInstance item = default;
            item.mesh = mesh;
            item.transform = transform.localToWorldMatrix;
            combineInstances.Add(item);
        }

        // PORTED_RVA: 0x4ab2834
        private void SetMaterial(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data)
        {
            if (data.MaterialId == string.Empty)
            {
                return;
            }

            var material = _loader.Get<global::UnityEngine.Material>(data.MaterialId);
            foreach (var view in views.Select(view => view.Key))
            {
                view.WeaponContainer.SetMaterial(material);
            }
        }

        // PORTED_RVA: 0x4ab2c14
        private void CreateSfxs(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData data, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset weapon)
        {
            foreach (var pair in views)
            {
                foreach (var sfxInstance in pair.Key.SfxInstances)
                {
                    pair.Key.WeaponContainer.RemoveDestroySFX(sfxInstance);
                }

                pair.Key.SfxInstances.Clear();
            }

            foreach (var module in weapon.DefaultModules)
            {
                CreateSfx(views, module);
            }

            foreach (string slotId in data.Modules.Keys)
            {
                if (data.Modules[slotId] != "null" && weapon.TryGetSlot(slotId, out var slot))
                {
                    CreateSfx(views, slot.GetModule(data.Modules[slotId]));
                }
            }
        }

        // PORTED_RVA: 0x4ab3ca4
        private void CreateSfx(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>> views, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule module)
        {
            foreach (var sfx in module.ModulesSfxs)
            {
                foreach (var pair in views)
                {
                    if (!pair.Value)
                    {
                        continue;
                    }

                    var instance = global::UnityEngine.Object.Instantiate(sfx.Object, pair.Key.SfxContainer);
                    var instanceTransform = instance.transform;
                    instanceTransform.localPosition = sfx.Position;
                    instanceTransform.localRotation = global::UnityEngine.Quaternion.Euler(sfx.Rotation);

                    switch (sfx.Type)
                    {
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.AttackSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponAttackSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.StartAttackSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponStartAttackSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.SpellSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponSpellSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.BulletShellSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponBulletShellSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.HitSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponHitSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.BreakSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            if (pair.Key.WeaponContainer != null)
                            {
                                pair.Key.WeaponContainer.WeaponBreakSfx = sfxController;
                            }

                            if (pair.Key.ToolContainer != null)
                            {
                                pair.Key.ToolContainer.ToolBreakSfx = sfxController;
                            }

                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.TrailSfx:
                        {
                            pair.Key.WeaponContainer.WeaponTrail = instance.GetComponent<global::Assets.Core.Any.XWeaponTrail.WeaponTrail>();
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.LightSfx:
                        {
                            pair.Key.WeaponContainer.AddEffect(instance);
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.WorkSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.ToolContainer.ToolWorkSfx = sfxController;
                            break;
                        }
                        case global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType.PerkSfx:
                        {
                            var sfxController = instance.GetComponent<global::Assets.Core.Any.SfxController>();
                            sfxController.Awake();
                            pair.Key.WeaponContainer.WeaponPerkSfx = sfxController;
                            break;
                        }
                    }

                    pair.Key.SfxInstances.Add(instance);
                }
            }
        }

        // PORTED_RVA: 0x4ab450c
        public void Dispose()
        {
            global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.ClearAll();
            _cancellationToken.Cancel();
            _loader.ReleaseAll();
        }

        // PORTED_RVA: 0x4ab4580
        public WeaponGenerationController()
        {
        }
    }
}
