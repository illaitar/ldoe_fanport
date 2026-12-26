using UnityEngine;

namespace Client.Game.Battle.Location.Roads.Grid
{
    public abstract class BaseRoadsGrid<T>
    {
        protected Vector2 _worldSize;
        protected Bounds _bounds;
        protected T[] _grid;

        public Vector2Int GridSize { get; protected set; }

        public T this[int index]
        {
            get => _grid[index];
            set => _grid[index] = value;
        }

        protected BaseRoadsGrid(Vector2 worldSize)
        {
            _worldSize = worldSize;
            _bounds = new Bounds(Vector3.zero, new Vector3(worldSize.x, 1000f, worldSize.y));
        }

        public int GetNearestIndex1D(Vector3 position)
        {
            return GetNearestIndex1D(new Vector2(position.x / _worldSize.x + 0.5f, position.z / _worldSize.y + 0.5f));
        }

        public int GetNearestIndex1D(Vector2 position)
        {
            int x = Mathf.FloorToInt(position.x * GridSize.x);
            int y = Mathf.FloorToInt(position.y * GridSize.y);
            return x + y * GridSize.x;
        }

        public Vector2Int GetNearestIndex2D(Vector3 position)
        {
            return GetNearestIndex2D(new Vector2(position.x / _worldSize.x + 0.5f, position.z / _worldSize.y + 0.5f));
        }

        public Vector2Int GetNearestIndex2D(Vector2 position)
        {
            int x = Mathf.FloorToInt(position.x * GridSize.x);
            int y = Mathf.FloorToInt(position.y * GridSize.y);
            return new Vector2Int(x, y);
        }

        public virtual bool TryGetElement(Vector3 position, out T gridElement)
        {
            if (_bounds.Contains(position))
            {
                gridElement = GetElement(position);
                return true;
            }
            gridElement = default(T);
            return false;
        }

        protected T GetElement(Vector3 position)
        {
            int index = GetNearestIndex1D(new Vector2(position.x / _worldSize.x + 0.5f, position.z / _worldSize.y + 0.5f));
            return _grid[index];
        }

        protected Vector2Int CalculateBounds(Vector3[] corners)
        {
            if (corners.Length != 4)
            {
                return Vector2Int.zero;
            }
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minZ = float.MaxValue;
            float maxZ = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                float x = corners[i].x;
                float z = corners[i].z;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (z < minZ) minZ = z;
                if (z > maxZ) maxZ = z;
            }
            int sizeX = Mathf.FloorToInt((maxX - minX) / _worldSize.x * GridSize.x);
            int sizeY = Mathf.FloorToInt((maxZ - minZ) / _worldSize.y * GridSize.y);
            return new Vector2Int(sizeX, sizeY);
        }
    }
}
