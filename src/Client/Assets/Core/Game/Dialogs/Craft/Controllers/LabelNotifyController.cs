// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using TMPro;
using Assets.Core.Any.Tween;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class LabelNotifyController : ControllerBase
    {
        [SerializeField]
        private CustomText Label;
        [SerializeField]
        private AlphaAnimation AlphaAnimation;

        // PORTED_RVA: 0x52158c4
        public void Show(string text)
        {
            if (AlphaAnimation.IsPlaying)
            {
                return;
            }
            Label.text = text;
            gameObject.SetSafeActive(true);
            AlphaAnimation.Play();
        }

        // PORTED_RVA: 0x521f1fc
        public override void Dispose()
        {
            if (AlphaAnimation.IsPlaying)
            {
                AlphaAnimation.Stop();
            }
            gameObject.SetSafeActive(false);
            Label.text = string.Empty;
        }

        // PORTED_RVA: 0x521f260
        public LabelNotifyController()
        {
        }
    }
}
