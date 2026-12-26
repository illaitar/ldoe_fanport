// PORTED_CLASS: Assets.Core.Any.HpHud.UiHpHudController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class UiHpHudController : SinglePoolItemController
    {
        public UiHpHudContainer Container;
        private float _speed;
        private Transform _followTransform;
        private Canvas _canvas;
        private Camera _camera;
        private bool _updatePos;
        private Dictionary<HpHudType, Color> _colors = new Dictionary<HpHudType, Color>();

        // PORTED_RVA: 0x534553c
        public event Action<UiHpHudController> OnFinish;

        // PORTED_RVA: 0x534569c
        public void Init(GameManager manager, Transform followTransform, Canvas canvas, Camera camera)
        {
            ManagerInit(manager);
            _followTransform = followTransform;
            _canvas = canvas;
            _camera = camera;
            _updatePos = true;
            _colors.Add(HpHudType.Damage, Container.DamageColor);
            _colors.Add(HpHudType.DamageCrit, Container.DamageCritColor);
            _colors.Add(HpHudType.BoostDamage, Container.BoostDamageColor);
            _colors.Add(HpHudType.BoostDamageCrit, Container.BoostDamageCritColor);
            _colors.Add(HpHudType.ReduceDamage, Container.ReduceDamageColor);
            _colors.Add(HpHudType.ReduceDamageCrit, Container.ReduceDamageCritColor);
            _colors.Add(HpHudType.DamageSelf, Container.DamageSelfColor);
            _colors.Add(HpHudType.DamageSelfCrit, Container.DamageSelfCritColor);
            _colors.Add(HpHudType.BoostDamageSelf, Container.BoostDamageSelfColor);
            _colors.Add(HpHudType.BoostDamageSelfCrit, Container.BoostDamageSelfCritColor);
            _colors.Add(HpHudType.ReduceDamageSelf, Container.ReduceDamageSelfColor);
            _colors.Add(HpHudType.ReduceDamageSelfCrit, Container.ReduceDamageSelfCritColor);
            _colors.Add(HpHudType.Heal, Container.HealColor);
            _colors.Add(HpHudType.Notify, Container.NotifyColor);
            _colors.Add(HpHudType.Miss, Container.MissColor);
            _colors.Add(HpHudType.Quest, Container.QuestColor);
            Container.Label.Prepare();
        }

        // PORTED_RVA: 0x53459e8
        public void Show(string text, int size, float delay, float speed, HpHudType hudParams, Vector2 hudPlacement, float leftBorder, float rightBorder, float downBorder, float upBorder)
        {
            _speed = speed;
            Container.Label.text = text;
            Container.Label.fontSize = size;
            Container.Label.color = _colors[hudParams];
            Container.TweenTransform.localPosition = new Vector3(hudPlacement.x, hudPlacement.y, 0f);
            if (_updatePos)
            {
                UpdatePosition();
            }

            Container.Group.alpha = 0f;
            bool isCritical = hudParams == HpHudType.DamageCrit || hudParams == HpHudType.DamageSelfCrit;
            if (delay > 0f)
            {
                StartCoroutine(Animate(delay, isCritical));
            }
            else
            {
                AnimateTween(isCritical);
            }
        }

        // PORTED_RVA: 0x5345b74
        private IEnumerator Animate(float delay, bool critical)
        {
            yield return new WaitForSeconds(delay);
            AnimateTween(critical);
        }

        // PORTED_RVA: 0x5345c04
        private void AnimateTween(bool isCritical)
        {
            Container.Group.alpha = 1f;
            LineAnimation tweenPosition = Container.TweenPosition;
            Vector3 localPosition = Container.TweenTransform.localPosition;
            tweenPosition.From = localPosition;
            tweenPosition.To = localPosition + new Vector3(0f, 30f, 0f);
            tweenPosition.Delay = isCritical ? 0f : 0.4f;
            tweenPosition.Duration = _speed;
            tweenPosition.AddOnFinish(TweenOnFinish);
            tweenPosition.Curve = isCritical
                ? Container.CritAnimationPosition
                : new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 1f, 1f));

            ScaleAnimation tweenScale = Container.TweenScale;
            tweenScale.From = new Vector3(0.8f, 0.8f, 0f);
            tweenScale.To = Vector3.one * 1.2f;
            tweenScale.Duration = 0.5f;
            tweenScale.Delay = 0f;
            tweenScale.Curve = isCritical
                ? Container.CritAnimationScale
                : new AnimationCurve(new Keyframe(0f, 0f, 2f, 2f), new Keyframe(0.5f, 1.3f, 0f, 0f), new Keyframe(4f, -2f, 0f, 0f));

            tweenPosition.Play();
            tweenScale.Play();
            StartCoroutine(TweenAlpha());
        }

        // PORTED_RVA: 0x53460d0
        private void TweenOnFinish(TweenAnimation anim)
        {
            OnFinish?.Invoke(this);
        }

        // PORTED_RVA: 0x5346064
        private IEnumerator TweenAlpha()
        {
            Container.Group.alpha = 1f;
            yield return new WaitForSeconds(0.4f);
            float alpha = 1f;
            float duration = 0.6f;
            while (alpha > 0f)
            {
                alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime / duration);
                Container.Group.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x5345b64
        public void LateUpdate()
        {
            if (_updatePos)
            {
                UpdatePosition();
            }
        }

        // PORTED_RVA: 0x5346118
        private void UpdatePosition()
        {
            if (_followTransform == null)
            {
                return;
            }

            CachedTransform.position = _canvas.PositionFromTransfToRectTransf(_followTransform.position, _camera);
            Vector3 localPosition = CachedTransform.localPosition;
            CachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
        }

        // PORTED_RVA: 0x5346224
        public override void Prepare()
        {
            _updatePos = false;
            Container.Group.alpha = 0f;
            _colors.Clear();
            Container.Label.Release();
            base.Prepare();
        }

        // PORTED_RVA: 0x53462b8
        private void Clear()
        {
            if (!_updatePos)
            {
                return;
            }

            _updatePos = false;
            _canvas = null;
            _camera = null;
            _followTransform = null;
            OnFinish = null;
            Container.TweenPosition.Stop();
            Container.TweenScale.Stop();
            Container.Label.Release();
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x534637c
        private void OnDestroy()
        {
            Clear();
        }

        // PORTED_RVA: 0x5346380
        public override void Dispose()
        {
            Clear();
            base.Dispose();
        }

        // PORTED_RVA: 0x534498c
        public UiHpHudController()
        {
        }
    }
}
