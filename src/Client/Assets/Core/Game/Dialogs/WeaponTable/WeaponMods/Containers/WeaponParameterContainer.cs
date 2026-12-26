// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.WeaponParameterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    [Serializable]
    public class WeaponParameterContainer
    {
        [Space]
        public GameObject DescriptionGo;
        public GameObject AmountGo;

        [Space]
        public CustomText DescriptionLabel;
        public List<Image> Plusses;
        public List<Image> Minuses;

        // PORTED_RVA: 0x4dc0388
        public void SetActive(bool state)
        {
            DescriptionGo.SetSafeActive(state);
            AmountGo.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4dc7184
        public WeaponParameterContainer()
        {
        }
    }
}
