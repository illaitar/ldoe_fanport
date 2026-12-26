// PORTED_CLASS: Assets.Core.Game.Battle.Robodog.RobodogDockVisualContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Robodog
{
    public class RobodogDockVisualContainer : MonoBehaviour
    {
        public Animator Animator;
        public List<Transform> DragBoxSlotTransforms;
        [SerializeField]
        private string _idleTrigger;

        // PORTED_RVA: 0x4a7a0e4
        private void OnEnable()
        {
            PlayIdle();
        }

        // PORTED_RVA: 0x4a7a0e8
        public void PlayIdle()
        {
            if (isActiveAndEnabled)
            {
                StartCoroutine(PlayIdleDeferred());
            }
        }

        // PORTED_RVA: 0x4a7a120
        private IEnumerator PlayIdleDeferred()
        {
            yield return null;
            Animator.SetTrigger(_idleTrigger);
        }

        // PORTED_RVA: 0x4a7a1b4
        public RobodogDockVisualContainer()
        {
            DragBoxSlotTransforms = new List<Transform>();
            _idleTrigger = "ActionGetDown";
        }
    }
}
