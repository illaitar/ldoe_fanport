// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.SingleModeContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class SingleModeContainer : MonoBehaviour
    {
        public GameObject Root;
        public GameObject InfoPanelGo;
        public GameObject TipGo;
        public Button BuyButton;
        public Image IconMode;
        public Image IconBlueprint;
        public StateGroup ContentModeStateGroup;
        public CustomText ModNameLabel;
        public CustomText ModuleDescriptionLabel;
        public CustomText SkillDescriptionLabel;
        public CustomText TipLabel;
        public List<WeaponParameterContainer> Parameters;
        public Color GoodColor;
        public Color BadColor;

        // PORTED_RVA: 0x4dc702c
        public SingleModeContainer()
        {
        }
    }
}
