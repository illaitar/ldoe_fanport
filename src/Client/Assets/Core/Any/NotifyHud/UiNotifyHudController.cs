// PORTED_CLASS: Assets.Core.Any.NotifyHud.UiNotifyHudController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any.NotifyHud
{
    public class UiNotifyHudController : SinglePoolItemController
    {
        public UiNotifyHudContainer Container;
        private Dictionary<NotifyHudType, Color> _colors;
        private float _speed;

        // PORTED_RVA: 0x5341a5c
        public void Init(GameManager manager)
        {
            ManagerInit(manager);
            _colors.Add(NotifyHudType.Bad, Container.BadColor);
            _colors.Add(NotifyHudType.Good, Color.green);
            _colors.Add(NotifyHudType.Neutral, Container.NeutralColor);
            Container.Label.Prepare();
        }

        // PORTED_RVA: 0x5341b34
        public void Show(string text, int size, float delay, float speed, NotifyHudType type)
        {
            _speed = speed;
            Container.Label.text = text;
            Container.Label.fontSize = size;
            Container.Label.color = _colors[type];
            Container.TweenTransform.localPosition = Vector3.zero;
            if (delay > 0f)
            {
                StartCoroutine(Animate(delay));
            }
            else
            {
                AnimateTween();
            }
        }

        // PORTED_RVA: 0x5341e78
        public void ShowCustomColor(string text, int size, float delay, float speed, Color color)
        {
            _speed = speed;
            Container.Label.text = text;
            Container.Label.fontSize = size;
            Container.Label.color = color;
            Container.TweenTransform.localPosition = Vector3.zero;
            if (delay > 0f)
            {
                StartCoroutine(Animate(delay));
            }
            else
            {
                AnimateTween();
            }
        }

        // PORTED_RVA: 0x5341c94
        private IEnumerator Animate(float delay)
        {
            yield return new WaitForSeconds(delay);
            AnimateTween();
        }

        // PORTED_RVA: 0x5341d10
        private void AnimateTween()
        {
            Container.Group.alpha = 1f;
            LineAnimation tweenPosition = Container.TweenPosition;
            tweenPosition.From = Vector3.zero;
            tweenPosition.To = Vector3.zero + Container.Offset;
            tweenPosition.Duration = _speed - tweenPosition.Delay;
            tweenPosition.AddOnFinish(anim => Dispose());
            gameObject.SetActive(true);
            tweenPosition.Play();
            StartCoroutine(TweenAlpha());
        }

        // PORTED_RVA: 0x5341fdc
        private IEnumerator TweenAlpha()
        {
            yield return new WaitForSeconds(Container.AlphaDelay);
            float alpha = 1f;
            float duration = Mathf.Max(_speed - Container.AlphaDelay, 0.01f);
            while (alpha > 0f)
            {
                alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime / duration);
                Container.Group.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x5342070
        public override void Prepare()
        {
            Container.Group.alpha = 0f;
            _colors.Clear();
            base.Prepare();
        }

        // PORTED_RVA: 0x53420e8
        private void OnDestroy()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x53420f0
        public override void Dispose()
        {
            StopAllCoroutines();
            Container.TweenPosition.Stop();
            Container.Label.Release();
            base.Dispose();
        }

        // PORTED_RVA: 0x5342144
        public UiNotifyHudController()
        {
            _colors = new Dictionary<NotifyHudType, Color>();
        }
    }
}
