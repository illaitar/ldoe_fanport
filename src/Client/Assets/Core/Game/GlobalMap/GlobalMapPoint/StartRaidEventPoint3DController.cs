// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.StartRaidEventPoint3DController
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class StartRaidEventPoint3DController : NamedEventPoint3DController
    {
        public GameObject DefaultGo;

        public GameObject RaidedGo;

        // PORTED_RVA: 0x4858fcc
        public void SetStarted(bool eventStarted)
        {
            DefaultGo.SetSafeActive(!eventStarted);
            RaidedGo.SetSafeActive(eventStarted);
        }

        // PORTED_RVA: 0x4859008
        public StartRaidEventPoint3DController()
        {
        }
    }
}
