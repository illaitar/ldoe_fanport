using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.UI.Common.TimerView.Timers
{
    public sealed class ResourceTimer : ITimer
    {
        private readonly Player _player;
        private readonly IResource _resource;

        // PORTED_RVA: 0x53e47a8
        public ResourceTimer(Player player, IResource resource)
        {
            _player = player;
            _resource = resource;
        }

        // PORTED_RVA: 0x53e47ec
        public double GetTime()
        {
            return _resource.GetAmount() - _player.Context.TsNow.Now;
        }
    }
}
