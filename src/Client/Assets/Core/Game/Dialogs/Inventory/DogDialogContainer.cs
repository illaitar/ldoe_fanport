// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DogDialogContainer
using Assets.Core.Game.Dialogs.Pets.Info;
using Client.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class DogDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform PetRoot;
        public PetInfoPerksController PetInfoPerks;
        public PetStatsContainer PetStats;
        public HeroRotation HeroRotationComponent;
        [SpaceAttribute]
        public InventorySlotsController Equip;
        public InventorySlotsController Inventory;
        [SpaceAttribute]
        [SerializeField]
        private CustomText _name;
        [SerializeField]
        private CustomText _energy;
        [SerializeField]
        private Image _progressBar;
        [SerializeField]
        private Image _debuffBar;
        [SerializeField]
        private BarAnimation _barAnimation;

        // PORTED_RVA: 0x5036c18
        public void SetName(string name)
        {
            _name.text = name;
        }

        // PORTED_RVA: 0x50371b0
        public void SetEnergy(float amount, float maxAmount, float debuff, bool isAnimated)
        {
            _energy.text = string.Format("{0} / {1}", Mathf.Max(0f, Mathf.Round(amount)), Mathf.Round(maxAmount));
            _barAnimation.SetValue(amount / maxAmount, isAnimated);
            _debuffBar.fillAmount = debuff;
        }

        // PORTED_RVA: 0x50373a8
        public DogDialogContainer()
        {
        }
    }
}
