// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas.XmasMagicBoxContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas
{
    public class XmasMagicBoxContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator BoxAnimator;
        public global::Assets.Core.Any.SfxInstanceController Sfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject[] DisableObjects;
        private static readonly int OpenAnimationKey;
        private static readonly int OpenedAnimationKey;
        private static readonly int ClosedAnimationKey;
        private const string SoundBoxId = "sounds_xmas_magic_box";
        private const string SoundBoxPopperId = "sounds_xmas_magic_box_popper";

        // PORTED_RVA: 0x4af3600
        public void InitTrigger(bool state)
        {
            BoxAnimator.SetTrigger(state ? OpenedAnimationKey : ClosedAnimationKey);
            EnableBox(!state);
        }

        // PORTED_RVA: 0x4af371c
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4af3720
        public void Play(bool useSfx)
        {
            EnableBox(false);
            BoxAnimator.SetTrigger(OpenAnimationKey);
            if (useSfx)
            {
                Sfx.Play();
            }
            ViewContext.SoundManager.PlaySound(useSfx ? SoundBoxPopperId : SoundBoxId, transform);
        }

        // PORTED_RVA: 0x4af36ac
        private void EnableBox(bool state)
        {
            for (int i = 0; i < DisableObjects.Length; i++)
            {
                DisableObjects[i].SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4af3908
        public XmasMagicBoxContainer()
        {
        }

        // PORTED_RVA: 0x4af3910
        static XmasMagicBoxContainer()
        {
            OpenAnimationKey = global::UnityEngine.Animator.StringToHash("open");
            OpenedAnimationKey = global::UnityEngine.Animator.StringToHash("opened");
            ClosedAnimationKey = global::UnityEngine.Animator.StringToHash("closed");
        }
    }
}
