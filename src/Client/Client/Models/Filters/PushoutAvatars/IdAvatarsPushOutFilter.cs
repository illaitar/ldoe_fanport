// PORTED_CLASS: Client.Models.Filters.PushoutAvatars.IdAvatarsPushOutFilter
using System.Collections.Generic;
using Assets.Core.Models.Avatar;

namespace Client.Models.Filters.PushoutAvatars
{
    public class IdAvatarsPushOutFilter : IPushOutAvatarsFilter
    {
        private bool _include;
        private HashSet<string> _avatarsFilter;

        // PORTED_RVA: 0x4c70620
        public IdAvatarsPushOutFilter(IEnumerable<string> avatarIds, bool include)
        {
            _include = include;
            _avatarsFilter = new HashSet<string>(avatarIds);
        }

        // PORTED_RVA: 0x4c706c4
        public bool CheckAvatarByFilter(AvatarDescription avatar)
        {
            return _include == _avatarsFilter.Contains(avatar.Id);
        }
    }
}
