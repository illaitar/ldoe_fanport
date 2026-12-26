// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.TownTower.TownTowerGenerator
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.TownTower
{
    public class TownTowerGenerator : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer
    {
        // PORTED_RVA: 0x4af57ec
        public override void InitTrigger(bool state)
        {
            SetOpened(state);
            if (!state)
            {
                CloseAnimation(true);
                return;
            }
            OpenAnimation(true);
            if (!string.IsNullOrEmpty(OpenSound))
            {
                _sound = ViewContext.SoundManager.PlaySound(OpenSound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4af59a4
        public TownTowerGenerator()
        {
        }
    }
}
