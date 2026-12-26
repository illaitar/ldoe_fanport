// PORTED_CLASS: Assets.Core.Extensions.AnimationExtension
namespace Assets.Core.Extensions
{
    public static class AnimationExtension
    {
        // PORTED_RVA: 0x5b582a0
        public static void PlayFromStart(this global::UnityEngine.Animation animation, string clipName)
        {
            global::UnityEngine.AnimationState state = animation[clipName];
            state.speed = 1f;
            state.time = 0f;
            animation.Play(clipName);
        }

        // PORTED_RVA: 0x5b582fc
        public static void PlayFromTime(this global::UnityEngine.Animation animation, string clipName, float time)
        {
            global::UnityEngine.AnimationState state = animation[clipName];
            state.speed = 1f;
            state.time = time;
            animation.Play(clipName);
        }

        // PORTED_RVA: 0x5b58364
        public static void PlayFromStart(this global::UnityEngine.Animation animation)
        {
            if (animation.clip == null)
            {
                return;
            }
            global::UnityEngine.AnimationState state = animation[animation.clip.name];
            state.speed = 1f;
            state.time = 0f;
            animation.Play();
        }

        // PORTED_RVA: 0x5b58444
        public static void Reset(this global::UnityEngine.Animation animation)
        {
            if (animation.clip == null)
            {
                return;
            }
            global::UnityEngine.AnimationState state = animation[animation.clip.name];
            state.speed = -1f;
            state.time = 0f;
            animation.Play();
        }

        // PORTED_RVA: 0x5b58524
        public static void PlayEndFrame(this global::UnityEngine.Animation animation)
        {
            if (animation.clip == null)
            {
                return;
            }
            global::UnityEngine.AnimationState state = animation[animation.clip.name];
            state.speed = 1f;
            state.time = state.length;
            animation.Play();
        }

        // PORTED_RVA: 0x5b5860c
        public static void PlayEndFrame(this global::UnityEngine.Animation animation, string clipName)
        {
            if (animation.clip == null)
            {
                return;
            }
            animation.clip = animation.GetClip(clipName);
            global::UnityEngine.AnimationState state = animation[clipName];
            state.speed = 1f;
            state.time = state.length;
            animation.Play();
        }

        // PORTED_RVA: 0x5b58700
        public static float GetAnimationDuration(this global::UnityEngine.Animation animation)
        {
            if (animation.clip != null)
            {
                return animation.clip.length;
            }
            return 0f;
        }

        // PORTED_RVA: 0x5b587a4
        public static float GetClipDuration(this global::UnityEngine.Animation animation, string clipName)
        {
            return animation.GetClip(clipName).length;
        }

        // PORTED_RVA: 0x5b587c8
        public static global::System.Collections.IEnumerator WaitForPlaying(this global::UnityEngine.Animation animation)
        {
            while (animation.isPlaying)
            {
                yield return null;
            }
        }
    }
}
