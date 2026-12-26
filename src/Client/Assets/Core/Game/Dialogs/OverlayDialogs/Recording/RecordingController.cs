// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Recording.RecordingController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Recording
{
    public class RecordingController : ControllerBase
    {
        [Space]
        public GameObject Root;
        [Space]
        public GameObject StartStreamGo;
        public GameObject StartRecordGo;
        public GameObject StopGo;
        [Space]
        public Button StartStreamButton;
        public Button StartRecordButton;
        public Button StopButton;
        [Space]
        public CustomText StatesLabel;
        private bool _blocker;
        private bool _updateButtons;
        private Coroutine _delayCoroutine;
        private GameManager _manager;
        private bool _streamEnabled;

        // PORTED_RVA: 0x4f6dd3c
        public void Init(GameManager manager)
        {
            Root.SetActive(false);
        }

        // PORTED_RVA: 0x4f6dd58
        public void Update()
        {
            if (_updateButtons)
            {
                UpdateButtons();
                _updateButtons = false;
            }
        }

        // PORTED_RVA: 0x4f6dd84
        public void UpdateButtons()
        {
        }

        // PORTED_RVA: 0x4f6dd88
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4f6dd8c
        public RecordingController()
        {
        }
    }
}
