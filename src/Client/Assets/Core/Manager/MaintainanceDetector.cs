using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.BuildExtensions;
using Assets.Core.Manager.ConnectionInitializers;
using Assets.Core.Manager.ConnectionInitializers.ConfigLoaders;
using Assets.Core.Manager.Requests;
using Extensions;
using fastJSON;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class MaintainanceDetector
    {
        private readonly GameManager _manager;
        private readonly GameManagerContext _context;
        private readonly IMaintenanceAllowedDeviceIds _maintenanceAllowedDeviceIds;
        private readonly WaitForSeconds _maintainanceDelay = new WaitForSeconds(300f);
        private readonly int _showUpdateDialogDelay = 1800;
        private Coroutine _detectMaintenanceCoroutine;
        private Coroutine _showUpdateDialogCoroutine;
        private bool _sendingDetectMaintenanceRequest;

        public MaintainanceDetector(GameManager manager, GameManagerContext context, IMaintenanceAllowedDeviceIds maintenanceAllowedDeviceIds)
        {
            _manager = manager;
            _context = context;
            _maintenanceAllowedDeviceIds = maintenanceAllowedDeviceIds;
        }

        public void StartDetect()
        {
            if (_sendingDetectMaintenanceRequest || BuildEmbeddedContent.Config != null)
            {
                return;
            }

            if (_detectMaintenanceCoroutine != null)
            {
                _manager.StopCoroutine(_detectMaintenanceCoroutine);
            }

            _detectMaintenanceCoroutine = _manager.StartCoroutine(GetMaintenanceMessage());
        }

        private IEnumerator GetMaintenanceMessage()
        {
            yield return _maintainanceDelay;
            _sendingDetectMaintenanceRequest = true;
            string url = _manager.StartUrls[UnityEngine.Random.Range(0, _manager.StartUrls.Count)] + string.Format("?ts={0}", (long)_manager.TsNow.Now);
            _manager.RequestManager.SendGetRequest(0f, url, "", null, null, OnMaintenanceMessage, null, true);
            _detectMaintenanceCoroutine = null;
        }

        private void OnMaintenanceMessage(Request request, string result)
        {
            _sendingDetectMaintenanceRequest = false;
            IDictionary<string, object> root = (IDictionary<string, object>)JSON.Parse(result);
            if (_showUpdateDialogCoroutine != null)
            {
                _manager.StopCoroutine(_showUpdateDialogCoroutine);
            }

            IDictionary<string, object> versions = root.TryGetNode("versions");
            if (versions.Count == 0)
            {
                _showUpdateDialogCoroutine = _manager.StartCoroutine(ShowUpdateDialog(_manager.ModalDialogsManager.UpdateGameDialogController.Show));
                return;
            }

            IDictionary<string, object> versionNode = versions.TryGetNode(_manager.Version.GetValue().ToString());
            if (versionNode.Count != 0 && versionNode.GetStringList("platform").Contains(_manager.Platform))
            {
                ConnectionInfo connectionInfo = new ConnectionInfo(versionNode, _context.ConnectionParams.HttpDefaultTimeout, _manager.Platform);
                _context.SyncChecker.SetConfigSyncVersion(connectionInfo.VersionSync);
                _context.SyncChecker.IsNeedCheckReferenceVersion(connectionInfo.CheckReferenceVersion);
                if (connectionInfo.MaintenancePlatforms.Contains(_manager.Platform) && !_maintenanceAllowedDeviceIds.IsAllowed(_manager.Context.AppClientInfo.DeviceId))
                {
                    _manager.ModalDialogsManager.ShowMaintenanceDialog();
                    return;
                }

                StartDetect();
                return;
            }

            _showUpdateDialogCoroutine = _manager.StartCoroutine(ShowUpdateDialog(_manager.ModalDialogsManager.UpdateGameDialogController.Show));
        }

        private IEnumerator ShowUpdateDialog(Action callDialog)
        {
            _manager.ModalDialogsManager.SystemNotificationDialog.ShowTimer("alert_tech_works_message_timer", _showUpdateDialogDelay);
            yield return new WaitForSeconds(_showUpdateDialogDelay);
            callDialog();
        }
    }
}
