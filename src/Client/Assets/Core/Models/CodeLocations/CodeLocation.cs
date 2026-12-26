// PORTED_CLASS: Assets.Core.Models.CodeLocations.CodeLocation
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.CodeLocations
{
    public class CodeLocation : ICodeLocation, ISerializableObject
    {
        public Action<bool> OnUnlocked;
        public Action LastEnterTsChanged;
        private double _lastEnterTs;
        private Dictionary<string, object> _dictionary;

        // PORTED_RVA: 0x5e36664
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e3666c
        public ICodeLocationDescription Description { get; private set; }

        // PORTED_RVA: 0x5e3667c
        public CodeLocation(ICodeLocationDescription description, IDictionary<string, object> initNode)
        {
            _dictionary = new Dictionary<string, object>();
            Description = description;
            _lastEnterTs = initNode.GetDouble("ts");
        }

        // PORTED_RVA: 0x5e36754
        public void Enter(List<int> code, IEntity player)
        {
            if (!CheckCode(code))
            {
                return;
            }
            SetLastEnterTs(player.Context.TsNow.Now);
            Description.EnterReward.Award(player);
            GlobalMapModel globalMap = GameManager.Instance.LocationsManager.GlobalMap;
            foreach (int level in Description.Levels)
            {
                if (globalMap.LocationAlive(Description.GlobalMapLocation, level))
                {
                    globalMap.TryToFreeLocation(Description.GlobalMapLocation, level, true, true);
                }
            }
            OnUnlocked?.Invoke(true);
        }

        // PORTED_RVA: 0x5e36d74
        public void SetLastEnterTs(double value)
        {
            _lastEnterTs = value;
            LastEnterTsChanged?.Invoke();
        }

        // PORTED_RVA: 0x5e36d94
        public double GetUnlockedTime()
        {
            return _lastEnterTs + Description.Period;
        }

        // PORTED_RVA: 0x5e36e50
        public bool CheckUnlocked()
        {
            return GameManager.Instance.TsNow.Now < GetUnlockedTime();
        }

        // PORTED_RVA: 0x5e36fcc
        public List<int> GetActualCode()
        {
            return GenerateCode(GetActualPeriod());
        }

        // PORTED_RVA: 0x5e36c8c
        public bool CheckCode(List<int> code)
        {
            List<int> actualCode = GenerateCode(GetActualPeriod());
            if (code.Count != actualCode.Count)
            {
                return false;
            }
            for (int i = 0; i < actualCode.Count; i++)
            {
                if (actualCode[i] != code[i])
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5e372d4
        public bool CheckReceiver(Player player)
        {
            long sum = ComputeSumFromString(player.Id);
            long period = GetActualPeriod();
            double value = Rand(period + sum);
            return value > 1.0 - Description.ReceiverProbability;
        }

        // PORTED_RVA: 0x5e373bc
        private long ComputeSumFromString(string code)
        {
            long sum = 0;
            for (int i = 0; i < code.Length; i++)
            {
                sum += code[i];
            }
            return sum;
        }

        // PORTED_RVA: 0x5e37124
        private List<int> GenerateCode(long seed)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < Description.CodeLength; i++)
            {
                result.Add((int)(Rand(seed + i * i) * 10.0));
            }
            return result;
        }

        // PORTED_RVA: 0x5e37420
        private double Rand(long seed)
        {
            return ((long)(Math.Sin(seed) * 4294967296.0) & 0xffff) / 65536.0;
        }

        // PORTED_RVA: 0x5e36fe8
        public long GetActualPeriod()
        {
            long ticks = DateTime.Now.ToUniversalTime().Ticks;
            return (ticks - 621355968000000000L) / 10000000L / Description.Period;
        }

        // PORTED_RVA: 0x5e374a4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("ts", _lastEnterTs);
            writer.WriteDictionaryEnd();
        }
    }
}
