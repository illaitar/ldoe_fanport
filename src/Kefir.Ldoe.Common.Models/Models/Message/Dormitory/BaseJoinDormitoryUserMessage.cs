// PORTED_CLASS: Models.Message.Dormitory.BaseJoinDormitoryUserMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Dormitory
{
    public abstract class BaseJoinDormitoryUserMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b27e24
        protected BaseJoinDormitoryUserMessage(string type, string cluster)
            : base(type)
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b27efc
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
