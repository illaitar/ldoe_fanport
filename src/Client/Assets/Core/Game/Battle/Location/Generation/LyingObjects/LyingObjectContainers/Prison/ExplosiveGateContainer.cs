// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Prison.ExplosiveGateContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Prison
{
    public class ExplosiveGateContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.GasStationPalletContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::Assets.Core.Any.SfxInstanceController ExplosionVFX;
        [global::UnityEngine.SpaceAttribute]
        public string BlowUpSound;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4afed74
        public void InitTrigger(bool state)
        {
            BoxPlacer.gameObject.SetActive(!state);
        }

        // PORTED_RVA: 0x4afeda8
        public void UpdateTrigger(bool state)
        {
            BlowUp();
        }

        // PORTED_RVA: 0x4afedac
        private void BlowUp()
        {
            ExplosionVFX.Play();
            StopSound();
            if (!string.IsNullOrEmpty(BlowUpSound))
            {
                _sound = ViewContext.SoundManager.PlaySound(BlowUpSound, ExplosionVFX);
            }
            BoxPlacer.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x4afef7c
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4aff028
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4aff02c
        public ExplosiveGateContainer()
        {
            BlowUpSound = "sounds_other_barrel_explosion";
        }
    }
}
