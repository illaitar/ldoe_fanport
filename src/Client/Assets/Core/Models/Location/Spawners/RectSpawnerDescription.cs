// PORTED_CLASS: Assets.Core.Models.Location.Spawners.RectSpawnerDescription
using System;
using System.Collections.Generic;
using Client.Models.Location;
using Extensions;
using UnityEngine;
using Random = System.Random;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class RectSpawnerDescription : SpawnerDescription
    {
        private const string _centerKey = "center";
        private const string _sizeKey = "size";
        private const string _gridStepKey = "grid_step";
        private const float _defaultGridStep = 1f;

        // PORTED_RVA: 0x5d17d54
        public Vector3 Center { get; }
        // PORTED_RVA: 0x5d17d60
        public Vector2 Size { get; }
        // PORTED_RVA: 0x5d17d68
        public float GridStep { get; }

        // PORTED_RVA: 0x5d17d70
        public RectSpawnerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode, BuildAvatarsPools(id, descrNode))
        {
            Center = descrNode.GetVector3(_centerKey);
            Size = ReadSize(descrNode);
            GridStep = descrNode.GetFloat(_gridStepKey, _defaultGridStep);
        }

        // PORTED_RVA: 0x5d17f38
        protected override void CollectPlaces(SpawnerContext context, Random random, List<Vector3> places)
        {
            LocationSpawnHelper.AddPointsOnGridInRect(Center, Size, GridStep, places);
        }

        // PORTED_RVA: 0x5d17e44
        private static Vector2 ReadSize(IDictionary<string, object> descrNode)
        {
            List<float> values = descrNode.GetFloatList(_sizeKey);
            return values.Count < 2 ? Vector2.zero : new Vector2(values[0], values[1]);
        }
    }
}
