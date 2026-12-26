// PORTED_CLASS: Assets.Core.Models.Location.Spawners.PointSpawnerDescription
using System;
using System.Collections.Generic;
using Extensions;
using UnityEngine;
using Random = System.Random;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class PointSpawnerDescription : SpawnerDescription
    {
        private const string _positionKey = "position";
        private const string _rotationKey = "rotation";

        // PORTED_RVA: 0x5d17b2c
        public Vector3 Position { get; }
        // PORTED_RVA: 0x5d17b38
        public float Rotation { get; }

        // PORTED_RVA: 0x5d17c94
        protected override bool FiltersByNavMesh => false;

        // PORTED_RVA: 0x5d17b40
        public PointSpawnerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode, BuildSingleAvatarPools(id, descrNode))
        {
            Position = descrNode.GetVector3(_positionKey);
            Rotation = descrNode.GetFloat(_rotationKey, 0f);
        }

        // PORTED_RVA: 0x5d17c9c
        protected override void CollectPlaces(SpawnerContext context, Random random, List<Vector3> places)
        {
            places.Add(Position);
        }

        // PORTED_RVA: 0x5d17d4c
        protected override float RotationFor(Random random)
        {
            return Rotation;
        }
    }
}
