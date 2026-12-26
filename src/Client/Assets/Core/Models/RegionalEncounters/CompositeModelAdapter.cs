// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.CompositeModelAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class CompositeModelAdapter : BaseCoreController, IModelAdapter, IController
    {
        private readonly IModelAdapter[] _adapters;

        // PORTED_RVA: 0x5e07a4c
        public CompositeModelAdapter(IModelAdapter[] adapters)
        {
            _adapters = adapters;
        }

        // PORTED_RVA: 0x5e07a7c
        protected override void OnActivate()
        {
            for (int i = 0; i < _adapters.Length; i++)
            {
                _adapters[i].Activate();
            }
        }

        // PORTED_RVA: 0x5e07b64
        protected override void OnDeactivate()
        {
            for (int i = 0; i < _adapters.Length; i++)
            {
                _adapters[i].Deactivate();
            }
        }
    }
}
