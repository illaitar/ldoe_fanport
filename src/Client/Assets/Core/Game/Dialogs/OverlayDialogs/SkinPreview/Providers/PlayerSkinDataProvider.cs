// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.PlayerSkinDataProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Sync.Skins;
using Client.Models.References;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers
{
    public class PlayerSkinDataProvider
    {
        private readonly CharacterModel _characterModel;
        private readonly References _references;

        private static readonly Dictionary<string, string> _clientSkinGroupsToSyncGroups = new Dictionary<string, string>
        {
            { "pants", "underwear" }
        };

        // PORTED_RVA: 0x4f3099c
        public int Gender => (int)_characterModel.Stats["gender"].GetAmount();

        // PORTED_RVA: 0x4f30af4
        public int SkinColor => _characterModel.Stats.ContainsKey("skin_color") ? (int)_characterModel.Stats["skin_color"].GetAmount() : -1;

        // PORTED_RVA: 0x4f30cd4
        public int HaircutColor => _characterModel.Stats.ContainsKey("hair_color") ? (int)_characterModel.Stats["hair_color"].GetAmount() : -1;

        // PORTED_RVA: 0x4f30eb4
        public int Haircut => _characterModel.Stats.ContainsKey("hair") ? (int)_characterModel.Stats["hair"].GetAmount() : -1;

        // PORTED_RVA: 0x4f31094
        public int Beard => _characterModel.Stats.ContainsKey("beard") ? (int)_characterModel.Stats["beard"].GetAmount() : -1;

        // PORTED_RVA: 0x4f31274
        public PlayerSkinDataProvider(CharacterModel characterModel, References references)
        {
            _characterModel = characterModel;
            _references = references;
        }

        // PORTED_RVA: 0x4f312b8
        public string GetCurrentSingleSkinId(string clientSkinGroup)
        {
            var skin = _characterModel.Skins.GetCurrentSkinByCategory(clientSkinGroup);
            return skin != null ? skin.Description.Id : null;
        }

        // PORTED_RVA: 0x4f312f0
        public string GetCurrentSyncSkinId(string clientSkinGroup)
        {
            var singleSkinId = GetCurrentSingleSkinId(clientSkinGroup);
            if (string.IsNullOrEmpty(singleSkinId))
            {
                return null;
            }

            var syncGroupId = _clientSkinGroupsToSyncGroups.GetValueOrDefault(clientSkinGroup, clientSkinGroup);
            if (!_references.SyncCharacterSkinGroupViewDescriptions.TryGetValue(syncGroupId, out SyncCharacterSkinGroupViewDescription groupView))
            {
                return null;
            }

            var skin = groupView.TryGetSkinByReadableId(singleSkinId);
            return skin?.Id;
        }
    }
}
