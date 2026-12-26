// PORTED_CLASS: Assets.Core.Models.Challenges.ChallengeProgressObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Challenges
{
    public class ChallengeProgressObserver
    {
        private readonly IResource _resource;
        private readonly SingleChallenge _challenge;

        // PORTED_RVA: 0x5e5e86c
        public ChallengeProgressObserver(EntityContext context)
        {
            _challenge = context.Player.SingleChallenges.Challenge;
            _resource = context.Player.Resources[_challenge.Quest.ResourceId];
        }

        // PORTED_RVA: 0x5e5e984
        public void Init()
        {
            _resource.AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x5e5ea74
        private void OnResourceAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            _challenge.Update();
        }

        // PORTED_RVA: 0x5e5eae0
        public void Dispose()
        {
            _resource.AmountChanged -= OnResourceAmountChanged;
        }
    }
}
