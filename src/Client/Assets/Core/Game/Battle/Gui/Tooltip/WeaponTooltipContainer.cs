// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.WeaponTooltipContainer
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class WeaponTooltipContainer : TooltipContainer
    {
        public RectTransform RootContainer;
        public CustomText UnderTextLabel;
        public CanvasGroup ContentGroup;
        public GameObject IconsRoot;
        public GameObject BackgroundsRoot;
        public RectTransform IconsTransform;
        public RectTransform BackgroundTransform;
        public RectTransform ModDescriptions;
        public List<WeaponModDescriptionContainer> Descriptions;
        public List<WeaponTooltipBackgroundContainer> Backgrounds;
        public WeaponModDescriptionContainer PerkDescription;
        public GameObject PerkSeporator;

        // PORTED_RVA: 0x4c93dd4
        public WeaponTooltipContainer()
        {
        }
    }
}
