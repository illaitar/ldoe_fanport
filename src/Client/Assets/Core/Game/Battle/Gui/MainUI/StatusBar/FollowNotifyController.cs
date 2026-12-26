// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.FollowNotifyController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class FollowNotifyController : ControllerBase
    {
        public FollowNotifyItemController NotifyItem1;
        public FollowNotifyItemController NotifyItem2;
        public FollowNotifyItemController NotifyItemAlignCenter;
        private readonly Queue<Notify> _notifyQueue;
        private bool _blocked;

        // PORTED_RVA: 0x4cccc58
        public void Init(LoadManager loadManager)
        {
            NotifyItem1.Init(loadManager);
            NotifyItem2.Init(loadManager);
            NotifyItemAlignCenter.Init(loadManager);
            StartCoroutine(NotifyListener());
        }

        // PORTED_RVA: 0x4cccd64
        private IEnumerator NotifyListener()
        {
            while (true)
            {
                if (_notifyQueue.Count > 0 && (!NotifyItem1.IsAnimated || !NotifyItem2.IsAnimated))
                {
                    ShowNotify(_notifyQueue.Dequeue());
                }

                yield return new WaitForSeconds(0.5f);
            }
        }

        // PORTED_RVA: 0x4cccdf8
        private void ShowNotify(Notify notify)
        {
            if (notify.IsAlignCenter)
            {
                NotifyItemAlignCenter.Show(notify);
                return;
            }

            if (!NotifyItem1.IsAnimated)
            {
                NotifyItem1.Show(notify);
                return;
            }

            if (!NotifyItem2.IsAnimated)
            {
                NotifyItem2.Show(notify);
            }
        }

        // PORTED_RVA: 0x4cccfc0
        public void NotifyLimited(Notify notify)
        {
            if (!_blocked)
            {
                _blocked = true;
                StartCoroutine(BlockTimer());
                _notifyQueue.Enqueue(notify);
            }
        }

        // PORTED_RVA: 0x4ccd0c8
        public void Notify(Notify notify)
        {
            _notifyQueue.Enqueue(notify);
        }

        // PORTED_RVA: 0x4ccd05c
        private IEnumerator BlockTimer()
        {
            yield return new WaitForSeconds(2f);
            _blocked = false;
        }

        // PORTED_RVA: 0x4ccd164
        public override void Dispose()
        {
            NotifyItem1.Dispose();
            NotifyItem2.Dispose();
            NotifyItemAlignCenter.Dispose();
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4ccd1bc
        public FollowNotifyController()
        {
            _notifyQueue = new Queue<Notify>();
        }
    }
}
