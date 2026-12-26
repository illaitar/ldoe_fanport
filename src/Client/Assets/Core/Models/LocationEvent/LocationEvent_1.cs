// PORTED_CLASS: Assets.Core.Models.LocationEvent.LocationEvent`1
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.Common;
using Common.ReactCore;

namespace Assets.Core.Models.LocationEvent
{
    public abstract class LocationEvent<T> : BaseCoreController, ILocationEvent, IController, IUpdated where T : ILocationEventDescription
    {
        protected readonly Player _player;
        protected readonly LocationModel _location;
        protected readonly T _description;
        protected readonly global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x7458878
        protected LocationEvent(Player player, LocationModel location, T description)
        {
            _player = player;
            _location = location;
            _description = description;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("player", player);
            _arguments.Set<IEntity>("location", location);
        }

        // PORTED_RVA: 0x745898c
        protected override void OnActivate()
        {
        }

        public abstract void Update(double deltaTime);

        // PORTED_RVA: 0x7458990
        protected override void OnDeactivate()
        {
        }
    }
}
