// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.LevelupAnimations.NewCardAnimationContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.LevelupAnimations
{
    public class NewCardAnimationContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform Transform;
        [Space]
        public LineAnimation MoveAnimation;
        public RotateAroundAxisAnimation RotateAnimation;
        public ScaleAnimation ScaleAnimation;
        public AlphaAnimation AppearAnimation;
        [Space]
        public StateElementBase RareState;
        public float MoveSpeed;
        [Space]
        [SerializeField]
        private List<CanvasGroup> _canvasGroups;

        // PORTED_RVA: 0x52fbeb4
        public void SetCanvasAlpha(float alpha)
        {
            foreach (CanvasGroup group in _canvasGroups)
            {
                group.alpha = alpha;
            }
        }

        // PORTED_RVA: 0x52fbff4
        public NewCardAnimationContainer()
        {
        }
    }
}
