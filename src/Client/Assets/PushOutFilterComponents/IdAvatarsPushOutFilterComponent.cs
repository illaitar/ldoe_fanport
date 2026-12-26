// PORTED_CLASS: Assets.PushOutFilterComponents.IdAvatarsPushOutFilterComponent
using Client.Models.Filters.PushoutAvatars;
using UnityEngine;

namespace Assets.PushOutFilterComponents
{
    public class IdAvatarsPushOutFilterComponent : BaseAvatarsPushOutFilterComponent
    {
        [SerializeField]
        private string[] _avatarIds;
        [SerializeField]
        private bool _include;

        // PORTED_RVA: 0x53e2c3c
        protected override IPushOutAvatarsFilter BuildPushOutFilter()
        {
            return new IdAvatarsPushOutFilter(_avatarIds, _include);
        }

        // PORTED_RVA: 0x53e2ca4
        public IdAvatarsPushOutFilterComponent()
        {
        }
    }
}
