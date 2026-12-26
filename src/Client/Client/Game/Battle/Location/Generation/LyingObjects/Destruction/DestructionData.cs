using System;
using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Location.Generation.LyingObjects.Destruction
{
    [Serializable]
    public struct DestructionData
    {
        public Vector3 Position;
        public Vector3 Forward;
        public Vector3 Velocity;
        public List<Collider> Colliders;
        public float Mass;

        public DestructionData(Vector3 position, Vector3 forward, Vector3 velocity, List<Collider> colliders, float mass)
        {
            Position = position;
            Forward = forward;
            Velocity = velocity;
            Colliders = colliders;
            Mass = mass;
        }
    }
}
