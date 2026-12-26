// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioDefenceStateViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public sealed class RadioDefenceStateViewDescription
    {
        // PORTED_RVA: 0x4ed4a64
        public string ProducerId { get; }

        // PORTED_RVA: 0x4ed4a6c
        public string LevelResourceId { get; }

        // PORTED_RVA: 0x4ed4a74
        public string LastLevelResourceId { get; }

        // PORTED_RVA: 0x4ed4a7c
        public string StartLevelResourceId { get; }

        // PORTED_RVA: 0x4ed4a84
        public string AttemptsResourceId { get; }

        // PORTED_RVA: 0x4ed4a8c
        public string AttemptsResetTimerId { get; }

        // PORTED_RVA: 0x4ed4a94
        public string RefillPriceActionId { get; }

        // PORTED_RVA: 0x4ed4a9c
        public string RefillConfirmContentViewId { get; }

        // PORTED_RVA: 0x4ed4aa4
        public string SelectDialogId { get; }

        // PORTED_RVA: 0x4ed4aac
        public string EnemiesKilledResourceId { get; }

        // PORTED_RVA: 0x4ed4ab4
        public string ProgressResourceId { get; }

        // PORTED_RVA: 0x4ed4abc
        public string VictoryHeaderTermId { get; }

        // PORTED_RVA: 0x4ed4ac4
        public string DefeatHeaderTermId { get; }

        // PORTED_RVA: 0x4ed4acc
        public string FirstCurrencyStackId { get; }

        // PORTED_RVA: 0x4ed4ad4
        public string SecondCurrencyStackId { get; }

        // PORTED_RVA: 0x4ed4adc
        public IReadOnlyList<RadioDefenceDifficultyDescription> Difficulties { get; }

        // PORTED_RVA: 0x4ed1fa4
        public RadioDefenceStateViewDescription(IDictionary<string, object> descrNode)
        {
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            LevelResourceId = descrNode.GetString("level_resource", string.Empty);
            LastLevelResourceId = descrNode.GetString("last_level_resource", string.Empty);
            StartLevelResourceId = descrNode.GetString("start_level_resource", string.Empty);
            AttemptsResourceId = descrNode.GetString("attempts_resource", string.Empty);
            AttemptsResetTimerId = descrNode.GetString("attempts_reset_timer", string.Empty);
            RefillPriceActionId = descrNode.GetString("refill_price_action", string.Empty);
            RefillConfirmContentViewId = descrNode.GetString("refill_confirm_content_view", string.Empty);
            SelectDialogId = descrNode.GetString("select_dialog_id", string.Empty);
            EnemiesKilledResourceId = descrNode.GetString("enemies_killed_resource", string.Empty);
            ProgressResourceId = descrNode.GetString("progress_resource", string.Empty);
            VictoryHeaderTermId = descrNode.GetString("victory_header_term", string.Empty);
            DefeatHeaderTermId = descrNode.GetString("defeat_header_term", string.Empty);
            FirstCurrencyStackId = descrNode.GetString("first_currency_stack_id", "halloween_2026_straw_doll");
            SecondCurrencyStackId = descrNode.GetString("second_currency_stack_id", "halloween_2026_pumpkin_locket");

            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("difficulties");
            List<RadioDefenceDifficultyDescription> list = new List<RadioDefenceDifficultyDescription>(nodeList.Count);
            for (int i = 0; i < nodeList.Count; i++)
            {
                list.Add(new RadioDefenceDifficultyDescription(i, nodeList[i]));
            }

            Difficulties = list;
        }
    }
}
