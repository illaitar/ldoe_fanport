// PORTED_CLASS: Assets.Core.Game.UI.State.StateLoadPrefabInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateLoadPrefabInfo : StateInfo<Transform>
    {
        [SerializeField]
        private AssetReferenceGameObject _prefabReference;

        [SerializeField]
        [HideInInspector]
        private GameObject _instance;

        private AsyncOperationHandle<GameObject> _handle;
        private SimpleCancellationToken _cancellationToken;

        // PORTED_RVA: 0x4801c7c
        public bool HasInstance => _instance != null;

        // PORTED_RVA: 0x4801cdc
        public override void Apply(Transform target)
        {
            if (_prefabReference == null || !_prefabReference.RuntimeKeyIsValid())
            {
                return;
            }

            if (Application.isPlaying)
            {
                LoadPrefabInRuntime(target);
            }
            else
            {
                LoadPrefabInEditor(target);
            }
        }

        // PORTED_RVA: 0x4801f04
        public override void Take(Transform target)
        {
        }

        // PORTED_RVA: 0x4801894
        public void Release()
        {
            if (_cancellationToken != null)
            {
                _cancellationToken.Cancel();
                _cancellationToken = null;
            }

            if (_instance != null)
            {
                if (Application.isPlaying)
                {
                    Addressables.ReleaseInstance(_instance);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(_instance);
                }

                _instance = null;
            }
            else if (_handle.IsValid())
            {
                Addressables.Release(_handle);
            }
        }

        // PORTED_RVA: 0x4801d80
        // PORTED_RVA: 0x4801f50
        private async void LoadPrefabInRuntime(Transform transform)
        {
            _cancellationToken = new SimpleCancellationToken();
            SimpleCancellationToken token = _cancellationToken;
            _handle = _prefabReference.InstantiateAsync(transform, false);
            await _handle.Task.ContinueInMainThread();
            if (_handle.IsValid())
            {
                if (!token.IsCancelled)
                {
                    if (_handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        _instance = _handle.Result;
                    }
                }
                else if (_handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Addressables.ReleaseInstance(_handle.Result);
                }
            }
        }

        // PORTED_RVA: 0x4801e44
        private void LoadPrefabInEditor(Transform transform)
        {
            _handle = _prefabReference.InstantiateAsync(transform, false);
            _instance = _handle.WaitForCompletion();
            _instance.hideFlags = HideFlags.None;
        }

        // PORTED_RVA: 0x4801f08
        public StateLoadPrefabInfo()
        {
        }
    }
}
