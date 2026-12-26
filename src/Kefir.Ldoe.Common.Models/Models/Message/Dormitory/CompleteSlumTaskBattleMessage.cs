// PORTED_CLASS: Models.Message.Dormitory.CompleteSlumTaskBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Dormitory
{
    public class CompleteSlumTaskBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _task = new StringProperty("task");

        // PORTED_RVA: 0x8b280d4
        public CompleteSlumTaskBattleMessage(string task)
            : base("complete_slum_task_battle")
        {
            AddProperties();
            _task.Value = task;
        }

        // PORTED_RVA: 0x8b281bc
        private void AddProperties()
        {
            _data.AddProperty(_task);
        }
    }
}
