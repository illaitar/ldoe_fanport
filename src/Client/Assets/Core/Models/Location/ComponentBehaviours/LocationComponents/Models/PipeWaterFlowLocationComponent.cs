// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeWaterFlowLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class PipeWaterFlowLocationComponent : LocationComponentBase<SimpleLocationComponentDescription>
    {
        private byte[] _sourceSides;

        // PORTED_RVA: 0x5d382e4
        // PORTED_RVA: 0x5d38394
        public event Action<int> OnChanged;

        // PORTED_RVA: 0x5d38444
        public PipeWaterFlowLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
        }

        // PORTED_RVA: 0x5d384b4
        public void Init(int sizeX, int sizeY)
        {
            _sourceSides = new byte[sizeX * sizeY];
        }

        // PORTED_RVA: 0x5d3851c
        public void SetSourceSide(int index, bool value, PipeSourcesBitIndex side)
        {
            byte mask = (byte)(1 << (int)side);
            if (value)
            {
                _sourceSides[index] |= mask;
            }
            else
            {
                _sourceSides[index] &= (byte)~mask;
            }
            CallChanged(index);
        }

        // PORTED_RVA: 0x5d385a0
        public bool IsSelfSource(int index)
        {
            return GetBitValue(index, 4);
        }

        // PORTED_RVA: 0x5d385e0
        public bool HasLeftSource(int index)
        {
            return GetBitValue(index, 3);
        }

        // PORTED_RVA: 0x5d385e8
        public bool HasRightSource(int index)
        {
            return GetBitValue(index, 1);
        }

        // PORTED_RVA: 0x5d385f0
        public bool HasUpSource(int index)
        {
            return GetBitValue(index, 2);
        }

        // PORTED_RVA: 0x5d385f8
        public bool HasDownSource(int index)
        {
            return GetBitValue(index, 0);
        }

        // PORTED_RVA: 0x5d38600
        public bool IsConnected(int index)
        {
            return _sourceSides[index] != 0;
        }

        // PORTED_RVA: 0x5d38638
        public void Clear(int index)
        {
            _sourceSides[index] = 0;
            CallChanged(index);
        }

        // PORTED_RVA: 0x5d38584
        private void CallChanged(int index)
        {
            OnChanged?.Invoke(index);
        }

        // PORTED_RVA: 0x5d385a8
        private bool GetBitValue(int index, int sideMask)
        {
            return ((_sourceSides[index] >> sideMask) & 1) != 0;
        }

        // PORTED_RVA: 0x5d38684
        public override void Serialize(ISerializeWriter writer)
        {
            throw new SystemException("Non serializable component");
        }

        // PORTED_RVA: 0x5d386d0
        public void Dispose()
        {
            _sourceSides = null;
        }
    }
}
