// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.YouWereRaidedDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids
{
    public class YouWereRaidedDialog : OkNotifyDialog
    {
        [Space]
        public GameObject ItemsGo;
        public GameObject HederLabelGo;
        [Space]
        public CustomText CaptionLabel;
        public CustomText NoticeLabel;
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;
        [Space]
        public List<RaidResultController> Items;
        public RaidResultController RaidResultPrefab;
        public RectTransform ItemsContainer;
        private string _raidersCaption;
        private string _survivorCaption;
        private string _revengeAvailableText;
        private string _revengeNotAvailableText;
        private IRequirement _raidersRequirement;
        private Arguments _arguments;
        private IRequirement _revengeRequirement;
        private IDictionary<string, object> _paramsNode;

        // PORTED_RVA: 0x4f6fedc
        protected override void OnInit()
        {
            base.OnInit();
            _paramsNode = _manager.References.ContentViews["you_raided_dialog"].ParamsNode;
            _raidersCaption = _paramsNode.GetString("raiders_caption", string.Empty);
            _survivorCaption = _paramsNode.GetString("survivor_caption", string.Empty);
            _revengeAvailableText = _paramsNode.GetString("revenge_available_text", string.Empty);
            _revengeNotAvailableText = _paramsNode.GetString("revenge_not_available_text", string.Empty);
            _raidersRequirement = _manager.References.Requirements[_paramsNode.GetString("raiders_requirement_id", string.Empty)].Requirement;
            _revengeRequirement = _manager.References.Requirements[_paramsNode.GetString("revenge_requirement_id", string.Empty)].Requirement;
            _arguments = new Arguments();
            _arguments.Set<IEntity>("location", _manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x4f702b4
        public void Setup(SelfRaidRewardResult raidResult, double imitationRaidNextTs, double imitationRaidEndTs)
        {
            int count = raidResult.LootStacks.Count;
            bool isRaiders = _raidersRequirement.Check(_manager.Player, _arguments);
            bool canRevenge = _revengeRequirement.Check(_manager.Player, _arguments);
            CaptionLabel.text = LocalizationManager.GetTermTranslation(isRaiders ? _raidersCaption : _survivorCaption);
            ClearItems();
            double raidPeriod = CalculateRaidPeriod(imitationRaidNextTs, imitationRaidEndTs);
            double now = _manager.TsNow.Now;
            int lootCount = raidResult.LootStacks.Count;
            for (int i = 0; i < raidResult.LootStacks.Count; i++)
            {
                IDictionary<string, int> lootStacks = raidResult.LootStacks[i];
                float randomOffset = UnityEngine.Random.Range(0f, (float)raidPeriod / lootCount);
                int days = (int)((float)(now - imitationRaidNextTs) / 86400f - ((float)raidPeriod / lootCount * i + randomOffset));
                AddRaidResult(lootStacks, days);
            }

            ItemsGo.SetSafeActive(count > 0);
            HederLabelGo.SetSafeActive(count > 0);
            NoticeLabel.text = LocalizationManager.GetTermTranslation(!isRaiders && canRevenge ? _revengeAvailableText : _revengeNotAvailableText);
            ContentSize.enabled = true;
            ContentSize.SetLayoutVertical();
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
        }

        // PORTED_RVA: 0x4f70944
        private double CalculateRaidPeriod(double imitationRaidNextTs, double imitationRaidEndTs)
        {
            double now = _manager.TsNow.Now;
            if (imitationRaidEndTs <= now)
            {
                now = imitationRaidEndTs;
            }

            return (now - imitationRaidNextTs) / 86400d;
        }

        // PORTED_RVA: 0x4f70a20
        private void AddRaidResult(IDictionary<string, int> lootStacks, int days)
        {
            RaidResultController raidResultController = Instantiate(RaidResultPrefab, ItemsContainer);
            raidResultController.Init(_manager, _paramsNode);
            raidResultController.AddRaidResult(lootStacks, days);
        }

        // PORTED_RVA: 0x4f708ac
        public void ClearItems()
        {
            while (Items.Count > 0)
            {
                Remove(Items[0]);
            }

            Items.Clear();
        }

        // PORTED_RVA: 0x4f70ad8
        private void Remove(RaidResultController rr)
        {
            rr.Dispose();
            Destroy(rr);
        }

        // PORTED_RVA: 0x4f70b48
        public YouWereRaidedDialog()
        {
        }
    }
}
