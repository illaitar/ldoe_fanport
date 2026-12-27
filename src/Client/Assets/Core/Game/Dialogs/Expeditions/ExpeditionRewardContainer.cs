// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionRewardContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Models.ElementalDamageRules.IElementalAttackModifierContainer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _image;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _amountGO;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _amount;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _elementalModifierEnabledState;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _elementalModifierIcon;
        // PORTED_RVA: 0x5188730
        public void SetActive(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, isActive);

        // PORTED_RVA: 0x518873c
        public void SetImage(global::UnityEngine.Sprite sprite) => _image.sprite = sprite;

        // PORTED_RVA: 0x5188754
        public void SetAmount(int amount)
        {
            if (amount > 1)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_amountGO, true);
                _amount.text = amount.ToString();
            }
            else
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_amountGO, false);
            }
        }

        // PORTED_RVA: 0x51887c4
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x51887e0
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x518887c
        public void SetElementalModifierSpriteItem(global::UnityEngine.Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x5188914
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x5188918
        public ExpeditionRewardContainer() { }
    }
}
