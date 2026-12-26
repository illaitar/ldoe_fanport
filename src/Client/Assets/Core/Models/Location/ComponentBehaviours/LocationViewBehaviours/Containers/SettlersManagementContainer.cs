// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.SettlersManagementContainer
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    public class SettlersManagementContainer : MonoBehaviour
    {
        public RectTransform Transform;

        // PORTED_RVA: 0x5d23474
        public void DrawIncoming(ICollection<SettlersItem> settlers)
        {
            List<string> list = new List<string>();
            foreach (SettlersItem settler in settlers)
            {
                list.Add(settler.Uid);
            }
        }

        // PORTED_RVA: 0x5d237c8
        public void DrawBusy(ICollection<SettlersItem> settlers)
        {
            List<string> list = new List<string>();
            foreach (SettlersItem settler in settlers)
            {
                list.Add(settler.Uid);
            }
        }

        // PORTED_RVA: 0x5d2b118
        public SettlersManagementContainer()
        {
        }
    }
}
