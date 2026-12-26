// PORTED_CLASS: Assets.Core.Models.Characters.Skins.SyncSkinsNotifyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Sync.Skins;
using Assets.Core.Models.Users;
using LdoeClient.Models.Skins;

namespace Assets.Core.Models.Characters.Skins
{
    public class SyncSkinsNotifyController
    {
        private readonly Descriptions<SyncSkinGroupDescription> _skinGroupDescriptions;
        private readonly Descriptions<SyncCharacterSkinGroupViewDescription> _viewDescriptions;
        private readonly Player _player;
        private readonly List<NewSyncCharacterSkinNotifyController> _controllers = new List<NewSyncCharacterSkinNotifyController>();
        private readonly ISkinsModel _skinsModel;

        // PORTED_RVA: 0x5e53800
        // PORTED_RVA: 0x5e538b0
        public event Action<string, ISkinModel, SyncCharacterSkinViewDescription> SkinUnlocked;

        // PORTED_RVA: 0x5e53960
        public SyncSkinsNotifyController(GameManager manager)
        {
            _skinGroupDescriptions = manager.References.SyncSkinGroupDescriptions;
            _viewDescriptions = manager.References.SyncCharacterSkinGroupViewDescriptions;
            _player = manager.Player;
            _skinsModel = manager.SyncGameManager.Models.UserModel.SkinsModel;
        }

        // PORTED_RVA: 0x5e53b60
        public void Init()
        {
            FillGroups(_skinsModel.GetBackpackSkinGroupModel());
            FillGroups(_skinsModel.GetUnderwearSkinGroupModel());
            FillGroups(_skinsModel.GetBikeSkinGroupModel());
        }

        // PORTED_RVA: 0x5e53cf0
        private void FillGroups(ISkinGroupModel skinGroup)
        {
            string groupId = skinGroup.Description.Id;
            if (!_skinGroupDescriptions.TryGetValue(groupId, out SyncSkinGroupDescription groupDescription) ||
                !_viewDescriptions.TryGetValue(groupId, out SyncCharacterSkinGroupViewDescription groupViewDescription))
            {
                return;
            }

            foreach (ISkinModel skinModel in skinGroup.Skins)
            {
                string skinId = skinModel.Description.Id;
                SyncSkinDescription skinDescription = groupDescription.TryGetSkin(skinId);
                SyncCharacterSkinViewDescription viewDescription = groupViewDescription.TryGetSkin(skinId);
                if (skinDescription == null || viewDescription == null)
                {
                    continue;
                }

                NewSyncCharacterSkinNotifyController controller = new NewSyncCharacterSkinNotifyController(skinModel, skinDescription, viewDescription, _player, groupViewDescription.NotifyHeader);
                controller.Init();
                controller.SkinUnlocked += OnSkinUnlocked;
                _controllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x5e544a8
        private void OnSkinUnlocked(string header, ISkinModel skinModel, SyncCharacterSkinViewDescription viewDescription)
        {
            SkinUnlocked?.Invoke(header, skinModel, viewDescription);
        }

        // PORTED_RVA: 0x5e544c4
        public void Dispose()
        {
            foreach (NewSyncCharacterSkinNotifyController controller in _controllers)
            {
                controller.SkinUnlocked -= OnSkinUnlocked;
                controller.Dispose();
            }

            _controllers.Clear();
        }
    }
}
