// PORTED_CLASS: Assets.Core.Game.Start.LocationScreenContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Start
{
    public class LocationScreenContainer : MonoBehaviour
    {
        [Space]
        public Localize TipCaptionLocalize;
        public Localize TipTextLocalize;
        [Space]
        public GameObject TipImageGo;
        public Image TipImage;
        [Space]
        public GameObject LocationParametersGo;
        public Image DayNightIcon;
        public CustomText TimeLabel;
        public CustomText TemperatureLabel;
        [Space]
        public Sprite Day;
        public Sprite Night;
        public Sprite Twilight;
        [Space]
        public Image LocationImage;
        public Sprite MapSprite;
        public CustomText LocationNameLabel;
        public GameObject ThreatLevelPanelGo;
        public List<Image> ThreatLevelList;
        [Space]
        public PlayerParamsController PlayerParamsController;

        // PORTED_RVA: 0x481198c
        public LocationScreenContainer()
        {
        }
    }
}
