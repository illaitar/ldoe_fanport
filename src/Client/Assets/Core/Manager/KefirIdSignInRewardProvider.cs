// PORTED_CLASS: Assets.Core.Manager.KefirIdSignInRewardProvider
using Client.Auth.Service;
using Client.Auth.Session;

namespace Assets.Core.Manager
{
    public class KefirIdSignInRewardProvider
    {
        private const string LinkRewardId = "reward_for_login_window";
        private const string SignInRewardId = "reward_for_login";
        private readonly GameManager _manager;
        private bool _signInRewardPending;

        // PORTED_RVA: 0x57af9d0
        public KefirIdSignInRewardProvider(GameManager manager)
        {
            _manager = manager;
            _manager.GameSessionManager.SessionOpened += OnSessionOpened;
            _manager.GameSessionManager.Linked += OnLinked;
        }

        // PORTED_RVA: 0x57afbb8
        public void AwardPendingSignInReward()
        {
            if (!_signInRewardPending)
            {
                return;
            }

            _signInRewardPending = false;
            Award(SignInRewardId);
        }

        // PORTED_RVA: 0x57afe78
        private void OnSessionOpened(IGameSession session)
        {
            SessionOpening opening = session.Opening;
            if (opening.IsSignIn)
            {
                _signInRewardPending = opening.Source == TokenSource.KefirId && opening.NewAccount;
            }
        }

        // PORTED_RVA: 0x57aff5c
        private void OnLinked()
        {
            Award(LinkRewardId);
        }

        // PORTED_RVA: 0x57afc18
        private void Award(string rewardId)
        {
            _manager.References.Rewards[rewardId].Reward.Award(_manager.Player, _manager.Player.Context.Arguments);
        }
    }
}
