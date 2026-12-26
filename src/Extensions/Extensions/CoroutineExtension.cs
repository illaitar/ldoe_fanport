// PORTED_CLASS: Extensions.CoroutineExtension
using System;
using System.Collections;
using UnityEngine;

namespace Extensions
{
    public static class CoroutineExtension
    {
        // PORTED_RVA: 0x60990a8
        public static Coroutine WaitForFrames(this MonoBehaviour runner, int frames, Action action)
        {
            return runner.StartCoroutine(WaitForFramesRoutine(frames, action));
        }

        // PORTED_RVA: 0x60990d8
        private static IEnumerator WaitForFramesRoutine(int frames, Action action)
        {
            for (int i = 0; i < frames; i++)
            {
                yield return null;
            }
            action?.Invoke();
        }
    }
}
