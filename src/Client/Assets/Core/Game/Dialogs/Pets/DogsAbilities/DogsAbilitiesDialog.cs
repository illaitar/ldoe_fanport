// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogsAbilitiesDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogsAbilitiesDialog : ModalDialogController
    {
        public ScrollRect Scroll;
        public List<DogPerksRankController> RankControllers;

        [SerializeField]
        private StateElementBase _showNextRankChanceState;

        [SerializeField]
        private CustomText _nextRankChanceText;

        private PetPerksViewDescription _description;
        private DogPerkRarityColorSetViewDescription _colorSetViewDescription;
        private DogRanksViewDescription _dogRanksDescription;
        private IPetInventoryStack _petStack;

        // PORTED_RVA: 0x4ef7a88
        protected override void OnInit()
        {
            _description = new PetPerksViewDescription(_manager.References.Dialogs["pet_perks"].Params);
            _dogRanksDescription = new DogRanksViewDescription(_manager.References.Dialogs["dog_ranks"].Params);
            _colorSetViewDescription = new DogPerkRarityColorSetViewDescription(_manager.References.Dialogs["pet_perk_rarity_color_sets"].Params);
        }

        // PORTED_RVA: 0x4ef7c4c
        protected override void OnShow()
        {
            base.OnShow();
            _petStack = GetParam<IPetInventoryStack>("dog_stack");
            DrawNextRankChance();
            DrawPerks();
            Scroll.verticalNormalizedPosition = 1f;
        }

        // PORTED_RVA: 0x4ef7cfc
        private void DrawNextRankChance()
        {
            if (!GetParam<bool>("show_next_rank_chance"))
            {
                _showNextRankChanceState.State = 0;
                return;
            }

            IAmount amount = _manager.References.Amounts[_dogRanksDescription.ShowChanceIncreaseRankStateId].Amount;
            _showNextRankChanceState.State = (int)amount.Generate(_manager.Player, _manager.EntityContext.Arguments);

            if (_dogRanksDescription.ChanceIncreaseRank.TryGetValue(_petStack.Rank.ToString(CultureInfo.InvariantCulture), out float chance))
            {
                _nextRankChanceText.text = string.Format("{0}%", Math.Round(chance * 100f, 2));
            }
        }

        // PORTED_RVA: 0x4ef8170
        private void DrawPerks()
        {
            int index = 0;
            foreach (DogRankViewDescription rankDescription in _dogRanksDescription.RanksDescriptions)
            {
                RankControllers[index].Init(_colorSetViewDescription, _description, rankDescription, _manager, _petStack, false);
                index++;
            }
        }

        // PORTED_RVA: 0x4ef8304
        protected override void OnNativeReturn()
        {
            CallCancel();
        }

        // PORTED_RVA: 0x4ef8308
        private void CallCancel()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!IsAnimate)
            {
                CallBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4ef8370
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ef8404
        public DogsAbilitiesDialog()
        {
        }
    }
}
