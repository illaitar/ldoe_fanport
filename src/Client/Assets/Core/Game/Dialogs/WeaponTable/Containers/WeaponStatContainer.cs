// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.WeaponStatContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class WeaponStatContainer : MonoBehaviour
    {
        public GameObject Root;
        public CustomText NameLabel;
        public Image RedBar;
        public Image GreenBar;
        public Image WhiteBar;

        // PORTED_RVA: 0x4dc7530
        public WeaponStatContainer()
        {
        }
    }
}
