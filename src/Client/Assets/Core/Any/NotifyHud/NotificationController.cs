// PORTED_CLASS: Assets.Core.Any.NotifyHud.NotificationController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any.NotifyHud
{
    public class NotificationController : ControllerBase
    {
        private GameManager _manager;
        private bool _bloked;
        private Queue<Notify> _notyfyQueue;
        private Vector3 _pos;
        private string _lastStr;

        // PORTED_RVA: 0x5340fe0
        public void Init(GameManager manager)
        {
            _manager = manager;
            _pos = Vector3.up * (Screen.height / 2 - 60);
            StartCoroutine(NotifyListener());
        }

        // PORTED_RVA: 0x53410ec
        private float ShowNotify(string text, NotifyHudType type)
        {
            NotifyHudController hud = _manager.CacheManager.Take<NotifyHudController>(CacheType.Object, "notify_hud");
            hud.Init(_manager);
            hud.CachedTransform.localPosition = _pos;
            hud.Show(text, type);
            return hud.Container.AlphaAnimation.Duration;
        }

        // PORTED_RVA: 0x5341344
        public void Notify(string text, NotifyHudType type, bool isLimited)
        {
            if (isLimited)
            {
                if (_bloked)
                {
                    return;
                }

                _bloked = true;
                StartCoroutine(BlockTimer());
            }

            _notyfyQueue.Enqueue(new Notify
            {
                Text = text,
                HudType = type
            });
        }

        // PORTED_RVA: 0x5341080
        private IEnumerator NotifyListener()
        {
            while (true)
            {
                float wait = 0.3f;
                if (_notyfyQueue.Count > 0)
                {
                    Notify notify = _notyfyQueue.Dequeue();
                    if (_lastStr != notify.Text)
                    {
                        wait = ShowNotify(notify.Text, notify.HudType);
                        _lastStr = notify.Text;
                    }
                }
                else
                {
                    _lastStr = string.Empty;
                }

                yield return new WaitForSeconds(wait);
            }
        }

        // PORTED_RVA: 0x5341424
        private IEnumerator BlockTimer()
        {
            yield return new WaitForSeconds(2f);
            _bloked = false;
        }

        // PORTED_RVA: 0x53414e0
        public override void Dispose()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x53414e8
        public NotificationController()
        {
            _notyfyQueue = new Queue<Notify>();
        }
    }
}
