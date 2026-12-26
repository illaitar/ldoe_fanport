// PORTED_CLASS: Framework.Legacy.Core.PropertyMask.IPropertyMask
namespace Framework.Legacy.Core.PropertyMask
{
    public interface IPropertyMask : global::System.Collections.Generic.IEnumerable<global::Framework.Legacy.Core.Property.IProperty>, global::System.Collections.IEnumerable
    {
        void AddProperty(global::Framework.Legacy.Core.Property.IProperty property, int index);
        void Set(global::Framework.Legacy.Core.Property.IProperty property);
        void Clear();
        void Read(global::Framework.Legacy.Core.BinaryStream.IBinaryReadStream stream);
        global::System.Collections.Generic.IEnumerable<int> GetIndexes();
    }
}
