// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.DescriptionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class DescriptionContainer : MonoBehaviour
    {
        public GameObject Root;
        public CustomText Rarity;
        public StateCustomTextColor RarityColor;
        public CustomText Title;
        public CustomText Description;

        // PORTED_RVA: 0x526fa70
        public DescriptionContainer()
        {
        }
    }
}
