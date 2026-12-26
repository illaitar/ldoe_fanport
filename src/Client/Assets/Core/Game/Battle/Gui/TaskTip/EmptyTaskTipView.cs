// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.EmptyTaskTipView
namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class EmptyTaskTipView : ITaskTipView
    {
        // PORTED_RVA: 0x4c97a80
        public ITaskTipDescription Description { get; }

        // PORTED_RVA: 0x4c97a88
        public EmptyTaskTipView(ITaskTipDescription description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x4c97ab8
        public void Update()
        {
        }

        // PORTED_RVA: 0x4c97abc
        public void Show()
        {
        }

        // PORTED_RVA: 0x4c97ac0
        public void Hide()
        {
        }

        // PORTED_RVA: 0x4c97ac4
        public bool Check() => true;

        // PORTED_RVA: 0x4c97acc
        public ITaskTipDescription GetDescription() => Description;

        // PORTED_RVA: 0x4c97ad4
        public void Dispose()
        {
        }
    }
}
