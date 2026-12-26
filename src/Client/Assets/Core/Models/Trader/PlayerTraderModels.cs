// PORTED_CLASS: Assets.Core.Models.Trader.PlayerTraderModels
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Trader
{
    public class PlayerTraderModels : IModel, ISerializableObject
    {
        private readonly References _references;
        private readonly Player _player;
        private readonly SerializedDictionary<IPlayerTraderModel> _traders = new SerializedDictionary<IPlayerTraderModel>();

        // PORTED_RVA: 0x5b97b64
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b97b6c
        // PORTED_RVA: 0x5b97bb4
        public static IPlayerTraderModel EmptyTrader { get; private set; }

        // PORTED_RVA: 0x5b97c0c
        public PlayerTraderModels(References references, Player player, IDictionary<string, object> initNode)
        {
            _references = references;
            _player = player;
            EmptyTrader = new PlayerTraderModel(_references, _player, "empty", EmptyRaw.Default);
            foreach (string key in initNode.Keys)
            {
                _traders[key] = new PlayerTraderModel(_references, player, key, initNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5b98130
        public bool HasTrader(string traderName)
        {
            return _traders.ContainsKey(traderName);
        }

        // PORTED_RVA: 0x5b98188
        public IPlayerTraderModel GetTrader(string traderName)
        {
            if (!_traders.TryGetValue(traderName, out IPlayerTraderModel trader))
            {
                trader = new PlayerTraderModel(_references, _player, traderName, new Dictionary<string, object>());
                _traders[traderName] = trader;
            }
            return trader;
        }

        // PORTED_RVA: 0x5b982a8
        [Conditional("LDOE_DEVELOP")]
        [Conditional("LDOE_LOGS")]
        private static void LogError(string traderName)
        {
        }

        // PORTED_RVA: 0x5b982ac
        public void SetTrader(string traderName, ITraderDescription traderDescription, IEntity entity, IArguments arguments = null)
        {
            if (!_traders.TryGetValue(traderName, out IPlayerTraderModel trader))
            {
                trader = new PlayerTraderModel(_references, _player, traderName, new Dictionary<string, object>());
                _traders[traderName] = trader;
            }
            trader.SetTrader(traderDescription, entity, arguments);
        }

        // PORTED_RVA: 0x5b98468
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_traders);
        }

        // PORTED_RVA: 0x5b98514
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            EmptyTrader = null;
        }
    }
}
