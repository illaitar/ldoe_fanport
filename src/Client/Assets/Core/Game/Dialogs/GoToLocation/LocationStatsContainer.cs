// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationStatsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.MapUI.LocationStats;
using Assets.Core.Models.Content;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationStatsContainer : MonoBehaviour
    {
        [SerializeField]
        private LocationStatContainer[] _threats;

        // PORTED_RVA: 0x50069bc
        public void SetThreatLevel(ContentView[] threatContentViews, Func<string, Sprite> spriteGetter)
        {
            for (int i = 0; i < threatContentViews.Length; i++)
            {
                LocationStatContainer statContainer = _threats[i];
                ContentView contentView = threatContentViews[i];
                statContainer.Go.SetSafeActive(true);
                statContainer.Image.sprite = spriteGetter(contentView.Sprite);
                statContainer.Image.SetAlpha(contentView.Alpha);
                statContainer.Image.SetNativeSize();
            }
            for (int i = threatContentViews.Length; i < _threats.Length; i++)
            {
                _threats[i].Go.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x5006b00
        public LocationStatsContainer()
        {
        }
    }
}
