// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Pointers.MapPointersContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Pointers
{
    public class MapPointersContainer : MonoBehaviour
    {
        public RectTransform Bounds;

        [Space]
        public MapFollowPointer HomePointer;

        public MapFollowPointer PlayerPointer;

        public MapFollowPointer ZombiePointer;

        public MapFollowPointer RaidersPointer;

        public List<CachedPointerController> EventPointers = new List<CachedPointerController>();

        // PORTED_RVA: 0x485191c
        public MapPointersContainer()
        {
        }
    }
}
