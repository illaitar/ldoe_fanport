// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.WeaponTimeInventoryStack
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Identified;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class WeaponTimeInventoryStack : WeaponInventoryStack, IWeaponTimeInventoryStack, IDurabilityInventoryStack, IInventoryStack, IIdentified, ITyped, ISerializableObject
    {
        public readonly double StartTime;
        private readonly DoublePrivate _ts;
        private readonly DoublePrivate _restartTime;

        // PORTED_RVA: 0x5da7710, 0x5da7718
        public double EndTime { get; private set; }

        // PORTED_RVA: 0x5da7720
        public double Time => _ts.GetValue();

        // PORTED_RVA: 0x5da7738
        public WeaponTimeInventoryStackDescription WeaponTimeDescription => (WeaponTimeInventoryStackDescription)Description;

        // PORTED_RVA: 0x5da77bc
        public WeaponTimeInventoryStack(string id, WeaponTimeInventoryStackDescription description, IDictionary<string, object> initNode)
            : this(id, description, initNode, GameManager.Instance.TsNow, References.Instance)
        {
        }

        // PORTED_RVA: 0x5da7890
        public WeaponTimeInventoryStack(string id, WeaponTimeInventoryStackDescription description, IDictionary<string, object> initNode, ITsNow tsNow, IClientReferences references)
            : base(id, description, initNode, references)
        {
            _ts = new DoublePrivate(initNode.GetDouble("ts", tsNow.Now + description.Time));
            _restartTime = new DoublePrivate(initNode.GetDouble("restart_time", 0.0));
            StartTime = _ts.GetValue() - description.Time;
            EndTime = _ts.GetValue();
        }

        // PORTED_RVA: 0x5da7a6c
        public override int ChangeDurability(int diff)
        {
            return 0;
        }

        // PORTED_RVA: 0x5da7a74
        protected override void OnWeaponSerialize(ISerializeWriter writer)
        {
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts.GetValue());
            if (_restartTime.GetValue() != 0.0)
            {
                writer.NextValue();
                writer.WriteKeyValue("restart_time", _restartTime.GetValue());
            }
        }

        // PORTED_RVA: 0x5da7cd0
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            IDictionary<string, object> node = base.GetCloneRawNode();
            node["ts"] = _ts.GetValue();
            if (_restartTime.GetValue() != 0.0)
            {
                node["restart_time"] = _restartTime.GetValue();
            }
            return node;
        }

        // PORTED_RVA: 0x5da7e9c
        public void SetServerRestartTime(double restartTimeSeconds, double now)
        {
            if (now < EndTime && Math.Max(EndTime - restartTimeSeconds, 0.0) > 0.0)
            {
                _restartTime.SetValue(restartTimeSeconds);
            }
        }

        // PORTED_RVA: 0x5da7f50
        public void ConsumeRestartTime(double now, long serverStartedAt, double additionalCompensation)
        {
            double restartTime = _restartTime.GetValue();
            if (restartTime <= 0.0)
            {
                return;
            }
            double downtime = Math.Max(serverStartedAt * 0.001 - restartTime, 0.0);
            double remaining = Math.Max(EndTime - restartTime, 0.0);
            double compensation = Math.Min(downtime, remaining);
            double newEndTime = Math.Min(compensation + additionalCompensation + EndTime, WeaponTimeDescription.Time + now);
            _ts.SetValue(newEndTime);
            EndTime = newEndTime;
            _restartTime.SetValue(0.0);
        }

        // PORTED_RVA: 0x5da8090
        public bool HasRestartTime()
        {
            return _restartTime.GetValue() != 0.0;
        }
    }
}
