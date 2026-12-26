// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BoxQuests.BoxQuestsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Content;
using Assets.Core.Models.Description;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory.BoxQuests
{
    public class BoxQuestsDialogController : ModalDialogController
    {
        public BoxQuestsDialogContainer Container;
        private ContentView _content;
        private BoxQuestsDialogViewDescription _description;
        private List<BoxQuestsDialogItemViewDescription> _selectedQuestsDescriptions;
        private Selection<BoxQuestsDialogItemController> _selectedQuestWrapper;

        // PORTED_RVA: 0x5158444
        public BoxQuestsDialogController()
        {
            _selectedQuestWrapper = new Selection<BoxQuestsDialogItemController>();
        }

        // PORTED_RVA: 0x5155d18
        protected override void OnInit()
        {
            _content = _manager.References.ContentViews["box_quests_dialog"];
            _description = new BoxQuestsDialogViewDescription(_manager, _content.ParamsNode);
            Container.Header.text = LocalizationManager.GetTermTranslation(_description.Header, true, 0, true, false, null, null, true);
            Container.Sprite.sprite = _manager.LoadManager.GetSprite(_content.Sprite);
            _selectedQuestsDescriptions = FindAvailableQuests(_description.FactionQuestsDescriptions);
            InitQuests(_selectedQuestsDescriptions);
        }

        // PORTED_RVA: 0x5156d60
        private void OnQuestSelect(Selection<BoxQuestsDialogItemController> selection, BoxQuestsDialogItemController oldQuest, BoxQuestsDialogItemController nextQuest)
        {
            if (oldQuest != null)
            {
                oldQuest.ManageAvailability();
                oldQuest.SelectionImage.enabled = false;
            }

            if (nextQuest != null)
            {
                bool isAvailable = nextQuest.Description.AvailabilityRequirement.Check(_manager.Player);
                bool isActive = nextQuest.Description.QuestIsActiveRequirement.Check(_manager.Player);
                bool weekIsAppropriate = nextQuest.Description.WeekAvailabilityRequirement.Check(_manager.Player);
                ShowActiveQuest(nextQuest, isAvailable, isActive, weekIsAppropriate);
            }

            PlayClickSound();
        }

        // PORTED_RVA: 0x5157204
        private void ShowActiveQuest(BoxQuestsDialogItemController questController, bool questIsAvailable, bool questIsActive, bool weekIsAppropriate)
        {
            string term = !questIsAvailable ? _description.QuestsUnavailableDescription : questController.Description.Description;
            if (questIsActive)
            {
                term = questController.Description.Description;
            }

            Container.Description.text = LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
            questController.ManageAvailability(questIsAvailable, questIsActive, weekIsAppropriate);
            questController.SelectionImage.enabled = true;
            ManageFinalizeButtonAvailability(questIsAvailable && weekIsAppropriate);
        }

        // PORTED_RVA: 0x5156864
        private List<BoxQuestsDialogItemViewDescription> FindAvailableQuests(Descriptions<IList<BoxQuestsDialogItemViewDescription>> questsDescriptions)
        {
            List<BoxQuestsDialogItemViewDescription> result = new List<BoxQuestsDialogItemViewDescription>();
            foreach (KeyValuePair<string, IList<BoxQuestsDialogItemViewDescription>> pair in questsDescriptions)
            {
                BoxQuestsDialogItemViewDescription matched = null;
                IList<BoxQuestsDialogItemViewDescription> list = pair.Value;
                for (int i = 0; i < list.Count; i++)
                {
                    BoxQuestsDialogItemViewDescription item = list[i];
                    if (item.BoxTypeRequirementId.Check(_manager.Player))
                    {
                        matched = item;
                        break;
                    }
                }

                result.Add(matched);
            }

            return result;
        }

        // PORTED_RVA: 0x5156c50
        private void InitQuests(List<BoxQuestsDialogItemViewDescription> selectedQuests)
        {
            for (int i = 0; i < Container.Items.Count; i++)
            {
                BoxQuestsDialogItemViewDescription questDescr = selectedQuests[i];
                BoxQuestsDialogItemController itemController = Container.Items[i];
                itemController.Init(_manager, questDescr, _selectedQuestWrapper);
                itemController.CachedGo.SetSafeActive(itemController.Description != null);
            }
        }

        // PORTED_RVA: 0x51578e0
        protected override void OnConfirmButtonClick()
        {
            BoxQuestsDialogItemController selectedQuest = _selectedQuestWrapper.Item;
            if (selectedQuest == null)
            {
                return;
            }

            bool isAvailable = selectedQuest.Description.AvailabilityRequirement.Check(_manager.Player);
            bool weekIsAppropriate = selectedQuest.Description.WeekAvailabilityRequirement.Check(_manager.Player);
            if (!isAvailable || !weekIsAppropriate)
            {
                return;
            }

            if (!_description.InventorySlotRequirement.Check(_manager.Player))
            {
                Container.ErrorFinalizaionText.Show(
                    LocalizationManager.GetTermTranslation(_description.InventorySlotFailText, true, 0, true, false, null, null, true));
                return;
            }

            selectedQuest.Description.StartReward.Award(_manager.Player);
            _manager.SoundManager.PlaySound("sounds_other_take_loot");
            Hide();
        }

        // PORTED_RVA: 0x5157608
        private void ManageFinalizeButtonAvailability(bool isAvailable)
        {
            Container.FinilizeButton.interactable = isAvailable;
        }

        // PORTED_RVA: 0x5157ca4
        private void InitLabelText()
        {
            using (List<BoxQuestsDialogItemViewDescription>.Enumerator enumerator = _selectedQuestsDescriptions.GetEnumerator())
            {
                bool hasFirst = enumerator.MoveNext() && enumerator.Current != null;
                string term = hasFirst ? _description.InitialDescription : _description.AllQuestsCompletedDescription;
                Container.Description.text = LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
            }
        }

        // PORTED_RVA: 0x5157e58
        protected override void OnShow()
        {
            InitLabelText();
            ManageFinalizeButtonAvailability(false);
            _selectedQuestWrapper.Item = null;

            for (int i = 0; i < Container.Items.Count; i++)
            {
                BoxQuestsDialogItemController itemController = Container.Items[i];
                if (itemController.Description != null)
                {
                    bool isAvailable = itemController.Description.AvailabilityRequirement.Check(_manager.Player);
                    bool isActive = itemController.Description.QuestIsActiveRequirement.Check(_manager.Player);
                    bool weekIsAppropriate = itemController.Description.WeekAvailabilityRequirement.Check(_manager.Player);
                    itemController.ManageAvailability(isAvailable, isActive, weekIsAppropriate);
                    itemController.SelectionImage.enabled = false;
                    if (isActive)
                    {
                        _selectedQuestWrapper.Item = itemController;
                        ShowActiveQuest(itemController, isAvailable, true, weekIsAppropriate);
                    }
                }
            }

            _selectedQuestWrapper.Selected += OnQuestSelect;
            Container.CloseButton.onClick.AddListener(CallBackgroundButtonClick);
        }

        // PORTED_RVA: 0x5158220
        protected override void OnHidden()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x51583a4
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x51583ac
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5158224
        private void InnerDispose()
        {
            for (int i = 0; i < Container.Items.Count; i++)
            {
                Container.Items[i].Dispose();
            }

            Container.CloseButton.onClick.RemoveListener(CallBackgroundButtonClick);
            _selectedQuestWrapper.Selected -= OnQuestSelect;
        }

        // PORTED_RVA: 0x51583b0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }
    }
}
