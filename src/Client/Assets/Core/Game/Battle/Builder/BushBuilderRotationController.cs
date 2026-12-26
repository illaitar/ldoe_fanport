// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BushBuilderRotationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BushBuilderRotationController : global::Assets.Core.Game.Battle.Builder.BuilderRotationController
    {
        // PORTED_RVA: 0x4c1ee94
        public override void SetRotation(float angle, bool instant = false, float speed = 5f)
        {
        }

        // PORTED_RVA: 0x4c1ee98
        public void SetRotationBySettings(global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.PipeSettings settings)
        {
            Transform.rotation = global::UnityEngine.Quaternion.Euler(0f, settings.Rotation, 0f);
        }

        // PORTED_RVA: 0x4c1eeec
        public BushBuilderRotationController()
        {
        }
    }
}
