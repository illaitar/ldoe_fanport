// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.RandomAnimatedDecorController
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class RandomAnimatedDecorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        public float MinimumTimeBetweenAnimations = 5f;
        public float MaximumTimeBetweenAnimations = 10f;
        public int AnimationsCount = 3;
        private global::Assets.Core.Game.Battle.Location.Generation.RandomAnimatedDecorContainer _container;
        private int AnimationAction = Animator.StringToHash("Action");
        private int AnimationActionIndex = Animator.StringToHash("ActionIndex");
        private float _lastTimeToAnimation;

        // PORTED_RVA: 0x4adab08
        private void Start()
        {
            _container = (RandomAnimatedDecorContainer)Container;
        }

        // PORTED_RVA: 0x4adabb8
        private void Update()
        {
            if (Math.Abs(_lastTimeToAnimation) < 0.001f)
            {
                _lastTimeToAnimation = UnityEngine.Random.Range(MinimumTimeBetweenAnimations, MaximumTimeBetweenAnimations);
            }
            _lastTimeToAnimation = Math.Max(0f, _lastTimeToAnimation - Time.deltaTime);
            if (Math.Abs(_lastTimeToAnimation) < 0.001f)
            {
                _container.Animator.SetTrigger(AnimationAction);
                _container.Animator.SetInteger(AnimationActionIndex, UnityEngine.Random.Range(0, AnimationsCount));
            }
        }

        // PORTED_RVA: 0x4adace0
        public RandomAnimatedDecorController()
        {
        }
    }
}
