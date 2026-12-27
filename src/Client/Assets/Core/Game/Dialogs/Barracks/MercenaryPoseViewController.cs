// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryPoseViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryPoseViewController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::UnityEngine.Transform _characterPlacer;
        private readonly global::Assets.Core.Any.IdentifiedInstanceCache<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey, global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue> _identifiedInstanceCache;
        private global::Assets.Core.Game.Start.SingleSyncSwitchScreen.CharacterSwitchScreenContainer _characterContainer;
        private global::Assets.Core.Game.Battle.Equipment.WeaponContainer _weaponContainer;
        private global::Assets.Core.Game.Battle.Equipment.EquipmentController _weaponPlacer;
        private string _previewPrefabId;
        private string _weaponStackId;

        // PORTED_RVA: 0x52b5eac
        public MercenaryPoseViewController(global::Assets.Core.Manager.GameManager manager, global::UnityEngine.Transform characterPlacer, global::Assets.Core.Any.IdentifiedInstanceCache<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey, global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue> identifiedInstanceCache)
        {
            _manager = manager;
            _characterPlacer = characterPlacer;
            _identifiedInstanceCache = identifiedInstanceCache;
        }

        // PORTED_RVA: 0x52bc5f0
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x52b8e60
        public void PlaceCharacter(global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Mercenaries.Mercenary.IMercenary> selectedMercenary, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryViewDescription)
        {
            var preview = selectedMercenary.IsRight
                ? mercenaryViewDescription.GetCurrentPreview(selectedMercenary.AsRight)
                : mercenaryViewDescription.Previews[0];
            PlaceCharacter(preview);
        }

        // PORTED_RVA: 0x52bc5f4
        public void PlaceCharacter(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesPreviewDescription preview)
        {
            if (preview.PreviewPrefab == _previewPrefabId && preview.PreviewWeaponStack == _weaponStackId)
            {
                return;
            }
            Release();
            var weaponStack = global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryWeaponViewHelper.CreateWeaponInventoryStack(_manager, preview.PreviewWeaponStack, preview.WeaponSlots);
            var key = new global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey(preview.PreviewPrefab, weaponStack.Id);
            var cached = _identifiedInstanceCache.Get(key);
            var characterContainer = GetCharacterContainer(cached, preview.PreviewPrefab);
            var weaponPlacer = GetWeaponPlacer(cached, preview, weaponStack, characterContainer);
            global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryViewHelper.SetCharacterTransform(characterContainer, _characterPlacer);
            global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryWeaponViewHelper.UpdatePose(characterContainer.Animator, weaponPlacer);
            _previewPrefabId = preview.PreviewPrefab;
            _weaponStackId = weaponStack.Id;
            _characterContainer = characterContainer;
            _weaponPlacer = weaponPlacer;
        }

        // PORTED_RVA: 0x52bc780
        private global::Assets.Core.Game.Start.SingleSyncSwitchScreen.CharacterSwitchScreenContainer GetCharacterContainer(global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue data, string characterId)
        {
            return data != null
                ? data.Character
                : global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryViewHelper.CreateCharacterView(_manager.LoadManager, _characterPlacer, characterId);
        }

        // PORTED_RVA: 0x52bc7b0
        private global::Assets.Core.Game.Battle.Equipment.EquipmentController GetWeaponPlacer(global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue data, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesPreviewDescription preview, global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack, global::Assets.Core.Game.Start.SingleSyncSwitchScreen.CharacterSwitchScreenContainer characterContainer)
        {
            return data != null
                ? data.Weapon
                : global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryWeaponViewHelper.CreateWeapon(_manager, weaponStack, characterContainer, preview);
        }

        // PORTED_RVA: 0x52b8d7c
        public void Release()
        {
            if (_characterContainer == null)
            {
                return;
            }
            ReleaseCharacter(_previewPrefabId, _weaponStackId, _characterContainer, _weaponPlacer);
            _previewPrefabId = null;
            _weaponStackId = null;
            _characterContainer = null;
            _weaponPlacer = null;
        }

        // PORTED_RVA: 0x52bc7d8
        private void ReleaseCharacter(string characterId, string weaponStackId, global::Assets.Core.Game.Start.SingleSyncSwitchScreen.CharacterSwitchScreenContainer character, global::Assets.Core.Game.Battle.Equipment.EquipmentController weapon)
        {
            character.gameObject.SetSafeActive(false);
            var key = new global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey(characterId, weaponStackId);
            var value = new global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue(character, weapon);
            _identifiedInstanceCache.Release(key, value);
        }

        // PORTED_RVA: 0x52bc8c4
        protected override void OnDeactivate()
        {
            Release();
        }
    }
}
