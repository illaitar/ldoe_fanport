// PORTED_CLASS: Assets.Core.Game.Start.ServerRestartNotificationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Framework.Legacy.Core.Now;
using I2.Loc;
using LdoeClient.Models;
using LdoeClient.Models.Fields.Base;
using UnityEngine;

namespace Assets.Core.Game.Start
{
    public class ServerRestartNotificationController : IListener
    {
        private readonly List<int> _timers;
        private readonly INow _now;
        private readonly SystemNotificationDialog _systemNotificationDialog;
        private readonly IServerRestartTimeModel _restartTimeModel;
        private readonly int _timeOff = -30;
        private readonly int _maxShowTime = 1800;
        private readonly int _fastShow = 10;
        private readonly int _longShow = 30;
        private int _index;
        private long _serverDown;
        private Coroutine _waitCoroutine;

        // PORTED_RVA: 0x4816f40
        private long GetNow => (long)_now.Get / 1000L;

        // PORTED_RVA: 0x4816908
        public ServerRestartNotificationController(INow now, SystemNotificationDialog systemNotificationDialog, IServerRestartTimeModel restartTimeModel)
        {
            _timers = new List<int> { 1800, 900, 600, 500, 300, 240, 180, 120, 60 };
            _now = now;
            _systemNotificationDialog = systemNotificationDialog;
            _restartTimeModel = restartTimeModel;
        }

        // PORTED_RVA: 0x4816d74
        private void OnRestartTimeModelChangeRestartTime(long serverDown)
        {
            serverDown /= 1000L;
            if (_serverDown == serverDown)
            {
                return;
            }

            _serverDown = serverDown;
            long remaining = serverDown - GetNow;
            if (remaining < _timeOff)
            {
                return;
            }

            _index = -1;
            foreach (int timer in _timers)
            {
                if (remaining > timer)
                {
                    break;
                }

                _index++;
            }

            if (_index >= 0 && remaining >= 60)
            {
                ShowMessage(false, (int)(remaining / 60L), _fastShow);
            }

            CheckMessage();
        }

        // PORTED_RVA: 0x4817024
        private void ShowMessage(bool last, int minutes, float showTime)
        {
            string message = !last
                ? string.Format(LocalizationManager.GetTermTranslation("sync_alert_server_offline_message"), minutes)
                : LocalizationManager.GetTermTranslation("sync_alert_server_offline_last_message");
            _systemNotificationDialog.Show(message, showTime, NotifyType.Error);
        }

        // PORTED_RVA: 0x481716c
        private void CheckMessage()
        {
            long remaining = _serverDown - GetNow;
            if (remaining < _timeOff)
            {
                return;
            }

            _index++;
            double delay = _index < _timers.Count
                ? remaining - _timers[_index]
                : (remaining >= 0 ? remaining : 0);
            StopCoroutine();
            _waitCoroutine = _systemNotificationDialog.StartCoroutine(WaitTime(delay));
        }

        // PORTED_RVA: 0x481726c
        private void StopCoroutine()
        {
            if (_waitCoroutine != null)
            {
                _systemNotificationDialog.StopCoroutine(_waitCoroutine);
                _waitCoroutine = null;
            }
        }

        // PORTED_RVA: 0x48172ac
        private IEnumerator WaitTime(double delay)
        {
            yield return new WaitForSeconds((float)delay);
            if (_index < _timers.Count)
            {
                ShowMessage(false, _timers[_index] / 60, _fastShow);
                CheckMessage();
            }
            else
            {
                ShowMessage(true, 0, _longShow);
            }
        }

        // PORTED_RVA: 0x4817350
        public void AddListener()
        {
            _restartTimeModel.ChangeRestartTime += OnRestartTimeModelChangeRestartTime;
        }

        // PORTED_RVA: 0x4817440
        public void RemoveListener()
        {
            _restartTimeModel.ChangeRestartTime -= OnRestartTimeModelChangeRestartTime;
        }
    }
}
