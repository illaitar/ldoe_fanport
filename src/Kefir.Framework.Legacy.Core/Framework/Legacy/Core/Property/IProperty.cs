// PORTED_CLASS: Framework.Legacy.Core.Property.IProperty
namespace Framework.Legacy.Core.Property
{
    public interface IProperty : global::Framework.Legacy.Core.Identified.IIdentified
    {
        event global::Framework.Legacy.Core.Property.ChangedHandler Changed;
        global::Framework.Legacy.Core.Value.IValue To(global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings);
        void From(global::Framework.Legacy.Core.Value.IValue value);
        global::Framework.Legacy.Core.Value.IValue Diff(global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings);
        void Update(global::Framework.Legacy.Core.Value.IValue value);
        void ToBinary(global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings, global::Framework.Legacy.Core.BinaryStream.IBinaryWriteStream stream);
        void FromBinary(global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings, global::Framework.Legacy.Core.BinaryStream.IBinaryReadStream stream);
        void UpdateBinary(global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings, global::Framework.Legacy.Core.BinaryStream.IBinaryReadStream stream);
        void CompleteChanges();
    }
}
