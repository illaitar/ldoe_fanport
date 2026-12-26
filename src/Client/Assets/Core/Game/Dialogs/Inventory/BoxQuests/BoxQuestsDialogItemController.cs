// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BoxQuests.BoxQuestsDialogItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BoxQuests
{
    public class BoxQuestsDialogItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        private enum BoxQuestItemStateViewEnum
        {
            Available = 0,
            Unavailable = 1,
            Active = 2,
            UnavailableNoPercents = 3,
        }

        public Image Sprite;
        public StateGroup Availability;
        public Image SelectionImage;
        public CustomText ProgressText;
        public Image ProgressImage;
        private GameManager _manager;
        private Selection<BoxQuestsDialogItemController> _selectedQuestWrapper;
        private bool _weekIsAppropriate;

        public BoxQuestsDialogItemViewDescription Description { get; private set; }

        // PORTED_RVA: 0x51578d0
        public bool QuestExists
        {
            get => Description != null;
        }

        // PORTED_RVA: 0x5158598
        public BoxQuestsDialogItemController()
        {
        }

        // PORTED_RVA: 0x5157630
        public void Init(GameManager manager, BoxQuestsDialogItemViewDescription description, Selection<BoxQuestsDialogItemController> selectedQuestWrapper)
        {
            _manager = manager;
            Description = description;
            _selectedQuestWrapper = selectedQuestWrapper;

            if (Description == null)
            {
                return;
            }

            Sprite.sprite = manager.LoadManager.GetSprite(Description.SpriteId);
            bool isAvailable = Description.AvailabilityRequirement.Check(_manager.Player);
            bool isActive = Description.QuestIsActiveRequirement.Check(_manager.Player);
            _weekIsAppropriate = Description.WeekAvailabilityRequirement.Check(_manager.Player);
            ManageAvailability(isAvailable, isActive, _weekIsAppropriate);
            SelectionImage.enabled = false;
        }

        // PORTED_RVA: 0x51584dc
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_weekIsAppropriate)
            {
                return;
            }

            if (_selectedQuestWrapper.Item != this)
            {
                _selectedQuestWrapper.Item = this;
            }
        }

        // PORTED_RVA: 0x51571e8
        public void ManageSelection(bool isSelected)
        {
            SelectionImage.enabled = isSelected;
        }

        // PORTED_RVA: 0x5156ff0
        public void ManageAvailability()
        {
            bool isAvailable = Description.AvailabilityRequirement.Check(_manager.Player);
            bool isActive = Description.QuestIsActiveRequirement.Check(_manager.Player);
            bool weekIsAppropriate = Description.WeekAvailabilityRequirement.Check(_manager.Player);
            ManageAvailability(isAvailable, isActive, weekIsAppropriate);
        }

        // PORTED_RVA: 0x5157340
        public void ManageAvailability(bool isAvailable, bool isActive, bool weekIsAppropriate)
        {
            BoxQuestItemStateViewEnum state;
            if (isActive)
            {
                state = BoxQuestItemStateViewEnum.Active;
            }
            else if (isAvailable && weekIsAppropriate)
            {
                state = BoxQuestItemStateViewEnum.Available;
            }
            else
            {
                state = weekIsAppropriate ? BoxQuestItemStateViewEnum.Unavailable : BoxQuestItemStateViewEnum.UnavailableNoPercents;
            }

            Availability.State = (int)state;

            StaticResource resource = _manager.Player.Get<IResourceCollection>("resources").Get<StaticResource>(Description.FactionResourceId);
            double current = resource.GetAmount();
            double max = Description.FactionResourceMaxAmount.Generate(_manager.Player);
            float progress = max > 0.0 ? Mathf.Min((float)(current / max), 1f) : 1f;
            ProgressImage.fillAmount = progress;
            ProgressText.SetText(string.Format("{0}%", (int)(progress * 100f)));
        }

        // PORTED_RVA: 0x5158594
        public override void Dispose()
        {
        }
    }
}
