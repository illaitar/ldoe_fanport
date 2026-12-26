// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDialog
using System.Collections.Generic;
using Assets.Core.Models.Builder.Rooms;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationDialog : DialogController
    {
        [SerializeField]
        private FurnitureSpecializationDialogContainer _container;
        private FurnitureSpecializationDescription _description;
        private IRoom _room;

        // PORTED_RVA: 0x5179f6c
        public override string DialogId => "furniture_specialization_dialog";

        // PORTED_RVA: 0x5179fac
        protected override void OnInit()
        {
            Attach();
        }

        // PORTED_RVA: 0x517a100
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x517a118
        protected override void OnShow()
        {
            _container.Root.SetSafeActive(true);
            _room = (IRoom)_param.GetValue<object>("room");
            (string roomType, int level) = _room.GetRoomInfo();
            _description = Manager.References.FurnitureSpecializationViews[roomType];
            _container.SetNameText(LocalizationManager.GetTranslation(_description.Name));
            _container.SetLvlText(string.Format(LocalizationManager.GetTranslation(_description.LevelTerm), level));
            _container.SetDescription(_description.Description);
            SetMercenaryIcons(_description.MercenaryIcons);
            _container.ProgressPanel.Init(Manager, _description, _room);
            ShowProgressPanel();
            _description.OnShowReward.Award(Manager.Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x5179fb0
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ProgressButton.onClick.AddListener(ShowProgressPanel);
            _container.MercenariesButton.onClick.AddListener(ShowMercenariesPanel);
        }

        // PORTED_RVA: 0x517a928
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ProgressButton.onClick.RemoveListener(ShowProgressPanel);
            _container.MercenariesButton.onClick.RemoveListener(ShowMercenariesPanel);
        }

        // PORTED_RVA: 0x517a530
        private void SetMercenaryIcons(IList<string> iconsIds)
        {
            int i = 0;
            for (; i < iconsIds.Count; i++)
            {
                _container.MercenaryIcons[i].gameObject.SetSafeActive(true);
                _container.MercenaryIcons[i].sprite = Manager.LoadManager.GetSprite(iconsIds[i]);
            }
            for (; i < _container.MercenaryIcons.Count; i++)
            {
                _container.MercenaryIcons[i].gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x517a8fc
        private void ShowProgressPanel()
        {
            _container.SetPanelsState(0);
        }

        // PORTED_RVA: 0x517aa94
        private void ShowMercenariesPanel()
        {
            _container.SetPanelsState(1);
        }

        // PORTED_RVA: 0x517aac0
        protected override void OnHide()
        {
            _container.ProgressPanel.Dispose();
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x517ab08
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x517ab0c
        protected override void OnDispose()
        {
            Detach();
            _container.ProgressPanel.Dispose();
        }

        // PORTED_RVA: 0x517ab3c
        public FurnitureSpecializationDialog()
        {
        }
    }
}
