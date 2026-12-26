// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.ScaledSwitchVisibilityContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class ScaledSwitchVisibilityContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Prison.SwitchVisibilityContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IScaleObjectContainer
    {
        public global::UnityEngine.Transform[] TransformToScale;

        // PORTED_RVA: 0x4afb93c
        public void SetScale(global::UnityEngine.Vector3 vector)
        {
            for (int i = 0; i < TransformToScale.Length; i++)
            {
                global::UnityEngine.Transform transform = TransformToScale[i];
                global::UnityEngine.Vector3 localScale = transform.localScale;
                transform.localScale = new global::UnityEngine.Vector3(vector.x * localScale.x, localScale.y, vector.z * localScale.z);
            }
        }

        // PORTED_RVA: 0x4afb9cc
        public ScaledSwitchVisibilityContainer()
        {
        }
    }
}
