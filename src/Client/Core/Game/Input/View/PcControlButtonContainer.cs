using System;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Game.Input.View
{
    public class PcControlButtonContainer : MonoBehaviour
    {
        [Serializable]
        public class SingleBindingButtonData
        {
            public Button Button;
            public CustomText BindingText;

            public SingleBindingButtonData()
            {
            }
        }

        public SingleBindingButtonData[] ControlButtons;
        public CustomText ActionText;
        public Localize ActionLocalize;
        public StateGroup SettingTypeStateGroup;
        public StateCanvasGroup ButtonAlphaState;
        [Header("Automatically filled from PcControlsPanelContainerEditor")]
        [Space]
        public string ActionMapName;
        public string ActionName;
        public bool HasAlternativeBinding;
        public bool IsPartOfComposite;
        public string NameOfCompositePart;

        public PcControlButtonContainer()
        {
        }
    }
}
