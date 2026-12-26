// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualStageContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualStageContainer : MonoBehaviour
    {
        [Space]
        public GameObject ExperienceRewardGo;
        public StateGameObject ExperienceBattlePassPlusState;
        public GameObject BattlePassRewardGo;
        [Space]
        public CustomText ExperienceAmountText;
        public CustomText BattlePassAmountText;
        [Space]
        public Image BattlePassAmountIcon;
        public Image ExperienceAmountIcon;
        [Space]
        public CustomText ThreatText;
        [Space]
        public Button GetRewardButton;
        [Space]
        public Button StartQuestButton;
        public StateGroup StartQuestButtonState;
        public CustomText StartQuestCostText;
        public Image StartQuestCurrencyIcon;
        [Space]
        public List<RitualInteractiveRewardController> ItemRewards;
        public List<RitualInteractiveThreatController> ItemThreats;
        [Space]
        public LabelNotifyController FullInventoryLabelNotifyController;

        // PORTED_RVA: 0x4f40d7c
        public void DrawReceivedPoints(GameManager manager, RitualDialogViewDescription viewDescription, IList<string> receivedRewards)
        {
            double experiencePointsAmount = 0.0;
            double battlePassPointsAmount = 0.0;
            for (int i = 0; i < receivedRewards.Count; i++)
            {
                RitualStageDescription stage = viewDescription.RitualStages[i];
                experiencePointsAmount += stage.ExperiencePointsRewardAmount.Generate(manager.Player, RitualDialogController.GetArgs(manager));
                battlePassPointsAmount += stage.BattlePassPointsRewardAmount.Generate(manager.Player, RitualDialogController.GetArgs(manager));
            }

            DrawPoints(experiencePointsAmount, battlePassPointsAmount);
        }

        // PORTED_RVA: 0x4f4109c
        public void DrawPoints(double experiencePointsAmount, double battlePassPointsAmount)
        {
            ExperienceRewardGo.SetSafeActive(experiencePointsAmount > 0.0);
            BattlePassRewardGo.SetSafeActive(battlePassPointsAmount > 0.0);
            ExperienceBattlePassPlusState.State = battlePassPointsAmount > 0.0 && experiencePointsAmount > 0.0 ? 1 : 0;
            ExperienceAmountText.SetText(string.Format("{0: 0}", experiencePointsAmount));
            BattlePassAmountText.SetText(string.Format("{0: 0}", battlePassPointsAmount));
        }

        // PORTED_RVA: 0x4f411d0
        public void SetupThreats(GameManager manager, RitualDialogViewDescription viewDescription, List<string> appliedThreats)
        {
            int i = 0;
            for (; i < appliedThreats.Count && i < ItemThreats.Count; i++)
            {
                ItemThreats[i].SetInteractable(true);
                ItemThreats[i].Init(manager, appliedThreats[i], viewDescription.RitualStages[i]);
                ItemThreats[i].SetIcon(manager, viewDescription.Threats[appliedThreats[i]].IconId);
                ItemThreats[i].SetItemSelected(i == appliedThreats.Count - 1);
            }

            for (; i < ItemThreats.Count; i++)
            {
                ItemThreats[i].SetEmptyItem();
                ItemThreats[i].SetInteractable(false);
            }
        }

        // PORTED_RVA: 0x4f41548
        public void SetupRewardItems(GameManager manager, RitualStageDescription stage, IEnumerable<string> items, bool isInteractable)
        {
            int i = 0;
            foreach (string itemId in items)
            {
                if (i >= ItemRewards.Count)
                {
                    break;
                }

                ItemRewards[i].Dispose();
                RitualRewardItemDescription itemDescr = stage.ItemRewards[itemId];
                DialogViewItemsHelper.SetViewForReward(manager, itemDescr.Reward.GetInfo(manager), itemId, ItemRewards[i]);
                ItemRewards[i].SetInteractable(isInteractable);
                i++;
            }

            for (; i < ItemRewards.Count; i++)
            {
                ItemRewards[i].gameObject.SetSafeActive(false);
                ItemRewards[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4f41a14
        public void SetupRewardItemsFromMultipleStages(GameManager manager, IList<RitualStageDescription> stages, IList<string> items, bool isInteractable)
        {
            int i = 0;
            foreach (string itemId in items)
            {
                if (i >= ItemRewards.Count || i >= stages.Count)
                {
                    break;
                }

                ItemRewards[i].Dispose();
                RitualRewardItemDescription itemDescr = stages[i].ItemRewards[itemId];
                DialogViewItemsHelper.SetViewForReward(manager, itemDescr.Reward.GetInfo(manager), itemId, ItemRewards[i]);
                ItemRewards[i].SetInteractable(isInteractable);
                i++;
            }

            for (; i < ItemRewards.Count; i++)
            {
                ItemRewards[i].gameObject.SetSafeActive(false);
                ItemRewards[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4f41fe8
        public void DisposeItems()
        {
            foreach (RitualInteractiveRewardController reward in ItemRewards)
            {
                reward.Dispose();
            }

            foreach (RitualInteractiveThreatController threat in ItemThreats)
            {
                threat.Dispose();
            }
        }

        // PORTED_RVA: 0x4f42220
        public RitualStageContainer()
        {
        }
    }
}
