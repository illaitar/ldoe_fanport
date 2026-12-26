// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public sealed class WeaponWardrobeNotifiesContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _label;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _alphaAnimation;

        // PORTED_RVA: 0x511b700
        public void ShowLabelNotify(string term)
        {
            _label.text = global::I2.Loc.LocalizationManager.GetTermTranslation(term);
            _alphaAnimation.StopAndReset();
            _alphaAnimation.Play();
        }

        // PORTED_RVA: 0x511b7d0
        public void StopAnimation()
        {
            if (_alphaAnimation.IsPlaying)
            {
                _alphaAnimation.StopAndReset();
            }
        }

        // PORTED_RVA: 0x511b7f4
        public WeaponWardrobeNotifiesContainer()
        {
        }
    }
}
