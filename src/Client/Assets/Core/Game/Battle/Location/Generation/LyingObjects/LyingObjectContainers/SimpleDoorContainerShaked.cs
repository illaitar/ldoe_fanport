// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainerShaked
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    internal class SimpleDoorContainerShaked : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.OpenCloseDoorContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.TweenVector3Animation ShakeAnimation;
        public string ShakeDoorSound;
        private global::UnityEngine.Coroutine _shakedAnim;
        private global::Assets.Core.Manager.Audio.ISoundUnit _shakeSound;

        // PORTED_RVA: 0x4af0538
        public override void InitTrigger(bool state)
        {
            base.InitTrigger(state);
            ShakeByState(state);
        }

        // PORTED_RVA: 0x4af05cc
        private global::System.Collections.IEnumerator ShakedAnimation()
        {
            while (true)
            {
                yield return new global::UnityEngine.WaitForSeconds(global::UnityEngine.Random.Range(1f, 8f));
                ShakeAnimation.Play();
                _shakeSound = ViewContext.SoundManager.PlaySound(ShakeDoorSound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4af0660
        public override void UpdateTrigger(bool state)
        {
            StopShake();
            base.UpdateTrigger(state);
            ShakeByState(state);
        }

        // PORTED_RVA: 0x4af0694
        private void StopShake()
        {
            if (_shakedAnim != null)
            {
                StopCoroutine(_shakedAnim);
                _shakedAnim = null;
            }
            if (ShakeAnimation.IsPlaying)
            {
                ShakeAnimation.Stop();
            }
            _shakeSound?.Stop();
        }

        // PORTED_RVA: 0x4af0594
        private void ShakeByState(bool state)
        {
            if (!state)
            {
                _shakedAnim = StartCoroutine(ShakedAnimation());
            }
        }

        // PORTED_RVA: 0x4af0780
        public SimpleDoorContainerShaked()
        {
            ShakeDoorSound = "";
        }
    }
}
