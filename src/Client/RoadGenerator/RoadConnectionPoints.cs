// PORTED_CLASS: RoadGenerator.RoadConnectionPoints
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace RoadGenerator
{
    public class RoadConnectionPoints : MonoBehaviour
    {
        private readonly Regex JointRegex = new Regex("(?=.*joint)(?=.*point)(?=.*center)", RegexOptions.IgnoreCase);
        public List<JointData> ConnectionPoints = new List<JointData>();

        // PORTED_RVA: 0x5443ac8
        public void CollectJoints()
        {
            ConnectionPoints.Clear();
            foreach (Transform item in transform)
            {
                if (JointRegex.IsMatch(item.name))
                {
                    JointData jointData = new JointData
                    {
                        Transform = item,
                        Joint = new RoadJointTransform(item, EnsureSubpoint(item, "subpoint_left"), EnsureSubpoint(item, "subpoint_right"))
                    };
                    ConnectionPoints.Add(jointData);
                    EnsureSubpoint(item, "subpoint_left");
                    EnsureSubpoint(item, "subpoint_right");
                }
            }
        }

        // PORTED_RVA: 0x5443f64
        private Transform EnsureSubpoint(Transform parent, string name)
        {
            foreach (Transform item in parent)
            {
                if (item.name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent);
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.localRotation = Quaternion.identity;
            gameObject.transform.localScale = Vector3.one;
            return gameObject.transform;
        }

        // PORTED_RVA: 0x5444408
        public RoadConnectionPoints()
        {
        }
    }
}
