// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEvent
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class GlobalMapEvent : global::Assets.Core.Models.Identified.Identified, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEvent, global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject, global::Assets.Core.Models.Identified.IIdentified
    {
        private double _ts;
        private double _startTs;
        private double _pauseDeltaTime;
        private readonly global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription _description;
        private global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription _mapLocationDescription;

        // PORTED_RVA: 0x4847ff8
        // PORTED_RVA: 0x4848094
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventTsChanged TsChanged;

        // PORTED_RVA: 0x4848130
        // PORTED_RVA: 0x48481cc
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventChangeHandler Changed;

        // PORTED_RVA: 0x4848268
        // PORTED_RVA: 0x4848304
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventTimeHandler Started;

        // PORTED_RVA: 0x48483a0
        // PORTED_RVA: 0x484843c
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventHandler Ended;

        // PORTED_RVA: 0x48484d8
        // PORTED_RVA: 0x4848574
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventTimeHandler Paused;

        // PORTED_RVA: 0x4848610
        // PORTED_RVA: 0x48486ac
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventHandler Resumed;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x4847ff0
            get => true;
        }

        // PORTED_RVA: 0x4848748
        // PORTED_RVA: 0x4848750
        public string Name { get; private set; }

        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription Description
        {
            // PORTED_RVA: 0x4848758
            get => _description;
        }

        // PORTED_RVA: 0x4848760
        // PORTED_RVA: 0x4848768
        public string MapLocationId { get; private set; }

        // PORTED_RVA: 0x4848770
        // PORTED_RVA: 0x4848778
        public string MapLocationType { get; private set; }

        public double Ts
        {
            // PORTED_RVA: 0x4848780
            get => _ts;
        }

        public double StartTs
        {
            // PORTED_RVA: 0x4848788
            get => _startTs;
        }

        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription MapLocation
        {
            // PORTED_RVA: 0x4848790
            get => _mapLocationDescription;
        }

        // PORTED_RVA: 0x4848798
        // PORTED_RVA: 0x48487a0
        public int Level { get; private set; }

        public double PauseDeltaTime
        {
            // PORTED_RVA: 0x48487a8
            get => _pauseDeltaTime;
        }

        public bool IsPaused
        {
            // PORTED_RVA: 0x48487b0
            get => _pauseDeltaTime > 0.0;
        }

        public bool IsVisible
        {
            // PORTED_RVA: 0x48487c0
            get => IsPaused || TsNow <= _ts;
        }

        private static double TsNow
        {
            // PORTED_RVA: 0x48487f4
            get => global::Assets.Core.Manager.GameManager.Instance.TsNow.Now;
        }

        // PORTED_RVA: 0x48488cc
        public GlobalMapEvent(string id, global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription globalMapDescription, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription description, global::System.Collections.Generic.IDictionary<string, object> initNode)
            : base(id)
        {
            _description = description;
            _ts = initNode.GetDouble("ts", 0.0);
            _pauseDeltaTime = initNode.GetDouble("pause_delta_time", 0.0);
            Name = initNode.GetString("name", "");
            Level = initNode.GetInt("level", 0);
            string mapLocationId = initNode.GetString("map_location_id", "");
            if (mapLocationId != string.Empty)
            {
                _mapLocationDescription = globalMapDescription.Locations[mapLocationId];
                CacheMapLocationParameters(mapLocationId, _mapLocationDescription.Type);
            }
        }

        // PORTED_RVA: 0x4848af0
        private void CacheMapLocationParameters(string mapLocationId, string mapLocationType)
        {
            MapLocationId = mapLocationId;
            MapLocationType = mapLocationType;
        }

        // PORTED_RVA: 0x4848b20
        public void Update(global::Assets.Core.Models.Entity.IEntity player)
        {
            if (!IsPaused && TsNow >= _ts && _ts > 0.0)
            {
                Complete(player);
            }
        }

        // PORTED_RVA: 0x4848b74
        public void Complete(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddDouble("event_end_ts", _ts);
            _startTs = 0.0;
            _pauseDeltaTime = 0.0;
            _ts = -1.0;
            _description.CompletePlayerReward.Award(player, arguments);
            if (_mapLocationDescription != null)
            {
                player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map").MapPoints.FreeLocation(_mapLocationDescription);
                global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation = _mapLocationDescription;
                _mapLocationDescription = null;
                CallEnded(mapLocation);
            }
        }

        // PORTED_RVA: 0x4848f28
        public void Pause(double ts)
        {
            double delta = _ts - ts;
            _pauseDeltaTime = delta > 0.0 ? delta : 1.0;
            CallPaused(_mapLocationDescription, _pauseDeltaTime);
        }

        // PORTED_RVA: 0x4848fa4
        public void Resume()
        {
            _ts = TsNow + _pauseDeltaTime;
            _pauseDeltaTime = 0.0;
            CallResumed(_mapLocationDescription);
        }

        // PORTED_RVA: 0x4849020
        public bool Check(global::Assets.Core.Models.Entity.IEntity player)
        {
            if (IsPaused || TsNow <= _ts)
            {
                return false;
            }
            return _description.Check(player);
        }

        // PORTED_RVA: 0x48490f8
        public void Set(global::Assets.Core.Models.Entity.IEntity player, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation, double duration, int level)
        {
            _mapLocationDescription = mapLocation;
            _pauseDeltaTime = 0.0;
            Level = level;
            double now = TsNow;
            _ts = now + duration;
            _startTs = now;
            CacheMapLocationParameters(mapLocation.Id, mapLocation.Type);
            _description.PlayerReward.Award(player, null);
            CallStarted(_mapLocationDescription, _ts);
        }

        // PORTED_RVA: 0x48492ec
        public void SetName(string name)
        {
            Name = name;
            CallChanged();
        }

        // PORTED_RVA: 0x4849358
        public void SetTs(double duration)
        {
            _ts = TsNow + duration;
            if (IsPaused)
            {
                _pauseDeltaTime = duration;
            }
            CallTsChanged();
        }

        // PORTED_RVA: 0x48493e0
        public bool CanShow()
        {
            if (!_description.ShowOnce)
            {
                return true;
            }
            return global::Utils.LdoePlayerPrefs.GetInt("global_map_event_" + Id + "_shown", 0) == 0;
        }

        // PORTED_RVA: 0x4849514
        public void SetShown()
        {
            if (!_description.ShowOnce)
            {
                return;
            }
            global::Utils.LdoePlayerPrefs.SetInt("global_map_event_" + Id + "_shown", 1);
        }

        // PORTED_RVA: 0x484929c
        private void CallStarted(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation, double ts)
        {
            Started?.Invoke(this, mapLocation, ts);
            CallChanged();
        }

        // PORTED_RVA: 0x4848ed8
        private void CallEnded(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation)
        {
            Ended?.Invoke(this, mapLocation);
            CallChanged();
        }

        // PORTED_RVA: 0x4848f54
        private void CallPaused(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation, double ts)
        {
            Paused?.Invoke(this, mapLocation, ts);
            CallChanged();
        }

        // PORTED_RVA: 0x4848fd0
        private void CallResumed(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocation)
        {
            Resumed?.Invoke(this, mapLocation);
            CallChanged();
        }

        // PORTED_RVA: 0x4849338
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x4849394
        private void CallTsChanged()
        {
            TsChanged?.Invoke(this);
            CallChanged();
        }

        // PORTED_RVA: 0x4849640
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("pause_delta_time", _pauseDeltaTime);
            if (_mapLocationDescription != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("map_location_id", _mapLocationDescription.Id);
            }
            writer.NextValue();
            writer.WriteKeyValue("level", Level);
            writer.NextValue();
            writer.WriteKeyValue("name", Name);
            writer.WriteDictionaryEnd();
        }
    }
}
