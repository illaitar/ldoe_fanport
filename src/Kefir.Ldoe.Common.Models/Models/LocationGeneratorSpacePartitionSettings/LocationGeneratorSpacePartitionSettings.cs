// PORTED_CLASS: Models.LocationGeneratorSpacePartitionSettings.LocationGeneratorSpacePartitionSettings
using System;
using Models.Maths;

namespace Models.LocationGeneratorSpacePartitionSettings
{
    public class LocationGeneratorSpacePartitionSettings : ILocationGeneratorSpacePartitionSettings
    {
        private readonly int _layersCount;
        private readonly Vector2D _start;
        private readonly Vector2D _size;

        // PORTED_RVA: 0x8c0d80c
        public int LayersCount => _layersCount;

        // PORTED_RVA: 0x8c0d814
        public Vector2D Start => _start;

        // PORTED_RVA: 0x8c0d81c
        public Vector2D Size => _size;

        // PORTED_RVA: 0x8c0d734
        public LocationGeneratorSpacePartitionSettings(int layersCount, Vector2D start, Vector2D size)
        {
            if (layersCount < 1 || layersCount > 7)
            {
                throw new ArgumentException("not recommended layersCount argument");
            }
            if (size.x < 1f || size.y < 1f)
            {
                throw new ArgumentException("wrong or not recommended size argument");
            }
            _layersCount = layersCount;
            _start = start;
            _size = size;
        }
    }
}
