// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.RaidResultController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using I2.Loc;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids
{
    public class RaidResultController : ControllerBase
    {
        public RaidResultContainer Container;
        private GameManager _manager;
        private string _countMoreText;
        private string _winRaidResultText;

        // PORTED_RVA: 0x4f6f398
        public void Init(GameManager manager, IDictionary<string, object> paramsNode)
        {
            _manager = manager;
            _winRaidResultText = paramsNode.GetString("win_raid_result_text", string.Empty);
            _countMoreText = paramsNode.GetString("count_more_text", string.Empty);
        }

        // PORTED_RVA: 0x4f6f46c
        public void AddRaidResult(IDictionary<string, int> lootStacks, int days)
        {
            int maxItems = Container.Items.Count;
            int extraCount = lootStacks.Count - maxItems;
            int index = 0;
            foreach (KeyValuePair<string, int> kvp in lootStacks)
            {
                if (index < maxItems)
                {
                    Container.Items[index].Init(_manager, kvp.Key, kvp.Value);
                    Container.Items[index].Root.SetSafeActive(true);
                    index++;
                }
            }

            for (; index < maxItems; index++)
            {
                Container.Items[index].Root.SetSafeActive(false);
            }

            Container.MoreCountLabel.enabled = extraCount > 0 || lootStacks.Count < 1;
            if (lootStacks.Count < 1)
            {
                Container.MoreCountLabel.text = LocalizationManager.GetTermTranslation(_winRaidResultText, true, 0, true, false, null, null, true);
            }
            else if (extraCount > 0)
            {
                Container.MoreCountLabel.text = string.Format(LocalizationManager.GetTermTranslation(_countMoreText, true, 0, true, false, null, null, true), extraCount);
            }

            DrawDayText(days);
        }

        // PORTED_RVA: 0x4f6fc28
        private void DrawDayText(int days)
        {
            if (days > 0)
            {
                Container.DateText.text = string.Format(LocalizationManager.GetTermTranslation("ui_raided_dialog_days_ago", true, 0, true, false, null, null, true), days);
                return;
            }

            Container.DateText.SetText(LocalizationManager.GetTermTranslation("ui_raided_dialog_today", true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x4f6fd8c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4f6fd90
        public RaidResultController()
        {
        }
    }
}
