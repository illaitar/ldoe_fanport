// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.ModCollectionInfoContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class ModCollectionInfoContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject FinalizeButtonRoot;
        public GameObject AutoFillButtonRoot;
        public GameObject ProgressPanel;

        [Space]
        public Image Icon;
        public StateGroup ContentModeStateGroup;

        [Space]
        public Button FinalizeButton;
        public Button AutoFillButton;

        [Space]
        public LabelNotifyController LabelNotifyController;

        [Space]
        public CustomText NameLabel;
        public CustomText DescriptionLabel;
        public CustomText ModuleDescriptionLabel;
        public CustomText CompletePercentLabel;

        [Space]
        public List<WeaponParameterContainer> Parameters;

        [Space]
        public Color GoodColor;
        public Color BadColor;

        // PORTED_RVA: 0x4dc6ed4
        public ModCollectionInfoContainer()
        {
        }
    }
}
