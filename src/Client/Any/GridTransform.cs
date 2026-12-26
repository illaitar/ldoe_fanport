// PORTED_CLASS: Any.GridTransform
using UnityEngine;

namespace Any
{
    public class GridTransform : MonoBehaviour
    {
        [Space]
        public int Width;
        public float CellSize;
        [Space]
        public Direction Direction;

        // PORTED_RVA: 0x48e082c
        public void Reposition()
        {
            int childCount = transform.childCount;
            for (int i = 0; i < childCount; i++)
            {
                int row = i / Width;
                int col = i % Width;
                float x = col * CellSize;
                float y = Direction == Direction.Vertical ? row * CellSize : 0f;
                float z = Direction == Direction.Horizontal ? row * CellSize : 0f;
                transform.GetChild(i).localPosition = new Vector3(x, y, z);
            }
        }

        // PORTED_RVA: 0x48e08f8
        public GridTransform()
        {
        }
    }
}
