// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDialogQuestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDialogQuestContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button Button;
        public CustomText Caption;
        public StateGroup Selection;
        [SerializeField]
        private UIElementObject _uiElementObject;
        [Header("Event")]
        public Localize Description;
        [Space]
        public GameObject TimerGroup;
        public CustomText TimeText;

        // PORTED_RVA: 0x4ecf860
        public void SetSignalUIId(string signalId)
        {
            if (_uiElementObject != null)
            {
                _uiElementObject.ChangeUIId("tutorial_radio_quest_" + signalId);
            }
        }

        // PORTED_RVA: 0x4ecf920
        public RadioDialogQuestContainer()
        {
        }
    }
}
