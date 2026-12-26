// PORTED_CLASS: Assets.Core.Game.Battle.AreaField.TelegraphRenderQueueSorter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.AreaField
{
    public static class TelegraphRenderQueueSorter
    {
        private static readonly List<TelegraphController> _active;

        // PORTED_RVA: 0x4c7fc6c
        public static void Register(TelegraphController controller)
        {
            _active.Remove(controller);
            _active.Add(controller);
            Reorder();
        }

        // PORTED_RVA: 0x4c7f5bc
        public static void Unregister(TelegraphController controller)
        {
            if (_active.Remove(controller))
            {
                Reorder();
            }
        }

        // PORTED_RVA: 0x4c80304
        private static void Reorder()
        {
            for (int i = 0; i < _active.Count; i++)
            {
                _active[i].SetRenderQueue(_active[i].Container.BaseRenderQueue + i);
            }
        }

        // PORTED_RVA: 0x4c80414
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _active.Clear();
        }

        // PORTED_RVA: 0x4c804ac
        static TelegraphRenderQueueSorter()
        {
            _active = new List<TelegraphController>();
        }
    }
}
