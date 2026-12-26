// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Static.StaticMotorcycleRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Static
{
    public sealed class StaticMotorcycleRendererController : global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleRendererController
    {
        // PORTED_RVA: 0x4a62edc
        protected override void OnInit()
        {
            _currentDirtiness = _model.GetDirt() / _model.DirtMaximum;
            _model.Dirt.AmountChanged += OnDirtChanged;
        }

        // PORTED_RVA: 0x4a62f90
        private void OnDirtChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            _currentDirtiness = _model.GetDirt() / _model.DirtMaximum;
            SetDirty();
            _renderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x4a62fd0
        public override void Dispose()
        {
            base.Dispose();
            _model.Dirt.AmountChanged -= OnDirtChanged;
        }

        // PORTED_RVA: 0x4a6307c
        public StaticMotorcycleRendererController()
        {
        }
    }
}
