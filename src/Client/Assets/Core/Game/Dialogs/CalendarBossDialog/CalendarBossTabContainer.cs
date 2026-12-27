// PORTED_CLASS: Assets.Core.Game.Dialogs.CalendarBossDialog.CalendarBossTabContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.CalendarBossDialog
{
    public sealed class CalendarBossTabContainer : MonoBehaviour
    {
        [SerializeField]
        private Image _mainImage;
        [SerializeField]
        private CustomText _lvlTxt;
        [SerializeField]
        private CustomText _name;
        [SerializeField]
        private CustomText _deadText;
        [SerializeField]
        private StateElementBase _tabState;
        [SerializeField]
        private Button _selfButton;

        public Button SelfButton
        {
            // PORTED_RVA: 0x5296bb8
            get => _selfButton;
        }

        // PORTED_RVA: 0x5296bc0
        public void SetupView(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            _mainImage.sprite = manager.LoadManager.GetSprite(tabDescription.MainIcon);
            _lvlTxt.text = string.Format("{0}", (int)tabDescription.LvlAmount.Generate(manager.Player, manager.EntityContext.Arguments));
            _name.text = LocalizationManager.GetTermTranslation(tabDescription.NameTerm);
            _deadText.text = LocalizationManager.GetTermTranslation(tabDescription.DeadTerm);
            _tabState.State = tabDescription.AliveRequirement.Check(manager.Player, manager.EntityContext.Arguments) ? 0 : 2;
        }

        // PORTED_RVA: 0x5296ed8
        public void SelectTab(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            _tabState.State = tabDescription.AliveRequirement.Check(manager.Player, manager.EntityContext.Arguments) ? 1 : 3;
        }

        // PORTED_RVA: 0x5296fe8
        public void DeselectTab(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            _tabState.State = tabDescription.AliveRequirement.Check(manager.Player, manager.EntityContext.Arguments) ? 0 : 2;
        }

        // PORTED_RVA: 0x52970f8
        public CalendarBossTabContainer()
        {
        }
    }
}
