// PORTED_CLASS: Assets.Core.Any.GridRadial.RadialGrid
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.GridRadial
{
    public class RadialGrid : MonoBehaviour
    {
        [Space]
        public float StartAngle;
        public float SplitAngle;
        public float Offset;
        [Space]
        public bool IsLinar;
        public bool Clockwise;

        // PORTED_RVA: 0x534736c
        [ContextMenu("Reposition")]
        public void Reposition()
        {
            Transform self = transform;
            List<Transform> activeChildren = new List<Transform>();
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = self.GetChild(i);
                if (child.gameObject.activeSelf)
                {
                    activeChildren.Add(child);
                }
            }

            int count = activeChildren.Count;
            int middleIndex;
            float halfAngleOffset;
            if (count % 2 == 0)
            {
                halfAngleOffset = SplitAngle * 0.5f;
                middleIndex = count / 2 - (Clockwise ? 1 : 0);
            }
            else
            {
                middleIndex = count / 2;
                halfAngleOffset = 0f;
            }

            int posStep = 0;
            int negStep = -1;
            for (int i = 0; i < count; i++)
            {
                int childIndex = i;
                int step;
                if (i % 2 == 0)
                {
                    if (IsLinar)
                    {
                        childIndex = Clockwise ? middleIndex - posStep : posStep + middleIndex;
                    }

                    step = posStep;
                    posStep++;
                }
                else
                {
                    if (IsLinar)
                    {
                        childIndex = Clockwise ? middleIndex - negStep : negStep + middleIndex;
                    }

                    step = negStep;
                    negStep--;
                }

                float angle = halfAngleOffset + SplitAngle * step + StartAngle;
                activeChildren[childIndex].localPosition = Quaternion.Euler(Vector3.forward * angle) * (Vector3.right * Offset);
            }
        }

        // PORTED_RVA: 0x5347718
        public RadialGrid()
        {
        }
    }
}
