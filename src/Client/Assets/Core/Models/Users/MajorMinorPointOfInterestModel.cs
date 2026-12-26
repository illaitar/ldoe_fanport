// PORTED_CLASS: Assets.Core.Models.Users.MajorMinorPointOfInterestModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    public sealed class MajorMinorPointOfInterestModel : IModel, ISerializableObject
    {
        public readonly struct Data
        {
            public readonly MajorMinorPointOfInterestDescription Description;
            public readonly Vector3 Position;
            public readonly float Rotation;

            // PORTED_RVA: 0x5fa2a64
            public Data(MajorMinorPointOfInterestDescription description, Vector3 position, float rotation)
            {
                Description = description;
                Position = position;
                Rotation = rotation;
            }
        }

        private readonly float _rotation;
        private readonly Dictionary<string, Vector3> _entranceSlots = new Dictionary<string, Vector3>();

        // PORTED_RVA: 0x5fa1f3c
        // PORTED_RVA: 0x5fa1fd8
        public event Action OnExplored;

        // PORTED_RVA: 0x5fa2074
        // PORTED_RVA: 0x5fa2110
        public event Action OnComplete;

        // PORTED_RVA: 0x5fa1e78
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa1e80
        public MajorMinorPointOfInterestDescription Description { get; }

        // PORTED_RVA: 0x5fa1e88
        // PORTED_RVA: 0x5fa1e90
        public HashSet<string> LootObjectAllIDs { get; private set; }

        // PORTED_RVA: 0x5fa1e98
        // PORTED_RVA: 0x5fa1ea0
        public int CurrentLootObjectInteractCount { get; private set; }

        // PORTED_RVA: 0x5fa1ea8
        public Vector3 Position { get; }

        // PORTED_RVA: 0x5fa1eb4
        public Quaternion RotationQuaternion { get; }

        // PORTED_RVA: 0x5fa1ec0
        // PORTED_RVA: 0x5fa1ec8
        public bool IsExplored { get; private set; }

        // PORTED_RVA: 0x5fa1ed0
        // PORTED_RVA: 0x5fa1ed8
        public bool IsRevealed { get; private set; }

        // PORTED_RVA: 0x5fa1ee0
        public bool IsCollected => CurrentLootObjectInteractCount == LootObjectAllIDs.Count;

        // PORTED_RVA: 0x5fa1f34
        public IReadOnlyDictionary<string, Vector3> EntranceSlots => _entranceSlots;

        // PORTED_RVA: 0x5fa21ac
        public MajorMinorPointOfInterestModel(Data data)
        {
            Description = data.Description;
            Position = data.Position;
            _rotation = data.Rotation;
            RotationQuaternion = Quaternion.Euler(0f, _rotation, 0f);
            IsExplored = false;
            IsRevealed = false;
            LootObjectAllIDs = new HashSet<string>();
        }

        // PORTED_RVA: 0x5f8dff8
        public MajorMinorPointOfInterestModel(string id, IDictionary<string, object> initNode)
        {
            Description = GameManager.Instance.References.PointOfInterestSpawnScenarios.MajorMinorPointsOfInterests[id];
            Vector3 pos = initNode.GetVector3("position");
            Position = new Vector3(pos.x, 0f, pos.z);
            _rotation = pos.y;
            RotationQuaternion = Quaternion.Euler(0f, _rotation, 0f);
            IsExplored = initNode.GetBool("is_explored", false);
            IsRevealed = initNode.GetBool("is_revealed", false);
            LootObjectAllIDs = initNode.GetHashSetString("loot_objects_ids");
            CurrentLootObjectInteractCount = initNode.GetInt("current_loot_object_interact_count", 0);
        }

        // PORTED_RVA: 0x5fa22fc
        public void SetLootObjectInteracted()
        {
            CurrentLootObjectInteractCount++;
            if (CurrentLootObjectInteractCount == LootObjectAllIDs.Count)
            {
                OnComplete?.Invoke();
            }
        }

        // PORTED_RVA: 0x5fa2378
        public void SetLootObjects(HashSet<string> lootObjectIDs)
        {
            LootObjectAllIDs = lootObjectIDs;
        }

        // PORTED_RVA: 0x5fa2380
        public void MarkAsExplored()
        {
            if (!IsCollected)
            {
                OnExplored?.Invoke();
            }
            IsExplored = true;
        }

        // PORTED_RVA: 0x5fa23b8
        public void MarkAsRevealed()
        {
            IsRevealed = true;
        }

        // PORTED_RVA: 0x5fa23c4
        public Vector3 AdjustPosition(Vector3 position)
        {
            return Position + RotationQuaternion * position;
        }

        // PORTED_RVA: 0x5fa2418
        public Vector3 RevertPosition(Vector3 position)
        {
            return Quaternion.Inverse(RotationQuaternion) * (position - Position);
        }

        // PORTED_RVA: 0x5fa247c
        public float AdjustRotation(float rotation)
        {
            return _rotation + rotation;
        }

        // PORTED_RVA: 0x5fa2488
        public float RevertRotation(float rotation)
        {
            return rotation - _rotation;
        }

        // PORTED_RVA: 0x5fa2494
        public Vector3 GetPositionForMarkSurface()
        {
            return AdjustPosition(new Vector3(Description.SurfaceMaskShift.x, 0f, Description.SurfaceMaskShift.y));
        }

        // PORTED_RVA: 0x5fa24b0
        public void AddEntranceSlot(string id, Vector3 position)
        {
            _entranceSlots.Add(id, AdjustPosition(position));
        }

        // PORTED_RVA: 0x5fa253c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("position", new Vector3(Position.x, _rotation, Position.z));
            writer.NextValue();
            writer.WriteKeyValue("loot_objects_ids", LootObjectAllIDs);
            writer.NextValue();
            writer.WriteKeyValue("current_loot_object_interact_count", CurrentLootObjectInteractCount);
            writer.NextValue();
            writer.WriteKeyValue("is_explored", IsExplored);
            writer.NextValue();
            writer.WriteKeyValue("is_revealed", IsRevealed);
            writer.WriteDictionaryEnd();
        }
    }
}
