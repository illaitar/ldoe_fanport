// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActsPanelContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ActsPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public List<ActContainer> Acts;
        [Space]
        public ActsRoadmapContainer ActsRoadmap;

        // PORTED_RVA: 0x52d9780
        public ActsPanelContainer()
        {
        }
    }
}
