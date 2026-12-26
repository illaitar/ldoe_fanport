// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.DrawWeaponModStatsHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponStatAmount.View;
using Client.Models.References;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public static class DrawWeaponModStatsHelper
    {
        // PORTED_RVA: 0x4dbfea4
        public static void DrawStats(GameManager manager, WeaponModuleView modeView, List<WeaponParameterContainer> parameters, Color goodColor, Color badColor)
        {
            int index = 0;
            foreach (KeyValuePair<string, string> stat in modeView.Stats)
            {
                WeaponParameterContainer parameter = parameters[index];
                SetStat(manager.References, parameter, stat.Key, stat.Value, goodColor, badColor);
                parameter.SetActive(true);
                index++;
            }

            while (index < parameters.Count)
            {
                parameters[index].SetActive(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4dc0188
        private static void SetStat(References references, WeaponParameterContainer parameter, string statKey, string statValuе, Color goodColor, Color badColor)
        {
            IWeaponStatAmountView amountView = references.WeaponStatAmountsView[statKey];
            parameter.DescriptionLabel.text = LocalizationManager.GetTermTranslation(amountView.Name);
            SetSingsEnable(parameter.Minuses, 0);
            SetSingsEnable(parameter.Plusses, 0);
            List<Image> statSigns = GetStatSigns(statValuе, parameter);
            SetSingsEnable(statSigns, statValuе.Length);
            Color statColor = GetStatColor(statValuе, amountView, goodColor, badColor);
            PaintSings(statSigns, statColor);
        }

        // PORTED_RVA: 0x4dc0500
        private static Color GetStatColor(string statValue, IWeaponStatAmountView amountView, Color goodColor, Color badColor)
        {
            Color positiveColor = amountView.Inverse ? badColor : goodColor;
            Color negativeColor = amountView.Inverse ? goodColor : badColor;
            return statValue.Contains("+") ? positiveColor : negativeColor;
        }

        // PORTED_RVA: 0x4dc0488
        private static List<Image> GetStatSigns(string statValue, WeaponParameterContainer parameter)
        {
            return statValue.Contains("+") ? parameter.Plusses : parameter.Minuses;
        }

        // PORTED_RVA: 0x4dc03bc
        private static void SetSingsEnable(List<Image> sings, int enableAmount)
        {
            for (int i = 0; i < sings.Count; i++)
            {
                Image sing = sings[i];
                bool enabled = i < enableAmount;
                sing.enabled = enabled;
                sing.gameObject.SetSafeActive(enabled);
            }
        }

        // PORTED_RVA: 0x4dc06c4
        private static void PaintSings(List<Image> sings, Color paintColor)
        {
            foreach (Image sing in sings)
            {
                sing.SetPreparedColor(paintColor);
            }
        }
    }
}
