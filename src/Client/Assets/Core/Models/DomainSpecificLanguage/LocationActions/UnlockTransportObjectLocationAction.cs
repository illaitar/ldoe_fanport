// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UnlockTransportObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UnlockTransportObjectLocationAction : UnlockLootObjectLocationAction
    {
        // PORTED_RVA: 0x45becf4
        public UnlockTransportObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45becf8
        protected override void OnStart()
        {
            TransportModel transport = (TransportModel)_target;
            LocationModel location = _context.LocationModel;
            string trigger = transport.SpawnDescription?.Item2 ?? location.TransportsToSpawn.GetValueOrDefault(transport.Id).Item2;
            if (!string.IsNullOrEmpty(trigger))
            {
                location.SetTrigger(trigger, true);
            }
            base.OnStart();
        }
    }
}
