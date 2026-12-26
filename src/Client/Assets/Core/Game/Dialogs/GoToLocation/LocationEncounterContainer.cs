// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationEncounterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.UI.Common.TimerView.View;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationEncounterContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private RectTransform _layoutRoot;

        [SerializeField]
        private CustomText _questDescription;

        [SerializeField]
        private CustomText _taskDescription;

        [SerializeField]
        private TimerView _nextEncountersResetTimerView;

        // PORTED_RVA: 0x5006da0
        public ITimerView NextEncountersResetTimerView => _nextEncountersResetTimerView;

        // PORTED_RVA: 0x5006da8
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x5006db4
        public void RebuildLayout()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_layoutRoot);
        }

        // PORTED_RVA: 0x5006e10
        public void UpdateQuestData(string questName, string task)
        {
            _questDescription.text = questName;
            _taskDescription.text = task;
        }

        // PORTED_RVA: 0x5006e50
        public LocationEncounterContainer()
        {
        }
    }
}
