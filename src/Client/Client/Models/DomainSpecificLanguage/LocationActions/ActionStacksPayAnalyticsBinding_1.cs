// PORTED_CLASS: Client.Models.DomainSpecificLanguage.LocationActions.ActionStacksPayAnalyticsBinding`1
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Users.LocationObject;

namespace Client.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class ActionStacksPayAnalyticsBinding<TAnalyticsDescription> : IActionStacksPayAnalyticsBinding
    {
        private readonly Func<IDictionary<string, object>, TAnalyticsDescription> _parse;
        private readonly Func<BattleContext, ILocationObject, IPrice, TAnalyticsDescription, bool> _send;

        // PORTED_RVA: 0x8488fa8
        public ActionStacksPayAnalyticsBinding(
            Func<IDictionary<string, object>, TAnalyticsDescription> parse,
            Func<BattleContext, ILocationObject, IPrice, TAnalyticsDescription, bool> send)
        {
            _parse = parse;
            _send = send;
        }

        // PORTED_RVA: 0x8488fec
        public bool TrySend(BattleContext context, ILocationObject locationObject, IPrice price, IDictionary<string, object> analyticsNode)
        {
            if (analyticsNode.Count == 0)
            {
                return false;
            }
            return _send(context, locationObject, price, _parse(analyticsNode));
        }
    }
}
