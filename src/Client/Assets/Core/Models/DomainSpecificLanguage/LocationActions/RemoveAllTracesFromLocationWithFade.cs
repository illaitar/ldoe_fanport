// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RemoveAllTracesFromLocationWithFade
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RemoveAllTracesFromLocationWithFade : LocationObjectAction<RemoveAllTracesFromLocationWithFadeDescription>
    {
        private double _fadeDuration;
        private double _fadeRate;
        private double _elapsedTime;
        private double _remainingAlpha;

        // PORTED_RVA: 0x4595758
        // PORTED_RVA: 0x4595808
        public event Action<double> Lerp;

        // PORTED_RVA: 0x45958b8
        public RemoveAllTracesFromLocationWithFade(
            RemoveAllTracesFromLocationWithFadeDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4595930
        protected override void OnInit()
        {
            _fadeDuration = Description.FadeDuration.Generate(_context.Player, _context.StandardArguments);
            _remainingAlpha = 1d;
            _fadeRate = 1d / _fadeDuration;
        }

        // PORTED_RVA: 0x4595a24
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            double delta = Math.Min(_fadeRate * deltaTime, _remainingAlpha);
            _remainingAlpha -= delta;
            Lerp?.Invoke(delta);
            if (_elapsedTime >= _fadeDuration)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4595b0c
        protected override void Disposed()
        {
        }
    }
}
