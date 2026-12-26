// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests.RaidersEventQuestController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests
{
    public class RaidersEventQuestController : ControllerBase
    {
        [Space]
        public GameObject Root;
        [Space]
        public GameObject KillZombieGo;
        public GameObject CompleteGo;
        public GameObject IncompleteGo;
        [Space]
        public Image Icon;
        public Image SelectImage;
        [Space]
        public CustomText AmountLabel;
        [Space]
        public Button Button;
        private GameManager _manager;
        private Arguments _arguments;
        private Selection<RaidersEventQuestController> _selection;
        private IRequirement _requirement;
        private const string AmountResourcesMask = "{0}/{1}";
        private const string AmountStackMask = "{0}";

        public IAmount SkipAmount
        {
            // PORTED_RVA: 0x4f70b50
            get;
            // PORTED_RVA: 0x4f70b58
            private set;
        }

        public RaidersEventQuestViewDescription QuestViewDescription
        {
            // PORTED_RVA: 0x4f70b60
            get;
            // PORTED_RVA: 0x4f70b68
            private set;
        }

        // PORTED_RVA: 0x4f70b70
        public void Init(GameManager manager, RaidersEventQuestViewDescription questViewDescription, Selection<RaidersEventQuestController> selection, Arguments arguments)
        {
            _manager = manager;
            _selection = selection;
            _arguments = arguments;
            QuestViewDescription = questViewDescription;
            SkipAmount = _manager.References.Amounts[QuestViewDescription.SkipPriceAmountId].Amount;
            bool noImage = string.IsNullOrEmpty(QuestViewDescription.Image);
            Icon.enabled = !noImage;
            if (!noImage)
            {
                Icon.sprite = _manager.LoadManager.GetSprite(QuestViewDescription.Image);
                Icon.SetNativeSize();
            }

            KillZombieGo.SetSafeActive(noImage);
            _requirement = _manager.References.Requirements[QuestViewDescription.RequirementId].Requirement;
            if (_requirement.ExtractRequirement<InventoryRequirement>().Any())
            {
                AmountLabel.text = string.Format(AmountStackMask, _manager.Player.Character.Inventories.GetStackAmount(QuestViewDescription.StackId));
            }
            else
            {
                LimitedResource resource = _manager.Player.Resources.Get<LimitedResource>(QuestViewDescription.ResourceId);
                AmountLabel.text = string.Format(AmountResourcesMask, resource.GetAmount(), resource.Maximum);
            }

            UpdateState();
            _selection.Selected += OnSelected;
            Button.onClick.AddListener(OnSelect);
        }

        // PORTED_RVA: 0x4f711ac
        public void UpdateState()
        {
            bool complete = CheckComplete();
            CompleteGo.SetSafeActive(complete);
            IncompleteGo.SetSafeActive(!complete);
        }

        // PORTED_RVA: 0x4f711f0
        public bool CheckComplete()
        {
            return _requirement.Check(_manager.Player, _arguments);
        }

        // PORTED_RVA: 0x4f712b0
        private void OnSelected(Selection<RaidersEventQuestController> self, RaidersEventQuestController oldItem, RaidersEventQuestController newItem)
        {
            SelectImage.enabled = newItem == this;
        }

        // PORTED_RVA: 0x4f71334
        private void OnSelect()
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4f71388
        public override void Dispose()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            Button.onClick.RemoveListener(OnSelect);
        }

        // PORTED_RVA: 0x4f71490
        public RaidersEventQuestController()
        {
        }
    }
}
