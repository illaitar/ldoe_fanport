// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerTipsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class TimerTipsController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::TMPro.CustomText> Tips;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject RootGO;
        private readonly global::System.Collections.Generic.Queue<string> _tipsQueue;
        private readonly global::System.Collections.Generic.Queue<global::UnityEngine.GameObject> _freeQueue;

        // PORTED_RVA: 0x4cdb918
        public void Init()
        {
            RootGO.SetSafeActive(true);
            foreach (CustomText tip in Tips)
            {
                _freeQueue.Enqueue(tip.gameObject);
                tip.gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4cddaa4
        public void ShowTip(string tipText)
        {
            if (_freeQueue.Count > 0)
            {
                GameObject tipGo = _freeQueue.Dequeue();
                tipGo.SetSafeActive(true);
                tipGo.transform.SetSiblingIndex(Tips.Count);
                tipGo.GetComponent<CustomText>().text = tipText;
                ColorAnimationCustomText animation = tipGo.GetComponent<ColorAnimationCustomText>();
                animation.AddOnFinish(OnAnimationFinish);
                animation.Play();
            }
            else
            {
                _tipsQueue.Enqueue(tipText);
            }
        }

        // PORTED_RVA: 0x4cdf2c0
        private void OnAnimationFinish(global::Assets.Core.Any.Tween.TweenAnimation tweenAnimation)
        {
            GameObject tipGo = tweenAnimation.gameObject;
            _freeQueue.Enqueue(tipGo);
            tipGo.SetSafeActive(false);
            if (_tipsQueue.Count > 0)
            {
                ShowTip(_tipsQueue.Dequeue());
            }
        }

        // PORTED_RVA: 0x4cdf394
        public override void Dispose()
        {
            RootGO.SetSafeActive(false);
            _freeQueue.Clear();
        }

        // PORTED_RVA: 0x4cdf3f4
        public TimerTipsController()
        {
            _tipsQueue = new Queue<string>();
            _freeQueue = new Queue<GameObject>();
        }
    }
}
