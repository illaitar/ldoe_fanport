// PORTED_CLASS: OneP.InfinityScrollView.InfinityBaseItemGeneric`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.UI.InfinityScrollView.Script;
using Assets.Core.Manager;

namespace OneP.InfinityScrollView
{
    public abstract class InfinityBaseItemGeneric<T> : InfinityBaseItem where T : class
    {
        protected IReadOnlyList<T> Collection
        {
            // PORTED_RVA: 0x6cc6058
            get => (IReadOnlyList<T>)InfinityScrollView.GetCollection();
        }

        // PORTED_RVA: 0x6cc6184
        protected InfinityBaseItemGeneric()
        {
        }

        // PORTED_RVA: 0x6cc6150
        public override void Init(IInfinityScrollView infinity, GameManager manager, ICollection collection)
        {
            Manager = manager;
            InfinityScrollView = infinity;
        }
    }
}
