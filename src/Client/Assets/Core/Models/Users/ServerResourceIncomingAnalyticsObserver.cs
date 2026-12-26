// PORTED_CLASS: Assets.Core.Models.Users.ServerResourceIncomingAnalyticsObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Property;
using Models.HybridActions;
using Models.Model.Analytics;

namespace Assets.Core.Models.Users
{
    public class ServerResourceIncomingAnalyticsObserver : BaseCoreController
    {
        private readonly IServerCommandModel _commandModel;
        private readonly EntityContext _context;
        private readonly AnalyticsResourceHistoryContainer _serverPointsContainer;
        private readonly ServerResourceHistoryContainer _clientPointsContainer;

        // PORTED_RVA: 0x5f701d4
        public ServerResourceIncomingAnalyticsObserver(EntityContext context)
        {
            _context = context;
            _commandModel = _context.Player.ServerCommandModel;
            _serverPointsContainer = _context.SyncModels.UserEntities.UserEntity.AnalyticsResourceHistoryContainer;
            _clientPointsContainer = _context.Player.ServerResourceHistoryContainer;
        }

        // PORTED_RVA: 0x5f703ec
        protected override void OnActivate()
        {
            TryToSendAnalytics();
            Attach();
        }

        // PORTED_RVA: 0x5f70770
        private void OnSyncUpdated()
        {
            TryToSendAnalytics();
        }

        // PORTED_RVA: 0x5f70404
        private void TryToSendAnalytics()
        {
            IEnumerable<string> allServerPoints = _serverPointsContainer
                .GetProperties<ResourceStoryPointModel>()
                .Select(serverPoint => serverPoint.Id);
            ValueTuple<string, string, string, string, string, long>[] newClientPoints = _serverPointsContainer
                .GetProperties<ResourceStoryPointModel>()
                .Where(serverPoint => !_clientPointsContainer.Contains(serverPoint.Id))
                .Select(GetPointData)
                .ToArray();
            _clientPointsContainer.Add(allServerPoints);
            SendAnalytics(newClientPoints);
            RemoveExpiredClientPoints(allServerPoints);
            SendRequestToDeletePointsOnServer();
        }

        // PORTED_RVA: 0x5f70774
        private void SendAnalytics(IEnumerable<ValueTuple<string, string, string, string, string, long>> newClientPoints)
        {
            foreach (ValueTuple<string, string, string, string, string, long> point in newClientPoints)
            {
                _context.AnalyticsManager.CustomTrack(true, true, point.Item2, point.Item3, point.Item4, (int)point.Item6, point.Item5);
            }
        }

        // PORTED_RVA: 0x5f70a48
        private void RemoveExpiredClientPoints(IEnumerable<string> allServerPoints)
        {
            foreach (string point in _clientPointsContainer.Points.Except(allServerPoints).ToArray())
            {
                _clientPointsContainer.Remove(point);
            }
        }

        // PORTED_RVA: 0x5f70bcc
        private void SendRequestToDeletePointsOnServer()
        {
            if (_clientPointsContainer.Count == 0)
            {
                return;
            }
            List<object> guidList = _clientPointsContainer.Points.Cast<object>().ToList();
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                ["guid_list"] = guidList
            };
            HybridActionContext actionContext = new HybridActionContext(
                ServerHybridActionsIds.RemoveIncrementResourceAnalyticsTrack,
                EmptyRaw.Default,
                args,
                string.Empty,
                string.Empty);
            _commandModel.AddAction(new InvokeServerHybridActionCommand(_context.Player, actionContext));
        }

        // PORTED_RVA: 0x5f70e60
        private static ValueTuple<string, string, string, string, string, long> GetPointData(ResourceStoryPointModel point)
        {
            (_, StringProperty resourceProp) = point.GetProperty<StringProperty>("resource");
            (_, StringProperty sourceProp) = point.GetProperty<StringProperty>("source");
            (_, StringProperty sourceSpecificProp) = point.GetProperty<StringProperty>("source_specific");
            (_, StringProperty subLabelProp) = point.GetProperty<StringProperty>("sub_label");
            (_, LongProperty valueProp) = point.GetProperty<LongProperty>("value");
            return (
                point.Id,
                resourceProp.Value,
                sourceProp.Value,
                sourceSpecificProp.Value,
                subLabelProp.Value ?? string.Empty,
                valueProp.Value
            );
        }

        // PORTED_RVA: 0x5f706e0
        private void Attach()
        {
            _serverPointsContainer.Updated += OnSyncUpdated;
        }

        // PORTED_RVA: 0x5f71044
        private void Detach()
        {
            _serverPointsContainer.Updated -= OnSyncUpdated;
        }

        // PORTED_RVA: 0x5f710d4
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
