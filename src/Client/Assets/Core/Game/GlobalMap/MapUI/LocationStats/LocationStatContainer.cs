// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.LocationStats.LocationStatContainer
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.MapUI.LocationStats
{
    [Serializable]
    public class LocationStatContainer
    {
        [SerializeField]
        public Image Image;

        [SerializeField]
        public GameObject Go;

        // PORTED_RVA: 0x4852c98
        public LocationStatContainer()
        {
        }
    }
}
