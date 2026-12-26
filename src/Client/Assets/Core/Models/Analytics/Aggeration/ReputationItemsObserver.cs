// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.ReputationItemsObserver
using Assets.Core.Manager;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class ReputationItemsObserver : ILocationAggregationAnalyticsObserver
    {
        private readonly GameManager _manager;
        private ReputationItemsListenerState _listenerState;

        // PORTED_RVA: 0x5f59094
        public ReputationItemsObserver(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5f590c4
        public void ArrivedToLocation()
        {
            if (_listenerState != null)
            {
                return;
            }
            string converterId = GetConverterId(_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id);
            _listenerState = new ReputationItemsListenerState(_manager, converterId);
            _listenerState.ArrivedToLocation();
        }

        // PORTED_RVA: 0x5f59198
        private string GetConverterId(string locationId)
        {
            if (_manager.References.Analytics.ReputationItemConverters.TryGetValue(locationId, out string converterId)
                && _manager.References.StackToResourceExchanges.ContainsKey(converterId))
            {
                return converterId;
            }
            return "exploration_event_exchange_dialog_converter";
        }

        // PORTED_RVA: 0x5f59284
        public void LeftLocation()
        {
            if (_listenerState == null)
            {
                return;
            }
            _listenerState.LeftLocation();
            _listenerState = null;
        }

        // PORTED_RVA: 0x5f592b4
        public void Dispose()
        {
            LeftLocation();
        }
    }
}
