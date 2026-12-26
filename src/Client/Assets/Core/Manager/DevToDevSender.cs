// PORTED_CLASS: Assets.Core.Manager.DevToDevSender
using System.Collections;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class DevToDevSender
    {
        private readonly GameManager _manager;
        private readonly AnalyticsManager _analyticsManager;
        private readonly string _category;
        private readonly string _action;
        private readonly string _label;
        private readonly int _amount;
        private readonly WaitForSeconds _waitForSeconds;
        private const int _stopCount = 4;
        private int _couter;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x579bd68
        public DevToDevSender(GameManager manager, AnalyticsManager analyticsManager, string category, string action, string label, int amount, float rate)
        {
            _manager = manager;
            _analyticsManager = analyticsManager;
            _category = category;
            _action = action;
            _label = label;
            _amount = amount;
            _waitForSeconds = new WaitForSeconds(rate);
        }

        // PORTED_RVA: 0x579be68
        public void Send()
        {
            _couter = 0;
            if (_coroutine == null)
            {
                _coroutine = _manager.StartCoroutine(ListenerCoroutine());
            }
        }

        // PORTED_RVA: 0x579bec4
        // PORTED_RVA: 0x579bf9c
        private IEnumerator ListenerCoroutine()
        {
            while (_couter <= _stopCount)
            {
                if (_couter == 0)
                {
                    _analyticsManager.EnqueueDevToDevEvent(_category, _action, _label, _amount, "");
                }

                _couter++;
                yield return _waitForSeconds;
            }

            StopCoroutine();
        }

        // PORTED_RVA: 0x579bf58
        private void StopCoroutine()
        {
            if (_coroutine != null)
            {
                _manager.StopCoroutine(_coroutine);
                _coroutine = null;
            }
        }
    }
}
