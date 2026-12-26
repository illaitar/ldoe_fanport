// PORTED_CLASS: Assets.Core.Models.Characters.Skins.NewSyncCharacterSkinNotifyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Sync.Skins;
using Assets.Core.Models.Users;
using Assets.Core.Sync.Controllers.Skins;
using LdoeClient.Models.Skins;

namespace Assets.Core.Models.Characters.Skins
{
    public class NewSyncCharacterSkinNotifyController
    {
        private readonly ISkinModel _skinModel;
        private readonly SyncCharacterSkinViewDescription _viewDescription;
        private readonly string _notifyHeader;
        private readonly SyncSkinRequirementController _requirementController;

        // PORTED_RVA: 0x5e53244
        // PORTED_RVA: 0x5e532f4
        public event Action<string, ISkinModel, SyncCharacterSkinViewDescription> SkinUnlocked;

        // PORTED_RVA: 0x5e533a4
        public NewSyncCharacterSkinNotifyController(ISkinModel skinModel, SyncSkinDescription skinDescription, SyncCharacterSkinViewDescription viewDescription, Player player, string notifyHeader)
        {
            _skinModel = skinModel;
            _viewDescription = viewDescription;
            _notifyHeader = notifyHeader;
            _requirementController = new SyncSkinRequirementController(skinDescription, player);
        }

        // PORTED_RVA: 0x5e53474
        public void Init()
        {
            _requirementController.Activate();
            _requirementController.Completed += OnRequirementCompleted;
            _skinModel.UnlockChanged += OnUnlockChanged;
        }

        // PORTED_RVA: 0x5e535c0
        private void OnRequirementCompleted()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x5e536ac
        private void OnUnlockChanged()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x5e535c4
        private void UpdateNotify()
        {
            if (_skinModel.IsUnlocked && _requirementController.Check())
            {
                SkinUnlocked?.Invoke(_notifyHeader, _skinModel, _viewDescription);
            }
        }

        // PORTED_RVA: 0x5e536b0
        public void Dispose()
        {
            _requirementController.Deactivate();
            _requirementController.Completed -= OnRequirementCompleted;
            _skinModel.UnlockChanged -= OnUnlockChanged;
        }
    }
}
