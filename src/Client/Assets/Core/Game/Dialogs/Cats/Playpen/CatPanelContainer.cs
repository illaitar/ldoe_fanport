// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatPanelContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5280d38
        // PORTED_RVA: 0x5280d40
        [field: SerializeField]
        public CatInfoContainer CatInfoContainer { get; private set; }
        // PORTED_RVA: 0x5280d48
        // PORTED_RVA: 0x5280d50
        [field: SerializeField]
        public StateElementBase HaveCatsState { get; private set; }

        // PORTED_RVA: 0x5280d58
        public CatPanelContainer()
        {
        }
    }
}
