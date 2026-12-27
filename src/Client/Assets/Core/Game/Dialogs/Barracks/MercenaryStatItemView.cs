// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryStatItemView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryStatItemView : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image statIcon;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize statNameLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText statValueLabel;

        // PORTED_RVA: 0x52afd98
        public void UpdateMercenaryData(global::Assets.Core.Manager.GameManager gameManager, string caption, string amountAdditionalString, string icon, double value, float additionalMultiplier)
        {
            statNameLabel.Term = caption;
            statValueLabel.text = string.Format("{0}{1}", global::System.Math.Round(value * (double)additionalMultiplier, 2), amountAdditionalString);
            statIcon.sprite = gameManager.LoadManager.GetSprite(icon);
        }

        // PORTED_RVA: 0x52aff10
        public void SetActive(bool value)
        {
            _root.SetSafeActive(value);
        }

        public MercenaryStatItemView() { }
    }
}
