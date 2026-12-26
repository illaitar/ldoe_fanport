// PORTED_CLASS: Client.Models.Filters.PushoutAvatars.AllAvatarsPushOutFilter
using Assets.Core.Models.Avatar;

namespace Client.Models.Filters.PushoutAvatars
{
    public class AllAvatarsPushOutFilter : IPushOutAvatarsFilter
    {
        public static AllAvatarsPushOutFilter Instance { get; } = new AllAvatarsPushOutFilter();

        // PORTED_RVA: 0x4c705a8
        private AllAvatarsPushOutFilter()
        {
        }

        // PORTED_RVA: 0x4c705b0
        public bool CheckAvatarByFilter(AvatarDescription avatar)
        {
            return true;
        }
    }
}
