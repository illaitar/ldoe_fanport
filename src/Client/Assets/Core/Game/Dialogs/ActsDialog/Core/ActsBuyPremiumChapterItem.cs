// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsBuyPremiumChapterItem
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsBuyPremiumChapterItem : ControllerBase
    {
        [SerializeField]
        private ActsBuyPremiumChapterItemContainer _container;
        private GameManager _manager;
        private IEnumerable<IReward> _rewards;
        private List<RewardCell> _rewardsView;

        // PORTED_RVA: 0x52e84d8
        public void Init(GameManager manager, IEnumerable<IReward> rewards, string titleTerm, string descriptionTerm, bool hasAccess)
        {
            _manager = manager;
            _rewards = rewards;
            _container.SetLabel(LocalizationManager.GetTranslation(titleTerm));
            _container.SetName(LocalizationManager.GetTranslation(descriptionTerm));
            _container.SetState(hasAccess ? 1 : 0);
        }

        // PORTED_RVA: 0x52e8674
        public void Draw()
        {
            DrawRewardsView();
        }

        // PORTED_RVA: 0x52e8678
        private void DrawRewardsView()
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab_ActsBuyPremiumCell");
            foreach (IReward reward in _rewards)
            {
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, new object[] { _manager, reward });
                foreach (SingleRewardInfo info in global::RewardInfoCalculator.GetInfo(rewardInfo, false))
                {
                    GameObject instance = Object.Instantiate(prefab, _container.RewardsRoot);
                    RewardCell cell = instance.GetComponent<RewardCell>();
                    cell.Init(_manager, info);
                    cell.Draw();
                    _rewardsView.Add(cell);
                }
            }
        }

        // PORTED_RVA: 0x52e9090
        private void InnerDispose()
        {
            foreach (RewardCell cell in _rewardsView)
            {
                cell.Dispose();
                Object.Destroy(cell.gameObject);
            }

            _rewardsView.Clear();
        }

        // PORTED_RVA: 0x52e9244
        public override void Dispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x52e9248
        public ActsBuyPremiumChapterItem()
        {
            _rewardsView = new List<RewardCell>();
        }
    }
}
