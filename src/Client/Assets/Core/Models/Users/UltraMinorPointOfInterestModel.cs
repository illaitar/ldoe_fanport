// PORTED_CLASS: Assets.Core.Models.Users.UltraMinorPointOfInterestModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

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
    public sealed class UltraMinorPointOfInterestModel : IModel, ISerializableObject
    {
        // PORTED_CLASS: Assets.Core.Models.Users.UltraMinorPointOfInterestModel/Data
        public readonly struct Data
        {
            public readonly string InstanceId;
            public readonly UltraMinorPointOfInterestDescription Description;
            public readonly Vector3 Position;
            public readonly float Rotation;

            // PORTED_RVA: 0x5fa2fa8
            public Data(string instanceId, UltraMinorPointOfInterestDescription description, Vector3 position, float rotation)
            {
                InstanceId = instanceId;
                Description = description;
                Position = position;
                Rotation = rotation;
            }
        }

        private readonly Quaternion _rotationQuaternion;

        // PORTED_RVA: 0x5fa2aa4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa2aac
        public string InstanceId { get; }
        // PORTED_RVA: 0x5fa2ab4
        public UltraMinorPointOfInterestDescription Description { get; }

        // PORTED_RVA: 0x5fa2abc
        public Color BoundsColor => Color.white;

        // PORTED_RVA: 0x5fa2ad0
        public Vector3 Position { get; }
        // PORTED_RVA: 0x5fa2adc
        public float Rotation { get; }

        // PORTED_RVA: 0x5fa2ae4
        public UltraMinorPointOfInterestModel(Data data)
        {
            InstanceId = data.InstanceId;
            Description = data.Description;
            Position = data.Position;
            Rotation = data.Rotation;
            _rotationQuaternion = Quaternion.Euler(0f, Rotation, 0f);
        }

        // PORTED_RVA: 0x5f8e300
        public UltraMinorPointOfInterestModel(IDictionary<string, object> initNode)
        {
            InstanceId = initNode.GetString("instance_id", "");
            Description = GameManager.Instance.References.PointOfInterestSpawnScenarios.UltraMinorPointsOfInterests[initNode.GetString("id", "")];
            Vector3 pos = initNode.GetVector3("position", default);
            Position = new Vector3(pos.x, 0f, pos.z);
            Rotation = pos.y;
            _rotationQuaternion = Quaternion.Euler(0f, Rotation, 0f);
        }

        // PORTED_RVA: 0x5fa2b7c
        public Vector3 AdjustPosition(Vector3 position)
        {
            return _rotationQuaternion * position + Position;
        }

        // PORTED_RVA: 0x5fa2bc4
        public Vector3 RevertPosition(Vector3 position)
        {
            return Quaternion.Inverse(_rotationQuaternion) * (position - Position);
        }

        // PORTED_RVA: 0x5fa2c28
        public float AdjustRotation(float rotation)
        {
            return Rotation + rotation;
        }

        // PORTED_RVA: 0x5fa2c34
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("instance_id", Description.Id);
            writer.NextValue();
            writer.WriteKeyValue("id", Description.Id);
            writer.NextValue();
            writer.WriteKeyValue("position", new Vector3(Position.x, Rotation, Position.z));
            writer.WriteDictionaryEnd();
        }
    }
}
