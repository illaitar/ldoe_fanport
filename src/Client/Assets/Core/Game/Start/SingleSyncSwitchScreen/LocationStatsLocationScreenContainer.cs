// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.LocationStatsLocationScreenContainer
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class LocationStatsLocationScreenContainer : MonoBehaviour
    {
        public TextMeshProUGUI LocationName;
        public TextMeshProUGUI Time;
        public TextMeshProUGUI Temp;
        public Image Image;
        public List<Image> ThreatLevelItems;

        // PORTED_RVA: 0x481a4a8
        public void SetStats(ILocationStats locationStats)
        {
            LocationName.text = locationStats.LocationName;
            Time.text = locationStats.Time;
            Temp.text = locationStats.Temp;
            Image.sprite = locationStats.Image;

            for (int i = 0; i < ThreatLevelItems.Count; i++)
            {
                ThreatLevelItems[i].SetAlpha(i < locationStats.Difficulty ? 1f : 0.5f);
            }
        }

        // PORTED_RVA: 0x481a7a4
        public LocationStatsLocationScreenContainer()
        {
        }
    }
}
