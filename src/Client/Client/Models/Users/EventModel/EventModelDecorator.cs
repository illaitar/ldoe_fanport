// PORTED_CLASS: Client.Models.Users.EventModel.EventModelDecorator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Models.Model.GlobalTimers;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelDecorator : IPlayerStorageItem
    {
        private readonly EventModelRuleDescription _rule;
        private readonly Player _player;
        private int _version;
        private double _lastActivityTs;

        // PORTED_RVA: 0x4a22140
        // PORTED_RVA: 0x4a221f0
        public event Action<IPlayerStorageItem> Changed;

        // PORTED_RVA: 0x4a222a0
        public string Id { get; }

        // PORTED_RVA: 0x4a222a8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4a222b0
        public IEventModel Model { get; }

        // PORTED_RVA: 0x4a222b8
        // PORTED_RVA: 0x4a222c0
        public bool Activated { get; private set; }

        // PORTED_RVA: 0x4a222c8
        // PORTED_RVA: 0x4a222d0
        public bool Inited { get; private set; }

        // PORTED_RVA: 0x4a222d8
        public EventModelDecorator(string id, Player player, IDictionary<string, object> initNode, EventModelRuleDescription rule)
        {
            Id = id;
            _player = player;
            _rule = rule;
            _version = initNode.GetInt("version", -1);
            _lastActivityTs = initNode.GetDouble("last_activity_ts", 0.0);
            Model = _rule.CreateModel(_player, initNode.TryGetNode("model"));
            Activated = !CheckResetByVersion(_version, _rule) && initNode.GetBool("activated", false);
        }

        // PORTED_RVA: 0x4a2251c
        private static bool CheckResetByVersion(int version, EventModelRuleDescription rule)
        {
            return version < rule.Version;
        }

        // PORTED_RVA: 0x4a22538
        private bool CheckResetByExpiredTimer()
        {
            if (_lastActivityTs <= 0.0)
            {
                return false;
            }
            if (_rule.AvailabilityProvider.GlobalTimer == null)
            {
                return false;
            }
            string globalTimerId = _rule.AvailabilityProvider.GetGlobalTimerId(Id);
            IGlobalTimer globalTimer = _player.Context.GlobalTimersModelView.GlobalTimers[globalTimerId];
            if (globalTimer.IsPending())
            {
                return false;
            }
            return _lastActivityTs < globalTimer.BeginTs.TotalSeconds + globalTimer.Duration.TotalSeconds * globalTimer.GetNowPeriodsCount();
        }

        // PORTED_RVA: 0x4a22904
        public void Init()
        {
            if (Inited)
            {
                return;
            }
            if (CheckResetByVersion(_version, _rule) || CheckResetByExpiredTimer())
            {
                _version = _rule.Version;
                Model.Reset();
            }
            Model.Init();
            Activated = true;
            Inited = true;
            Model.Changed += CallChanged;
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x4a22bbc
        public void Dispose()
        {
            if (Inited)
            {
                Activated = false;
                Model.Changed -= CallChanged;
            }
            else
            {
                if (!Activated && !Model.HasLeftoverState)
                {
                    return;
                }
                Activated = false;
            }
            Model.Dispose();
            Inited = false;
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x4a22b98
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x4a22e3c
        public void Serialize(ISerializeWriter writer)
        {
            if (Activated)
            {
                _lastActivityTs = _player.TimeNow;
            }
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("version", _version);
            writer.NextValue();
            writer.WriteKeyValue("activated", Activated);
            writer.NextValue();
            writer.WriteKeyValue("last_activity_ts", _lastActivityTs);
            writer.NextValue();
            writer.WriteKeyValue("model", Model);
            writer.WriteDictionaryEnd();
        }
    }
}
