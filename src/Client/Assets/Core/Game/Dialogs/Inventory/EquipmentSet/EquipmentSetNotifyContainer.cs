// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetNotifyContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class EquipmentSetNotifyContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _label;

        [SerializeField]
        private AlphaAnimation _alphaAnimation;

        [SerializeField]
        private StateElementBase _notifyState;

        [SerializeField]
        private CustomText _statTitle;

        // PORTED_RVA: 0x50e4fa0
        // PORTED_RVA: 0x50e4fa8
        [field: SerializeField]
        public List<EquipmentSetStatDiffNotifyContainer> StatsContainer { get; private set; }

        // PORTED_RVA: 0x50e4860
        public void ShowLabelNotify(string term)
        {
            _label.text = LocalizationManager.GetTermTranslation(term);
            _notifyState.State = 1;
            _alphaAnimation.StopAndReset();
            _alphaAnimation.Play();
        }

        // PORTED_RVA: 0x50e4e50
        public void ShowStatsNotify(string titleTerm)
        {
            _statTitle.text = LocalizationManager.GetTermTranslation(titleTerm);
            _notifyState.State = 0;
            _alphaAnimation.StopAndReset();
            _alphaAnimation.Play();
        }

        // PORTED_RVA: 0x50e3d20
        public void StopAnimation()
        {
            if (_alphaAnimation.IsPlaying)
            {
                _alphaAnimation.StopAndReset();
            }
        }

        // PORTED_RVA: 0x50e4fb0
        public EquipmentSetNotifyContainer()
        {
        }
    }
}
