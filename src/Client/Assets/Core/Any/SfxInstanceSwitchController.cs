// PORTED_CLASS: Assets.Core.Any.SfxInstanceSwitchController

namespace Assets.Core.Any
{
    public class SfxInstanceSwitchController : SfxInstanceController
    {
        // PORTED_RVA: 0x5329e1c
        public override void Stop(float time = 0f)
        {
            if (_currentSfx.HasValue && _currentSfx.GetValueOrDefault().HasParticle)
            {
                _currentSfx.Value.ParticleSystem.Stop();
            }

            base.Stop(time);
        }

        // PORTED_RVA: 0x5329f28
        public SfxInstanceSwitchController()
        {
        }
    }
}
