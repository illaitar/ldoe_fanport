// PORTED_CLASS: Assets.Core.Game.Dialogs.Generator.Containers.GeneratorDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Generator.Containers
{
    public class GeneratorDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public GameObject BackgroundGo;
        public CustomText Caption;
        public CustomText Description;
        public CustomText Confirm;
        public Button BackgroundButton;
        public BunkerGeneratorButtonController CancelButton;
        public BunkerGeneratorButtonController ApplyButton;
        public List<BunkerGeneratorPriceCellController> CellControllers;

        // PORTED_RVA: 0x51776cc
        public GeneratorDialogContainer()
        {
        }
    }
}
