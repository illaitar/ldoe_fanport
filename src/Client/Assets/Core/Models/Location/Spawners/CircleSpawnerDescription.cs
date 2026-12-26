// PORTED_CLASS: Assets.Core.Models.Location.Spawners.CircleSpawnerDescription
using System;
using System.Collections.Generic;
using Client.Models.Location;
using Extensions;
using UnityEngine;
using Random = System.Random;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class CircleSpawnerDescription : SpawnerDescription
    {
        private const string _centerKey = "center";
        private const string _radiusKey = "radius";
        private const string _gridStepKey = "grid_step";
        private const float _defaultGridStep = 1f;

        // PORTED_RVA: 0x5d15380
        public Vector3 Center { get; }
        // PORTED_RVA: 0x5d1538c
        public float Radius { get; }
        // PORTED_RVA: 0x5d15394
        public float GridStep { get; }

        // PORTED_RVA: 0x5d1539c
        public CircleSpawnerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode, BuildAvatarsPools(id, descrNode))
        {
            Center = descrNode.GetVector3(_centerKey);
            Radius = descrNode.GetFloat(_radiusKey, 0f);
            GridStep = descrNode.GetFloat(_gridStepKey, _defaultGridStep);
        }

        // PORTED_RVA: 0x5d15490
        protected override void CollectPlaces(SpawnerContext context, Random random, List<Vector3> places)
        {
            places.AddRange(LocationSpawnHelper.GetPointsOnGridInCircle(Center, Radius, GridStep));
        }
    }
}
