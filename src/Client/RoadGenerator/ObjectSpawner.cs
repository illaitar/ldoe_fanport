// PORTED_CLASS: RoadGenerator.ObjectSpawner
using System.Collections.Generic;
using RoadGenerator.Curves.CurveModels;
using UnityEngine;

namespace RoadGenerator
{
    public class ObjectSpawner
    {
        public Curve Curve;

        public float Length
        {
            // PORTED_RVA: 0x543e0fc
            get => Curve.Length;
        }

        public int Density
        {
            // PORTED_RVA: 0x543e174
            get => Curve.Density;
        }

        // PORTED_RVA: 0x543e18c
        public ObjectSpawner(Curve curve)
        {
            Curve = curve;
        }

        // PORTED_RVA: 0x543e1bc
        public List<GameObject> SpawnObjects(GameObject objectPrefab, Transform parent)
        {
            List<GameObject> list = new List<GameObject>();
            for (int i = 0; i < Curve.Points.Count - 1; i++)
            {
                Vector3 position = Curve.Points[i];
                Vector3 forward = Curve.Points[i + 1] - position;
                Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up);
                GameObject item = Object.Instantiate(objectPrefab, position, rotation, parent);
                list.Add(item);
            }
            return list;
        }
    }
}
