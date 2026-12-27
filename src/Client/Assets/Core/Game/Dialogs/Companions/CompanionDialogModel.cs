// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionDialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Dialogs;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionDialogModel : DialogModel
    {
        public const string DialogId = "companion";
        public const string CompanionParam = "companion";
        public const string SingleParam = "single";

        // PORTED_RVA: 0x5305650
        public CompanionService Companions { get; }
        // PORTED_RVA: 0x5305658
        public CompanionsViewDescription Views { get; }
        // PORTED_RVA: 0x5305660
        public bool IsSingle { get; }
        // PORTED_RVA: 0x5305668
        public IReadOnlyList<string> CompanionIds { get; }
        // PORTED_RVA: 0x5305670
        // PORTED_RVA: 0x5305678
        public string CompanionId { get; private set; }
        // PORTED_RVA: 0x5305680
        public Trigger Changed { get; } = new Trigger();
        // PORTED_RVA: 0x5305688
        // PORTED_RVA: 0x5305690
        public CompanionSidePanelTab SidePanelTab { get; private set; }
        // PORTED_RVA: 0x5305698
        // PORTED_RVA: 0x53056a0
        public string FocusedSkillId { get; private set; }
        // PORTED_RVA: 0x53056a8
        public Trigger SidePanelChanged { get; } = new Trigger();
        // PORTED_RVA: 0x53056b0
        // PORTED_RVA: 0x53056b8
        public bool IsUpgrading { get; private set; }
        // PORTED_RVA: 0x53056c0
        // PORTED_RVA: 0x53056c8
        public CompanionUpgradeResult UpgradeResult { get; private set; }
        // PORTED_RVA: 0x53056d0
        // PORTED_RVA: 0x53056d8
        public int UpgradeResultFromRank { get; private set; }
        // PORTED_RVA: 0x53056e0
        public Trigger UpgradeChanged { get; } = new Trigger();
        // PORTED_RVA: 0x53056e8
        public Trigger UpgradePerformed { get; } = new Trigger();

        // PORTED_RVA: 0x53056f0
        // PORTED_RVA: 0x5305c74
        // PORTED_RVA: 0x5305c88
        public CompanionDialogModel(OverlayDialogDescription description, CompanionService companions, CompanionsViewDescription views, string companionId, bool isSingle)
            : base(description)
        {
            Companions = companions;
            Views = views;
            IsSingle = isSingle;
            CompanionIds = companions.All
                .Select(companion => companion.Id)
                .Where(id => id == companionId || (!isSingle && companions.IsUnlocked(id)))
                .ToList();
            CompanionId = CompanionIds.Contains(companionId) ? companionId : CompanionIds.FirstOrDefault();
        }

        // PORTED_RVA: 0x52ff8c8
        public void Select(string companionId)
        {
            if (CompanionId == companionId)
            {
                return;
            }

            CompanionId = companionId;
            SetUpgrade(false, CompanionUpgradeResult.None, 0);
            Changed.Call();
        }

        // PORTED_RVA: 0x5305aa8
        public void StartUpgrade()
        {
            ShowSidePanel(CompanionSidePanelTab.None);
            SetUpgrade(true, CompanionUpgradeResult.None, 0);
        }

        // PORTED_RVA: 0x5300ac0
        public void StopUpgrade()
        {
            SetUpgrade(false, CompanionUpgradeResult.None, 0);
        }

        // PORTED_RVA: 0x5305b38
        public void ShowUpgradeResult(CompanionUpgradeResult result, int fromRank = 0)
        {
            SetUpgrade(IsUpgrading, result, fromRank);
        }

        // PORTED_RVA: 0x5305b4c
        public void ClearUpgradeResult()
        {
            SetUpgrade(IsUpgrading, CompanionUpgradeResult.None, 0);
        }

        // PORTED_RVA: 0x5305ae0
        private void SetUpgrade(bool isUpgrading, CompanionUpgradeResult result, int fromRank)
        {
            if (IsUpgrading == isUpgrading && UpgradeResult == result && UpgradeResultFromRank == fromRank)
            {
                return;
            }

            UpgradeResult = result;
            UpgradeResultFromRank = fromRank;
            IsUpgrading = isUpgrading;
            UpgradeChanged.Call();
        }

        // PORTED_RVA: 0x5305b5c
        public void ShowSidePanel(CompanionSidePanelTab tab, string focusedSkillId = null)
        {
            FocusedSkillId = focusedSkillId;
            SidePanelTab = tab;
            SidePanelChanged.Call();
        }

        // PORTED_RVA: 0x5305ad4
        public void HideSidePanel()
        {
            FocusedSkillId = null;
            SidePanelTab = CompanionSidePanelTab.None;
            SidePanelChanged.Call();
        }

        // PORTED_RVA: 0x5305b90
        public bool TryGetCompanion(out CompanionDescription description, out CompanionViewDescription view)
        {
            view = null;
            if (!Companions.TryGetDescription(CompanionId, out description))
            {
                return false;
            }

            return Views.TryGet(CompanionId, out view);
        }
    }
}
