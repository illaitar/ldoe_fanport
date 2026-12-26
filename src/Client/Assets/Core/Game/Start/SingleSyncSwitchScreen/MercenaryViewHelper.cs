// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryViewHelper
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Expeditions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public static class MercenaryViewHelper
    {
        // PORTED_RVA: 0x4822b98
        public static IdentifiedInstanceCache<MercenariesViewDataCacheKey, MercenariesViewDataCacheValue> GetCache()
        {
            return new IdentifiedInstanceCache<MercenariesViewDataCacheKey, MercenariesViewDataCacheValue>(MercenariesCacheDisposer);
        }

        // PORTED_RVA: 0x4822c50
        private static void MercenariesCacheDisposer(MercenariesViewDataCacheValue data)
        {
            if (data.Weapon != null)
            {
                data.Weapon.Dispose();
            }
            UnityEngine.Object.Destroy(data.Character);
        }

        // PORTED_RVA: 0x4822cf0
        public static CharacterSwitchScreenContainer CreateCharacterView(LoadManager loadManager, Transform characterPlacer, string characterPrefabId)
        {
            GameObject prefab = loadManager.GetLoader(LoaderType.Character).Get<GameObject>(characterPrefabId);
            GameObject go = UnityEngine.Object.Instantiate(prefab, characterPlacer, false);
            go.ChangeLayers(characterPlacer.gameObject.layer);
            return go.GetComponent<CharacterSwitchScreenContainer>();
        }

        // PORTED_RVA: 0x4822e0c
        public static void SetCharacterTransform(CharacterSwitchScreenContainer characterContainer, Transform characterPlacer)
        {
            Transform transform = characterContainer.transform;
            transform.SetParent(characterPlacer, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            characterContainer.gameObject.SetSafeActive(true);
        }
    }
}
