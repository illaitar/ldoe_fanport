// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerOpenCloseDoorTriggerContainer
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerOpenCloseDoorTriggerContainer : MonoBehaviour
    {
        public GameObject Blocker;
        public TweenVector3Animation TweenAnimation;

        // PORTED_RVA: 0x4ac12d0
        public BunkerOpenCloseDoorTriggerContainer()
        {
        }
    }
}
