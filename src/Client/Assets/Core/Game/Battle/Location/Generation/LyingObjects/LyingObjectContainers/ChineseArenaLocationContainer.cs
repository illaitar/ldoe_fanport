// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ChineseArenaLocationContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class ChineseArenaLocationContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SpecialEffectLauncherContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> ParticleSystems;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject[] gameObjects;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animation animation;

        // PORTED_RVA: 0x4aed380
        public void Awake()
        {
            if (ParticleSystem != null)
            {
                ParticleSystems.Add(ParticleSystem);
            }
        }

        // PORTED_RVA: 0x4aed46c
        public override void UpdateTrigger(bool state)
        {
            if (!state)
            {
                PlayEffects(false);
                ShowGameObjects(false);
                return;
            }
            if (animation != null)
            {
                animation.Play();
            }
            PlayEffects(true);
            ShowGameObjects(true);
            PlaySound(SoundName);
        }

        // PORTED_RVA: 0x4aed530
        private void PlayEffects(bool playEffects)
        {
            foreach (global::UnityEngine.ParticleSystem particleSystem in ParticleSystems)
            {
                if (playEffects)
                {
                    particleSystem.Play();
                }
                else
                {
                    particleSystem.Stop();
                }
            }
        }

        // PORTED_RVA: 0x4aed68c
        private void ShowGameObjects(bool showGameObjects)
        {
            for (int i = 0; i < gameObjects.Length; i++)
            {
                gameObjects[i].SetActive(showGameObjects);
            }
        }

        // PORTED_RVA: 0x4aed870
        public ChineseArenaLocationContainer()
        {
        }
    }
}
