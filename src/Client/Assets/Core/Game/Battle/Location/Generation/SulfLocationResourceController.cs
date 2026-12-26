// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SulfLocationResourceController
using Assets.Core.Models.Traps;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SulfLocationResourceController : global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.SulfLocationResourceContainer _container;
        private global::Assets.Core.Game.Battle.Location.Bunker.Traps.PeriodTrapDamageController _trap;

        // PORTED_RVA: 0x4adbfd0
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, global::Assets.Core.Models.ResourceObjects.ResourceObjectModel resourceModel)
        {
            _container = (SulfLocationResourceContainer)Container;
            _trap = _container.PeriodTrapDamageController;
            base.Init(manager, battleController, chunk, resourceModel);
            _container.PartSys.Play();
            TrapDescription trapDescription = manager.References.Traps[resourceModel.Description.TrapDescriptionId];
            _trap.Init(manager, battleController, battleController.Location, trapDescription, string.Empty);
        }

        // PORTED_RVA: 0x4adc17c
        protected override void OnDissolved(float dissolve)
        {
            if (_trap != null)
            {
                _trap.Dispose();
                _trap = null;
            }
            if (_container != null)
            {
                ParticleSystem.EmissionModule emission = _container.PartSys.emission;
                emission.rateOverTimeMultiplier = 0f;
                ParticleSystem.MainModule main = _container.PartSys.main;
                main.loop = false;
            }
        }

        // PORTED_RVA: 0x4adc2a8
        protected override bool OnDeinit()
        {
            _trap?.Dispose();
            _trap = null;
            _container = null;
            return false;
        }

        // PORTED_RVA: 0x4adc2fc
        public override void Dispose()
        {
            _trap?.Dispose();
            _trap = null;
            base.Dispose();
            _container = null;
        }

        // PORTED_RVA: 0x4adc350
        public SulfLocationResourceController()
        {
        }
    }
}
