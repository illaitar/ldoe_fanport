// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AnimatedRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class AnimatedRewardCell : RewardCell
    {
        private AnimatedRewardCellContainer _animatedContainer;
        private RarityTermsDescription _rarityTerms;

        // PORTED_RVA: 0x48c3f70
        public float GlowAnimationTime => _animatedContainer.StartAnimation.clip.length;

        // PORTED_RVA: 0x48c3fa0
        protected override void OnInit()
        {
            _animatedContainer = _container as AnimatedRewardCellContainer;
            _rarityTerms = _manager.References.RarityTerms;
        }

        // PORTED_RVA: 0x48c4088
        protected override void OnDraw()
        {
            _animatedContainer.StartAnimation.Play();
            _animatedContainer.TitleLocalize.SetTerm(_info.Name);
            _animatedContainer.RareTitleState.State = _info.Rarity;
            string rareTerm = _info.Rarity < _rarityTerms.TermsPerRarity.Count
                ? _rarityTerms.TermsPerRarity[_info.Rarity]
                : _rarityTerms.DefaultRarityTerm;
            _animatedContainer.RareTitleTerm.SetTerm(rareTerm);
        }

        // PORTED_RVA: 0x48c4270
        protected override void OnHide()
        {
            _animatedContainer.StartAnimation.Stop();
        }

        // PORTED_RVA: 0x48c4294
        public AnimatedRewardCell()
        {
        }
    }
}
