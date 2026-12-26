// PORTED_CLASS: Assets.ThirdParty.IDFAPlugin.IdfaController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.PlatformDependencySystems.Gallery;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.ThirdParty.IDFAPlugin
{
    public class IdfaController : BaseCoreController
    {
        private readonly GameManager _gameManager;
        private IReward _acceptReward;
        private IReward _cancelReward;
        private Player _player;
        private IosNativeCallbacks _callbacks;

        // PORTED_RVA: 0x53cedd8
        public IdfaController(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        // PORTED_RVA: 0x53cee08
        protected override void OnActivate()
        {
            IDictionary<string, object> paramsNode = _gameManager.References.ContentViews["idfa_dialog"].ParamsNode;
            string acceptRewardId = paramsNode.GetString("accept_idfa_reward", "");
            string cancelRewardId = paramsNode.GetString("cancel_idfa_reward", "");
            _acceptReward = _gameManager.References.Rewards[acceptRewardId].Reward;
            _cancelReward = _gameManager.References.Rewards[cancelRewardId].Reward;
            _player = _gameManager.Player;
            _callbacks = _gameManager.IosNativeCallbacks;
            _callbacks.OnAuthorizedIdfa += OnAuthorizedIdfa;
            _callbacks.OnErrorIdfa += OnErrorIdfa;
            _player.Context.ModelView.IdfaModel.OnShow += ShowNativeWindow;
        }

        // PORTED_RVA: 0x53cf248
        protected override void OnDeactivate()
        {
            _callbacks.OnAuthorizedIdfa -= OnAuthorizedIdfa;
            _callbacks.OnErrorIdfa -= OnErrorIdfa;
            _player.Context.ModelView.IdfaModel.OnShow -= ShowNativeWindow;
        }

        // PORTED_RVA: 0x53cf418
        private void ShowNativeWindow()
        {
        }

        // PORTED_RVA: 0x53cf420
        private void OnAuthorizedIdfa()
        {
            _acceptReward.Award(_player, null);
        }

        // PORTED_RVA: 0x53cf4d0
        private void OnErrorIdfa()
        {
            _cancelReward.Award(_player, null);
        }
    }
}
