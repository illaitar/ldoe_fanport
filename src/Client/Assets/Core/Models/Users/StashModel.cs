// PORTED_CLASS: Assets.Core.Models.Users.StashModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    public class StashModel : IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly IDictionary<string, IDictionary<string, CharacterModel>> _buckets = new Dictionary<string, IDictionary<string, CharacterModel>>();

        // PORTED_RVA: 0x5faa9bc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f98134
        public StashModel(IDictionary<string, object> initNode, EntityContext context)
        {
            _context = context;
            foreach (string locationId in initNode.Keys)
            {
                IDictionary<string, object> itemsNode = initNode.GetNode(locationId).TryGetNode("items");
                foreach (string uid in itemsNode.Keys)
                {
                    IDictionary<string, object> entryNode = itemsNode.GetNode(uid);
                    string descriptionId = entryNode.GetString("description_id", "");
                    IDictionary<string, object> itemNode = entryNode.GetNode("item");
                    if (_context.References.Avatars.TryGetValue(descriptionId, out AvatarDescription avatarDescription))
                    {
                        CharacterModel corpse = new CharacterModel(uid, avatarDescription, _context, itemNode);
                        corpse.SetUId(uid);
                        GetBucket(locationId).Add(uid, corpse);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5faab38
        public IEnumerable<CharacterModel> GetCorpses(string locationId)
        {
            if (_buckets.TryGetValue(locationId, out IDictionary<string, CharacterModel> bucket))
            {
                return bucket.Values.ToArray();
            }
            return Array.Empty<CharacterModel>();
        }

        // PORTED_RVA: 0x5faad00
        public bool HasCorpses(string locationId)
        {
            return _buckets.TryGetValue(locationId, out IDictionary<string, CharacterModel> bucket) && bucket.Count > 0;
        }

        // PORTED_RVA: 0x5faae48
        public string Add(string locationId, CharacterModel corpse)
        {
            string id = Guid.NewGuid().ToString();
            corpse.SetUId(id);
            corpse.SetRotation(Vector3.zero);
            GetBucket(locationId).Add(id, corpse);
            MarkChanged();
            return id;
        }

        // PORTED_RVA: 0x5fab070
        public bool Remove(string locationId, CharacterModel corpse)
        {
            if (!_buckets.TryGetValue(locationId, out IDictionary<string, CharacterModel> bucket))
            {
                return false;
            }
            string key = bucket.FirstOrDefault(pair => pair.Value == corpse).Key;
            if (key == null)
            {
                return false;
            }
            if (!bucket.Remove(key))
            {
                return false;
            }
            if (bucket.Count == 0)
            {
                _buckets.Remove(locationId);
            }
            MarkChanged();
            return true;
        }

        // PORTED_RVA: 0x5fab374
        public void Clear(string locationId)
        {
            if (!_buckets.TryGetValue(locationId, out IDictionary<string, CharacterModel> bucket))
            {
                return;
            }
            foreach (CharacterModel corpse in bucket.Values.ToArray())
            {
                corpse.Dispose();
            }
            _buckets.Remove(locationId);
            MarkChanged();
        }

        // PORTED_RVA: 0x5faa9c4
        private IDictionary<string, CharacterModel> GetBucket(string locationId)
        {
            if (!_buckets.TryGetValue(locationId, out IDictionary<string, CharacterModel> bucket))
            {
                bucket = new Dictionary<string, CharacterModel>();
                _buckets.Add(locationId, bucket);
            }
            return bucket;
        }

        // PORTED_RVA: 0x5faafa8
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5fab588
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needCommaLocation = false;
            foreach (KeyValuePair<string, IDictionary<string, CharacterModel>> bucketPair in _buckets)
            {
                KeyValuePair<string, CharacterModel>[] serializableCorpses = bucketPair.Value.Where(pair => pair.Value.IsSerializable).ToArray();
                if (serializableCorpses.Length > 0)
                {
                    if (needCommaLocation)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKey(bucketPair.Key);
                    writer.WriteDictionaryStart();
                    writer.WriteKey("items");
                    writer.WriteDictionaryStart();
                    bool needCommaItem = false;
                    foreach (KeyValuePair<string, CharacterModel> pair in serializableCorpses)
                    {
                        if (needCommaItem)
                        {
                            writer.NextValue();
                        }
                        writer.WriteKey(pair.Key);
                        writer.WriteDictionaryStart();
                        writer.WriteKeyValue("description_id", pair.Value.AvatarDescription.Id);
                        writer.NextValue();
                        writer.WriteKeyValue("item", (ISerializableObject)pair.Value);
                        writer.WriteDictionaryEnd();
                        needCommaItem = true;
                    }
                    writer.WriteDictionaryEnd();
                    writer.WriteDictionaryEnd();
                    needCommaLocation = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
