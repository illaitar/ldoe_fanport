// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public abstract class MotorcycleAnimationController : global::Assets.Core.Game.Battle.Transport.TransportAnimationController
    {
        // PORTED_RVA: 0x4a5d350
        protected override void OnInit()
        {
            if (_model.Driver != null)
            {
                SetupVisualEffects(!_model.Driver.States["push_bike"].Activated);
            }
        }

        // PORTED_RVA: 0x4a5d4b4
        public override void UpdateAnimations()
        {
            if (!InitedController)
            {
                return;
            }

            base.UpdateAnimations();
            OnUpdateAnimation();
        }

        protected abstract void OnUpdateAnimation();

        // PORTED_RVA: 0x4a5d4e0
        protected override void OnDispose()
        {
            base.OnDispose();
            StopVisualEffects();
        }

        // PORTED_RVA: 0x4a5d504
        protected MotorcycleAnimationController()
        {
        }
    }
}
