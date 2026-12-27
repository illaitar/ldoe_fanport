// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryFullStatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryFullStatController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatController statController;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::UnityEngine.UI.Button> _buttons;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryPerkInfoContainer> _perks;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText Name;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText Rarity;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText History;
        private global::Assets.Core.Manager.GameManager _gameManager;

        // PORTED_RVA: 0x52b6018
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            statController.Init(_gameManager);
        }

        // PORTED_RVA: 0x52b88e0
        public void UpdateView(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            var references = _gameManager.References;
            UpdateStats(mercenaryDescription, references);
            UpdatePerks(mercenaryDescription, references);
            UpdateDescription(mercenaryDescription, references);
        }

        // PORTED_RVA: 0x52bd6a0
        private void UpdateDescription(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription, global::Client.Models.References.References references)
        {
            Name.text = global::I2.Loc.LocalizationManager.GetTermTranslation(mercenaryDescription.Name);
            Rarity.text = global::I2.Loc.LocalizationManager.GetTermTranslation(mercenaryDescription.RarityTerm);
            History.text = global::I2.Loc.LocalizationManager.GetTermTranslation(mercenaryDescription.History);
        }

        // PORTED_RVA: 0x52bd4a0
        private void UpdatePerks(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription, global::Client.Models.References.References references)
        {
            foreach (var perk in _perks)
            {
                perk.Root.SetSafeActive(false);
            }
            for (int i = 0; i < mercenaryDescription.Perks.Count && i < _perks.Count; i++)
            {
                UpdatePerk(_perks[i], mercenaryDescription.Perks[i]);
            }
        }

        // PORTED_RVA: 0x52bd7cc
        private void UpdatePerk(global::Assets.Core.Game.Dialogs.Barracks.MercenaryPerkInfoContainer perkContainer, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryPerkDescription perkDescription)
        {
            perkContainer.Root.SetSafeActive(true);
            perkContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(perkDescription.Icon);
            perkContainer.CaptionTerm.text = global::I2.Loc.LocalizationManager.GetTermTranslation(perkDescription.Name);
            perkContainer.DescriptionTerm.text = global::I2.Loc.LocalizationManager.GetTermTranslation(perkDescription.Description);
            perkContainer.UnlockState.State = perkDescription.Requirement.Check(_gameManager.Player, _gameManager.EntityContext.Arguments) ? 1 : 0;
            perkContainer.UnlockText.text = string.Format(
                global::I2.Loc.LocalizationManager.GetTermTranslation(perkDescription.UnlockTerm),
                perkDescription.UnlockTermAmount.Generate(_gameManager.Player, _gameManager.EntityContext.Arguments));
            perkContainer.ActivePassiveTerm.text = global::I2.Loc.LocalizationManager.GetTermTranslation(perkDescription.ActivePassiveTypeTerm);
            perkContainer.CooldownActiveState.State = perkDescription.ShowCooldown ? 0 : 1;
            perkContainer.CooldownText.text = global::Utils.TextHelper.ParsTime(perkDescription.CooldownAmount.Generate(_gameManager.Player, _gameManager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x52bd040
        private void UpdateStats(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription, global::Client.Models.References.References references)
        {
            statController.Dispose();
            var avatar = references.Avatars[mercenaryDescription.AvatarId];
            var statViewDescriptions = _gameManager.References.NewMercenariesDescription.StatViewDescriptions;
            if (avatar == null || statViewDescriptions == null)
            {
                return;
            }
            foreach (var stat in avatar.Stats)
            {
                if (statViewDescriptions.TryGetValue(stat.Key, out var statViewDescription))
                {
                    double value = stat.Value.Generate(_gameManager.Player, _gameManager.EntityContext.Arguments);
                    statController.SetStat(statViewDescription, value);
                }
            }
        }

        // PORTED_RVA: 0x52b88cc
        public void Clear()
        {
            statController.Dispose();
        }

        // PORTED_RVA: 0x52ba438
        public void Dispose()
        {
            statController.Dispose();
        }

        public MercenaryFullStatController() { }
    }
}
