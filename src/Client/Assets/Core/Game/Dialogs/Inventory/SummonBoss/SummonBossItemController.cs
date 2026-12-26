// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossItemController : MonoBehaviour
    {
        [SerializeField]
        private Image Icon;
        [SerializeField]
        private CustomText Name;
        [SerializeField]
        private CustomText Level;
        [SerializeField]
        private CustomText Price;
        [SerializeField]
        private StateGroup Selected;
        [SerializeField]
        private StateGroup AvailableState;
        [SerializeField]
        private Button SelectButton;
        private GameManager _manager;
        private SummonBossDescription _description;
        private SummonBossDialog _dialog;
        private int _index;

        // PORTED_RVA: 0x5096904
        public void Init(GameManager manager, SummonBossDescription description, SummonBossDialog dialog, int index)
        {
            _manager = manager;
            _description = description;
            _dialog = dialog;
            _index = index;
            Icon.sprite = _manager.LoadManager.GetSprite(_description.Icon);
            Name.text = LocalizationManager.GetTranslation(_description.Name);
            SelectButton.onClick.AddListener(Select);
            UpdateBoss();
        }

        // PORTED_RVA: 0x50974d0
        public void UpdateBoss()
        {
            int level = (int)_manager.Player.Resources[_description.LevelResourceId].GetAmount();
            Level.text = (level + 1).ToString();
            SummonBossLevelDescription levelDescription = _description.Levels[level];
            IActionDescription action = _manager.References.Actions[levelDescription.ActionId];
            AvailableState.State = action.Check(_manager.Player) ? 1 : 0;
            int price = (int)_manager.References.Amounts[levelDescription.AmountId].Amount.Generate(_manager.Player);
            Price.text = price.ToString();
        }

        // PORTED_RVA: 0x5097938
        private void Select()
        {
            _dialog.SelectBoss(_index);
        }

        // PORTED_RVA: 0x5096ab0
        public void SetSelected(bool selected)
        {
            Selected.State = selected ? 1 : 0;
        }

        // PORTED_RVA: 0x5096e88
        public void SetAvailability(bool availablitity)
        {
            AvailableState.State = availablitity ? 1 : 0;
        }

        // PORTED_RVA: 0x5096b60
        public void Dispose()
        {
            SelectButton.onClick.RemoveListener(Select);
        }

        // PORTED_RVA: 0x5097954
        public SummonBossItemController()
        {
        }
    }
}
