// PORTED_CLASS: Assets.Core.Manager.Audio.AudioLoader
using System;
using Assets.Core.Any.Addressable;
using Assets.Core.Models.Audio;
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class AudioLoader
    {
        private readonly AudioView _viewDescription;
        private readonly BundleLoader _bundleLoader;
        private bool _disposed;

        // PORTED_RVA: 0x58bcebc
        public event Action<AudioClip, string> Loaded;

        // PORTED_RVA: 0x58bd01c
        public AudioLoader(AudioView viewDescription, BundleLoader bundleLoader)
        {
            _viewDescription = viewDescription;
            _bundleLoader = bundleLoader;
        }

        // PORTED_RVA: 0x58bd060
        public void LoadClip(bool immediate)
        {
            if (immediate || _bundleLoader.IsLoaded(_viewDescription.PathAddressables))
            {
                LoadSync();
            }
            else
            {
                LoadAsync();
            }
        }

        // PORTED_RVA: 0x58bd150
        private void LoadSync()
        {
            AudioClip clip = _bundleLoader.Get<AudioClip>(_viewDescription.PathAddressables);
            CallLoaded(clip);
        }

        // PORTED_RVA: 0x58bd0a8
        private async void LoadAsync()
        {
            AudioClip clip = await _bundleLoader.GetAsync<AudioClip>(_viewDescription.PathAddressables);
            if (!_disposed)
            {
                CallLoaded(clip);
            }
            else if (_viewDescription.DynamicReleaseAsset)
            {
                _bundleLoader.ReleaseAsset(_viewDescription.PathAddressables);
            }
        }

        // PORTED_RVA: 0x58bd1b8
        private void CallLoaded(AudioClip clip)
        {
            Loaded?.Invoke(clip, _viewDescription.Id);
        }

        // PORTED_RVA: 0x58bd1e8
        public void Dispose()
        {
            _disposed = true;
            if (_viewDescription.DynamicReleaseAsset)
            {
                _bundleLoader.ReleaseAsset(_viewDescription.PathAddressables);
            }
        }
    }
}
