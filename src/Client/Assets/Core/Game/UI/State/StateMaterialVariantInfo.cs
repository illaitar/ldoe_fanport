// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialVariantInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Client.Game.Visual;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Pool;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateMaterialVariantInfo : StateInfo<StateMaterialVariant>
    {
        [SerializeField]
        [HideInInspector]
        private List<Material> _activeVariants = new List<Material>();

        private Material _loadedAddonMaterial;
        private AsyncOperationHandle<Material> _loadHandle;
        private bool _isLoading;
        private SimpleCancellationToken _cancellationToken;
        private List<Material> _pendingRelease;

        [field: SerializeField]
        public AssetReferenceT<Material> AddonMaterialReference { get; private set; }

        // PORTED_RVA: 0x4803a08
        public List<Material> ActiveVariants => _activeVariants;

        // PORTED_RVA: 0x4803830
        public bool IsBaseState => AddonMaterialReference == null || !AddonMaterialReference.RuntimeKeyIsValid();

        // PORTED_RVA: 0x4803a10
        private bool HasAddonMaterialReference => AddonMaterialReference != null && AddonMaterialReference.RuntimeKeyIsValid();

        // PORTED_RVA: 0x4803a2c
        public override void Apply(StateMaterialVariant target)
        {
            if (_loadedAddonMaterial != null)
            {
                ApplyWithAddon(target, _loadedAddonMaterial);
                return;
            }

            if (HasAddonMaterialReference)
            {
                if (_isLoading)
                {
                    return;
                }

                if (Application.isPlaying)
                {
                    LoadMaterialInRuntime(target);
                }
                else
                {
                    LoadMaterialInEditor(target);
                }

                return;
            }

            ApplyWithAddon(target, null);
        }

        // PORTED_RVA: 0x4804210
        // PORTED_RVA: 0x480467c
        private async void LoadMaterialInRuntime(StateMaterialVariant target)
        {
            _isLoading = true;
            _cancellationToken = new SimpleCancellationToken();
            SimpleCancellationToken token = _cancellationToken;
            AsyncOperationHandle<Material> handle = AddonMaterialReference.LoadAssetAsync<Material>();
            await handle.Task.ContinueInMainThread();
            _isLoading = false;
            if (handle.IsValid())
            {
                if (!token.IsCancelled && handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _loadHandle = handle;
                    _loadedAddonMaterial = handle.Result;
                    ApplyWithAddon(target, handle.Result);
                }
                else
                {
                    Addressables.Release(handle);
                }
            }
        }

        // PORTED_RVA: 0x48042d4
        private void LoadMaterialInEditor(StateMaterialVariant target)
        {
            _isLoading = true;
            AsyncOperationHandle<Material> handle = AddonMaterialReference.LoadAssetAsync<Material>();
            Material result = handle.WaitForCompletion();
            _isLoading = false;
            _loadHandle = handle;
            _loadedAddonMaterial = result;
            ApplyWithAddon(target, result);
        }

        // PORTED_RVA: 0x4802ca0
        public void CancelPendingLoad()
        {
            if (_cancellationToken != null)
            {
                _cancellationToken.Cancel();
            }
        }

        // PORTED_RVA: 0x4803b50
        private void ApplyWithAddon(StateMaterialVariant target, Material addonMaterial)
        {
            bool isNullAddon = addonMaterial == null;
            List<Material> sharedMaterials = CollectionPool<List<Material>, Material>.Get();
            try
            {
                foreach (Renderer renderer in target.Renderers)
                {
                    if (renderer == null)
                    {
                        continue;
                    }

                    renderer.GetSharedMaterials(sharedMaterials);
                    bool modified = false;
                    for (int i = 0; i < sharedMaterials.Count; i++)
                    {
                        Material mat = sharedMaterials[i];
                        if (mat == null)
                        {
                            continue;
                        }

                        if (!isNullAddon && mat.shader != addonMaterial.shader)
                        {
                            continue;
                        }

                        if (!MaterialVariantStorage.TryGetOriginalMaterialFromModifiedMaterial(mat, out Material original))
                        {
                            original = mat;
                        }

                        Material nextMat = original;
                        if (!isNullAddon)
                        {
                            nextMat = MaterialVariantStorage.GetOrCreateVariantMaterial(original, addonMaterial, target.OverrideTintColor);
                            _activeVariants.Add(nextMat);
                        }

                        if (mat != nextMat)
                        {
                            sharedMaterials[i] = nextMat;
                            modified = true;
                        }
                    }

                    if (modified)
                    {
                        renderer.SetSharedMaterials(sharedMaterials);
                    }
                }
            }
            finally
            {
                CollectionPool<List<Material>, Material>.Release(sharedMaterials);
            }

            ReleasePendingVariants();
        }

        // PORTED_RVA: 0x4802cb4
        public void AddPendingRelease(List<Material> variants)
        {
            if (variants.Count == 0)
            {
                return;
            }

            if (_pendingRelease == null)
            {
                _pendingRelease = new List<Material>();
            }

            _pendingRelease.AddRange(variants);
        }

        // PORTED_RVA: 0x48043e4
        private void ReleasePendingVariants()
        {
            if (_pendingRelease == null || _pendingRelease.Count == 0)
            {
                return;
            }

            foreach (Material material in _pendingRelease)
            {
                MaterialVariantStorage.ReleaseMaterial(material);
            }

            _pendingRelease.Clear();
        }

        // PORTED_RVA: 0x480458c
        public override void Take(StateMaterialVariant target)
        {
        }

        // PORTED_RVA: 0x4803100
        public void ReleaseLoadedAddon()
        {
            if (_cancellationToken != null)
            {
                _cancellationToken.Cancel();
            }

            if (_loadHandle.IsValid())
            {
                Addressables.Release(_loadHandle);
            }

            ReleasePendingVariants();
            _loadedAddonMaterial = null;
        }

        // PORTED_RVA: 0x4804590
        private void LogError(string message)
        {
            Debug.LogWarning(message);
        }

        // PORTED_RVA: 0x48045e0
        public StateMaterialVariantInfo()
        {
        }
    }
}
