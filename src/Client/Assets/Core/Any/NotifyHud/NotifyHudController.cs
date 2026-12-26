// PORTED_CLASS: Assets.Core.Any.NotifyHud.NotifyHudController
using System.Collections.Generic;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any.NotifyHud
{
    public class NotifyHudController : SinglePoolItemController
    {
        public NotifyHudContainer Container;
        private Dictionary<NotifyHudType, Color> _colors;

        // PORTED_RVA: 0x53411c8
        public void Init(GameManager manager)
        {
            ManagerInit(manager);
            _colors.Add(NotifyHudType.Bad, Container.BadColor);
            _colors.Add(NotifyHudType.Good, Color.green);
            _colors.Add(NotifyHudType.Neutral, Container.NeutralColor);
            Container.Label.Prepare();
        }

        // PORTED_RVA: 0x53412a0
        public void Show(string text, NotifyHudType type)
        {
            Container.Label.text = text;
            Container.Label.color = _colors[type];
            AnimateTween();
        }

        // PORTED_RVA: 0x5341824
        private void AnimateTween()
        {
            Container.AlphaAnimation.AddOnFinish(anim => Dispose());
            Container.AlphaAnimation.Play();
        }

        // PORTED_RVA: 0x53418d8
        public override void Prepare()
        {
            Container.Group.alpha = 0f;
            _colors.Clear();
            Container.Label.Release();
            base.Prepare();
        }

        // PORTED_RVA: 0x5341968
        public override void Dispose()
        {
            Container.AlphaAnimation.Stop();
            Container.Label.Release();
            base.Dispose();
        }

        // PORTED_RVA: 0x53419b4
        public NotifyHudController()
        {
            _colors = new Dictionary<NotifyHudType, Color>();
        }
    }
}
