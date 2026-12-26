// PORTED_CLASS: Assets.Core.Game.Dialogs.SystemNotificationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Assets.Core.UI.Common.TimerView.View;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class SystemNotificationDialog : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private CustomText _messageText;
        [SerializeField]
        private AlphaAnimation _alphaAnimation;
        [Space]
        [SerializeField]
        private StateElementBase _state;
        [Space]
        [SerializeField]
        private TimerView _timerView;
        private readonly Queue<(string, double, NotifyType)> _notificationQueue;
        private readonly YieldInstruction _delayBetweenNotifications;
        private GameManager _manager;
        private Coroutine _coroutine;
        private bool _interrupted;
        private TimerViewController _timerViewController;

        // PORTED_RVA: 0x4d3af00
        public void Init(GameManager manager)
        {
            _manager = manager;
            if (_timerView.GameObject.activeSelf)
            {
                _timerView.GameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4d3af30
        public void Show(string message, float showTime, NotifyType notifyType)
        {
            _notificationQueue.Enqueue((message, (double)showTime, notifyType));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b09c
        public void ShowTermWarning(string term)
        {
            string message = LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
            _notificationQueue.Enqueue((message, 1.5, NotifyType.Warning));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b138
        public void ShowTextWarning(string term)
        {
            _notificationQueue.Enqueue((term, 1.5, NotifyType.Warning));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b144
        public void ShowError(string term)
        {
            string message = LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
            _notificationQueue.Enqueue((message, 1.5, NotifyType.Error));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b1e0
        public void ShowText(string text)
        {
            _notificationQueue.Enqueue((text, 1.5, NotifyType.Message));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b1ec
        public void ShowTermFormat(string term, params object[] args)
        {
            string message = LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
            if (args.Length != 0)
            {
                message = string.Format(message, args);
            }

            _notificationQueue.Enqueue((message, 1.5, NotifyType.Message));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b2dc
        public void ShowTermFormat(string term, float showTime, NotifyType notifyType, params object[] args)
        {
            string message = string.Format(
                LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true),
                args);
            _notificationQueue.Enqueue((message, (double)showTime, notifyType));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b3a0
        public void ShowTimer(string term, float showTime)
        {
            if (_timerViewController != null)
            {
                _timerViewController.Deactivate();
            }

            double now = _manager.TsNow.Now;
            SimpleAmount amount = new SimpleAmount(now + showTime);
            AmountTimer timer = new AmountTimer(_manager.Player, amount);
            SimpleTimerViewFormatter simpleFormatter = new SimpleTimerViewFormatter();
            ConcatenativeTimerViewFormatter formatter = new ConcatenativeTimerViewFormatter(term, simpleFormatter);
            _timerViewController = new TimerViewController(_manager, timer, _timerView, formatter, null, false);
            _timerViewController.Activate();
            _notificationQueue.Enqueue((string.Empty, (double)(showTime + 0.5f), NotifyType.Timer));
            if (!_interrupted && _coroutine == null)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b5f8
        public void Interrupt()
        {
            _interrupted = true;
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
                _alphaAnimation.Stop();
                _alphaAnimation.To = 0f;
                _alphaAnimation.Play(true);
                _root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4d3b68c
        public void Continue()
        {
            _interrupted = false;
            if (_coroutine == null && _notificationQueue.Count > 0)
            {
                _coroutine = StartCoroutine(ShowMessages());
            }
        }

        // PORTED_RVA: 0x4d3b030
        private IEnumerator ShowMessages()
        {
            _root.SetActive(true);
            while (_notificationQueue.Count > 0)
            {
                yield return new WaitUntil(() => !_manager.GameSceneManager.IsLoading);

                (string message, double showTime, NotifyType notifyType) current = _notificationQueue.Peek();
                _state.State = GetStateByNotification(current.notifyType);
                _messageText.text = current.message;
                _alphaAnimation.Delay = 0f;
                _alphaAnimation.Duration = 0.2f;
                _alphaAnimation.From = 0f;
                _alphaAnimation.To = 1f;
                _alphaAnimation.Play(false);

                yield return new WaitForSeconds((float)current.showTime);

                _alphaAnimation.Delay = 1f;
                _alphaAnimation.Duration = 0.3f;
                _alphaAnimation.From = 1f;
                _alphaAnimation.To = 0f;
                _alphaAnimation.Play(false);
                _notificationQueue.Dequeue();
                if (_timerViewController != null)
                {
                    _timerViewController.Deactivate();
                }

                yield return new WaitUntil(() => !_alphaAnimation.IsPlaying);
                yield return _delayBetweenNotifications;
            }

            _root.SetActive(false);
            _coroutine = null;
        }

        // PORTED_RVA: 0x4d3b744
        private int GetStateByNotification(NotifyType notifyType)
        {
            switch (notifyType)
            {
                case NotifyType.Message:
                    return 2;
                case NotifyType.Warning:
                    return 1;
                case NotifyType.Error:
                    return 0;
                case NotifyType.Timer:
                    return 1;
                default:
                    return 2;
            }
        }

        // PORTED_RVA: 0x4d3b764
        public SystemNotificationDialog()
        {
            _notificationQueue = new Queue<(string, double, NotifyType)>(2);
            _delayBetweenNotifications = new WaitForSeconds(0.3f);
        }
    }
}
