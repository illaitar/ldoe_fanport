// PORTED_CLASS: Framework.Legacy.Core.Property.Property
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class Property : Identified.Identified, IProperty, IIdentified
    {
        private bool _isChanged;

        // PORTED_RVA: 0x88ec228
        // PORTED_RVA: 0x88ec2c4
        public event ChangedHandler Changed;

        // PORTED_RVA: 0x88e820c
        protected Property(string id)
            : base(id)
        {
        }

        public abstract IValue To(IReplicationSettings settings);
        public abstract void From(IValue value);
        public abstract IValue Diff(IReplicationSettings settings);
        public abstract void Update(IValue value);
        public abstract void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream);
        public abstract void FromBinary(IReplicationSettings settings, IBinaryReadStream stream);
        public abstract void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream);

        // PORTED_RVA: 0x88e7394
        public virtual void CompleteChanges()
        {
            _isChanged = false;
        }

        // PORTED_RVA: 0x88ec360
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x88e7480
        protected void MarkChanges()
        {
            if (!_isChanged)
            {
                _isChanged = true;
                CallChanged();
            }
        }
    }
}
