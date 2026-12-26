// PORTED_CLASS: LdoeClient.Models.RequestParsers.WorldEntitiesRequestParser
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle;

namespace LdoeClient.Models.RequestParsers
{
    public class WorldEntitiesRequestParser : IWorldEntitiesRequestParser
    {
        private readonly IClientWorldEntities _clientWorldEntities;

        // PORTED_RVA: 0x896aaa8
        public WorldEntitiesRequestParser(IClientWorldEntities clientWorldEntities)
        {
            _clientWorldEntities = clientWorldEntities;
        }

        // PORTED_RVA: 0x896aad8
        public void Init(long serverTime, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved, bool binaryRepresentation)
        {
            RemoveOldEntities(from, worldFrom);
            SetData(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, true, binaryRepresentation);
            _clientWorldEntities.CallEventFirstUpdate();
        }

        // PORTED_RVA: 0x896bc98
        public void Update(long serverTime, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved, bool binaryRepresentation)
        {
            SetData(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, false, binaryRepresentation);
        }

        // PORTED_RVA: 0x896ac10
        private void RemoveOldEntities(IValue from, IValue worldFrom)
        {
            HashSet<int> hashSet = new HashSet<int>();
            foreach (KeyValuePair<IValue, IValue> item in from.TryAsMap())
            {
                hashSet.Add(item.Key.AsInt());
            }

            foreach (KeyValuePair<IValue, IValue> item in worldFrom.TryAsMap())
            {
                foreach (KeyValuePair<IValue, IValue> subItem in item.Value.TryAsMap())
                {
                    hashSet.Add(subItem.Key.AsInt());
                }
            }

            List<int> list = new List<int>();
            foreach (IEntity entity in _clientWorldEntities.EntitiesAgent.Entities)
            {
                int index = KeyToIndex(entity.Id);
                if (!hashSet.Contains(index))
                {
                    list.Add(index);
                }
            }

            foreach (int index in list)
            {
                _clientWorldEntities.RemoveEntity(index, true);
            }
        }

        // PORTED_RVA: 0x896bbe4
        private void SetData(long serverTime, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved, bool isFirstUpdate, bool binaryRepresentation)
        {
            UpdateData(serverTime, update, worldEntityValue, worldUpdate, isFirstUpdate);
            RemoveData(removed, worldRemoved);
            AddData(serverTime, from, worldFrom, isFirstUpdate, binaryRepresentation);
        }

        // PORTED_RVA: 0x896bd1c
        private void UpdateData(long serverTime, IValue update, IValue worldEntityValue, IValue worldUpdate, bool isFirstUpdate)
        {
            SetWorldUpdate(serverTime, worldEntityValue, worldUpdate, isFirstUpdate);
            SetUpdate(serverTime, update);
        }

        // PORTED_RVA: 0x896bd58
        private void RemoveData(IValue removed, IValue worldRemove)
        {
            SetWorldRemove(worldRemove);
            SetRemove(removed);
        }

        // PORTED_RVA: 0x896bd84
        private void AddData(long serverTime, IValue from, IValue worldFrom, bool isFirstUpdate, bool binaryRepresentation)
        {
            SetWorldAdd(serverTime, worldFrom, isFirstUpdate, binaryRepresentation);
            SetAdd(serverTime, from, isFirstUpdate, binaryRepresentation);
        }

        // PORTED_RVA: 0x896d44c
        private void SetAdd(long serverTime, IValue from, bool isFirstUpdate, bool binaryRepresentation)
        {
            Dictionary<int, IValue> charactersEntitiesDictionary = GetCharactersEntitiesDictionary(from);
            Dictionary<int, IValue> existing = new Dictionary<int, IValue>();
            Dictionary<int, IValue> added = new Dictionary<int, IValue>();
            foreach (KeyValuePair<int, IValue> pair in charactersEntitiesDictionary)
            {
                if (_clientWorldEntities.EntitiesAgent.Contains(pair.Key))
                {
                    existing.Add(pair.Key, pair.Value);
                }
                else
                {
                    added.Add(pair.Key, pair.Value);
                }
            }

            AddOrUpdateCharacterEntities(serverTime, existing, isFirstUpdate, binaryRepresentation);
            AddOrUpdateCharacterEntities(serverTime, added, isFirstUpdate, binaryRepresentation);
        }

        // PORTED_RVA: 0x896d0a0
        private void SetWorldAdd(long serverTime, IValue worldFrom, bool isFirstUpdate, bool binaryRepresentation)
        {
            Dictionary<int, Tuple<string, IValue>> worldEntitiesDictionary = GetWorldEntitiesDictionary(worldFrom);
            Dictionary<int, Tuple<string, IValue>> existing = new Dictionary<int, Tuple<string, IValue>>();
            Dictionary<int, Tuple<string, IValue>> added = new Dictionary<int, Tuple<string, IValue>>();
            foreach (KeyValuePair<int, Tuple<string, IValue>> pair in worldEntitiesDictionary)
            {
                Tuple<string, IValue> value = worldEntitiesDictionary[pair.Key];
                if (_clientWorldEntities.EntitiesAgent.Contains(pair.Key))
                {
                    existing.Add(pair.Key, value);
                }
                else
                {
                    added.Add(pair.Key, value);
                }
            }

            AddOrUpdateWorldEntities(serverTime, existing, isFirstUpdate, binaryRepresentation);
            AddOrUpdateWorldEntities(serverTime, added, isFirstUpdate, binaryRepresentation);
        }

        // PORTED_RVA: 0x896de10
        private Dictionary<int, Tuple<string, IValue>> GetWorldEntitiesDictionary(IValue worldFrom)
        {
            Dictionary<int, Tuple<string, IValue>> dictionary = new Dictionary<int, Tuple<string, IValue>>();
            foreach (KeyValuePair<IValue, IValue> item in worldFrom.TryAsMap())
            {
                string descriptionId = item.Key.AsString();
                foreach (KeyValuePair<IValue, IValue> subItem in item.Value.TryAsMap())
                {
                    dictionary.Add(subItem.Key.AsInt(), new Tuple<string, IValue>(descriptionId, subItem.Value));
                }
            }

            return dictionary;
        }

        // PORTED_RVA: 0x896d7d8
        private Dictionary<int, IValue> GetCharactersEntitiesDictionary(IValue from)
        {
            Dictionary<int, IValue> dictionary = new Dictionary<int, IValue>();
            foreach (KeyValuePair<IValue, IValue> item in from.TryAsMap())
            {
                dictionary.Add(item.Key.AsInt(), item.Value);
            }

            return dictionary;
        }

        // PORTED_RVA: 0x896dbf0
        private void AddOrUpdateCharacterEntities(long serverTime, Dictionary<int, IValue> characterEntitiesDictionary, bool isFirstUpdate, bool binaryRepresentation)
        {
            foreach (KeyValuePair<int, IValue> pair in characterEntitiesDictionary)
            {
                _clientWorldEntities.AddCharacterEntity(serverTime, pair.Key.ToString(), pair.Key, pair.Value, isFirstUpdate, binaryRepresentation);
            }
        }

        // PORTED_RVA: 0x896e590
        private void AddOrUpdateWorldEntities(long serverTime, Dictionary<int, Tuple<string, IValue>> worldsEntitiesDictionary, bool isFirstUpdate, bool binaryRepresentation)
        {
            foreach (int key in worldsEntitiesDictionary.Keys)
            {
                Tuple<string, IValue> tuple = worldsEntitiesDictionary[key];
                _clientWorldEntities.AddUpdateEntity(serverTime, key.ToString(), key, tuple.Item1, tuple.Item2, isFirstUpdate, binaryRepresentation);
            }
        }

        // PORTED_RVA: 0x896c42c
        private void SetUpdate(long serverTime, IValue update)
        {
            foreach (KeyValuePair<IValue, IValue> item in update.TryAsMap())
            {
                _clientWorldEntities.UpdateEntity(serverTime, item.Key.AsInt(), item.Value);
            }
        }

        // PORTED_RVA: 0x896bdd8
        private void SetWorldUpdate(long ts, IValue worldEntityValue, IValue worldUpdate, bool isFirstUpdate)
        {
            if (isFirstUpdate)
            {
                _clientWorldEntities.WorldModel.From(ts, worldEntityValue);
            }
            else if (!worldEntityValue.IsNull)
            {
                _clientWorldEntities.WorldModel.Update(ts, worldEntityValue);
            }

            foreach (KeyValuePair<IValue, IValue> item in worldUpdate.TryAsMap())
            {
                _clientWorldEntities.UpdateEntity(ts, item.Key.AsInt(), item.Value);
            }
        }

        // PORTED_RVA: 0x896c870
        private void SetWorldRemove(IValue worldRemove)
        {
            foreach (IValue item in worldRemove.TryAsList())
            {
                _clientWorldEntities.RemoveEntity(item.AsInt(), false);
            }
        }

        // PORTED_RVA: 0x896cc88
        private void SetRemove(IValue removed)
        {
            foreach (IValue item in removed.TryAsList())
            {
                _clientWorldEntities.RemoveEntity(item.AsInt(), false);
            }
        }

        // PORTED_RVA: 0x896bcc4
        private int KeyToIndex(string id)
        {
            return Convert.ToInt32(id);
        }
    }
}
