// PORTED_CLASS: Models.Message.Dormitory.ExtendDormitoryRentMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Dormitory
{
    public class ExtendDormitoryRentMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _planIndex = new IntProperty("plan_index", 0);

        // PORTED_RVA: 0x8b28234
        public ExtendDormitoryRentMessage(int planIndex)
            : base("extend_dormitory_rent")
        {
            AddProperties();
            _planIndex.Value = planIndex;
        }

        // PORTED_RVA: 0x8b28320
        private void AddProperties()
        {
            _data.AddProperty(_planIndex);
        }
    }
}
