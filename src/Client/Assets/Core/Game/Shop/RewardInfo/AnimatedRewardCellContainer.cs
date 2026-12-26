// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AnimatedRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class AnimatedRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private Animation _startAnimation;
        [SerializeField]
        private Localize _titleLocalize;
        [SerializeField]
        private Localize _rareTitleTerm;
        [SerializeField]
        private StateElementBase _rareTitleState;

        // PORTED_RVA: 0x48c429c
        public Animation StartAnimation => _startAnimation;

        // PORTED_RVA: 0x48c42a4
        public Localize TitleLocalize => _titleLocalize;

        // PORTED_RVA: 0x48c42ac
        public StateElementBase RareTitleState => _rareTitleState;

        // PORTED_RVA: 0x48c42b4
        public Localize RareTitleTerm => _rareTitleTerm;

        // PORTED_RVA: 0x48c42bc
        public AnimatedRewardCellContainer()
        {
        }
    }
}
