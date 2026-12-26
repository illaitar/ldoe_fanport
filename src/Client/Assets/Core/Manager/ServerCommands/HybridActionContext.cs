// PORTED_CLASS: Assets.Core.Manager.ServerCommands.HybridActionContext
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;
using Models.HybridActions;

namespace Assets.Core.Manager.ServerCommands
{
    public sealed class HybridActionContext : ISerializableObject
    {
        private readonly IDictionary<string, object> _amountsNode;
        private readonly KeyValuePair<string, IAmount>[] _amounts;

        // PORTED_RVA: 0x57e1ccc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x57e1cd4
        public ServerHybridActionsIds ServerActionId { get; }

        // PORTED_RVA: 0x57e1cdc
        public string ClientActionId { get; }

        // PORTED_RVA: 0x57e1ce4
        public string ClientFailActionId { get; }

        // PORTED_RVA: 0x57e1cec
        public IDictionary<string, object> ServerActionArgs { get; }

        // PORTED_RVA: 0x57e1cf4
        public HybridActionContext(ServerHybridActionsIds serverActionId, IDictionary<string, object> amountsNode, IDictionary<string, object> serverActionArgs, string clientActionId = "", string clientFailActionId = "")
        {
            _amountsNode = amountsNode;
            _amounts = Array.Empty<KeyValuePair<string, IAmount>>();
            ServerActionId = serverActionId;
            ClientActionId = clientActionId;
            ClientFailActionId = clientFailActionId;
            ServerActionArgs = new Dictionary<string, object>();
            if (serverActionArgs == null)
            {
                return;
            }
            foreach (KeyValuePair<string, object> serverActionArg in serverActionArgs)
            {
                ServerActionArgs[serverActionArg.Key] = serverActionArg.Value.NormalizeToPrimitiveValue();
            }
        }

        // PORTED_RVA: 0x57e215c
        public HybridActionContext(ServerHybridActionsIds serverActionId, KeyValuePair<string, IAmount>[] amounts, IDictionary<string, object> serverActionArgs, string clientActionId = "", string clientFailActionId = "")
        {
            _amountsNode = EmptyRaw.Default;
            _amounts = amounts ?? Array.Empty<KeyValuePair<string, IAmount>>();
            ServerActionId = serverActionId;
            ClientActionId = clientActionId;
            ClientFailActionId = clientFailActionId;
            ServerActionArgs = new Dictionary<string, object>();
            if (serverActionArgs == null)
            {
                return;
            }
            foreach (KeyValuePair<string, object> serverActionArg in serverActionArgs)
            {
                ServerActionArgs[serverActionArg.Key] = serverActionArg.Value.NormalizeToPrimitiveValue();
            }
        }

        // PORTED_RVA: 0x57e2628
        public HybridActionContext(IDictionary<string, object> initNode)
        {
            ServerActionId = (ServerHybridActionsIds)initNode.GetInt("server_action_id", 0);
            ClientActionId = initNode.GetString("client_action_id", "");
            ClientFailActionId = initNode.GetString("fail_client_action_id", "");
            ServerActionArgs = initNode.TryGetNode("args");
            _amountsNode = EmptyRaw.Default;
            _amounts = Array.Empty<KeyValuePair<string, IAmount>>();
        }

        // PORTED_RVA: 0x57e2840
        public void UpdateAmounts(IEntity entity, IArguments args = null)
        {
            if (_amounts == null || _amounts.Length == 0)
            {
                foreach (string key in _amountsNode.Keys)
                {
                    ServerActionArgs[key] = FactoryManager.Factory.Build<IAmount>(new object[]
                    {
                        _amountsNode.GetValue(key, 0)
                    }).Generate(entity, args);
                }
                return;
            }
            for (int i = 0; i < _amounts.Length; i++)
            {
                KeyValuePair<string, IAmount> keyValuePair = _amounts[i];
                ServerActionArgs[keyValuePair.Key] = keyValuePair.Value.Generate(entity, args);
            }
        }

        // PORTED_RVA: 0x57e2ef0
        public bool Check(Player player)
        {
            if (!string.IsNullOrEmpty(ClientActionId))
            {
                return player.References.Actions[ClientActionId].Check(player);
            }
            return true;
        }

        // PORTED_RVA: 0x57e2ff8
        public void OnExecute(Player player)
        {
            if (!string.IsNullOrEmpty(ClientActionId))
            {
                player.References.Actions[ClientActionId].Make(player);
            }
        }

        // PORTED_RVA: 0x57e30f8
        public void OnFail(Player player)
        {
            if (!string.IsNullOrEmpty(ClientFailActionId))
            {
                player.References.Actions[ClientFailActionId].Make(player);
            }
        }

        // PORTED_RVA: 0x57e31f8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("server_action_id", (int)ServerActionId);
            if (ServerActionArgs.Count != 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("args", ServerActionArgs);
            }
            if (!string.IsNullOrEmpty(ClientActionId))
            {
                writer.NextValue();
                writer.WriteKeyValue("client_action_id", ClientActionId);
            }
            if (!string.IsNullOrEmpty(ClientFailActionId))
            {
                writer.NextValue();
                writer.WriteKeyValue("fail_client_action_id", ClientFailActionId);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57e36ac
        public HybridActionContext Clone()
        {
            if (_amounts == null || _amounts.Length == 0)
            {
                return new HybridActionContext(ServerActionId, new Dictionary<string, object>(_amountsNode), new Dictionary<string, object>(ServerActionArgs), ClientActionId, ClientFailActionId);
            }
            return new HybridActionContext(ServerActionId, _amounts, new Dictionary<string, object>(ServerActionArgs), ClientActionId, ClientFailActionId);
        }
    }
}
