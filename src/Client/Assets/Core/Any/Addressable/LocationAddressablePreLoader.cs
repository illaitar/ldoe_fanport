// PORTED_CLASS: Assets.Core.Any.Addressable.LocationAddressablePreLoader
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Extensions;
using UnityEngine;

namespace Assets.Core.Any.Addressable
{
    public class LocationAddressablePreLoader : IAddressableLoader
    {
        private readonly BundleLoader _bundleLoader;
        private readonly HashSet<string> _loadItems = new HashSet<string>();

        // PORTED_RVA: 0x534e950
        public LocationAddressablePreLoader(BundleLoader bundleLoader)
        {
            _bundleLoader = bundleLoader;
        }

        // PORTED_RVA: 0x534e9ec
        public void Add(string key)
        {
            _loadItems.Add(key);
        }

        // PORTED_RVA: 0x534ea44
        public void AddRange(IEnumerable<string> keys)
        {
            foreach (string key in keys)
            {
                _loadItems.Add(key);
            }
        }

        // PORTED_RVA: 0x534ed10
        public IEnumerator LoadAsync()
        {
            yield return _loadItems.Select(key => _bundleLoader.GetAsync<Object>(key, OnLoad)).ToList().WhenAll().WaitByRoutine();
        }

        // PORTED_RVA: 0x534eda4
        private void OnLoad(string key, Object loadedObject)
        {
        }

        // PORTED_RVA: 0x534eda8
        public void ReleaseAndUnload()
        {
            foreach (string key in _loadItems)
            {
                _bundleLoader.ReleaseAsset(key);
            }
            _loadItems.Clear();
        }
    }
}
