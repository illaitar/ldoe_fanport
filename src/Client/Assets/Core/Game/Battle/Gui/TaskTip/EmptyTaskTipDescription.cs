// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.EmptyTaskTipDescription
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class EmptyTaskTipDescription : TypedDescription, ITaskTipDescription
    {
        // PORTED_RVA: 0x4c978a4
        // PORTED_RVA: 0x4c97a1c
        public static EmptyTaskTipDescription Instance { get; } = new EmptyTaskTipDescription();

        // PORTED_RVA: 0x4c978fc
        public float Duration => 1f;

        // PORTED_RVA: 0x4c97904
        public IRequirement Requirement => global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement.True;

        // PORTED_RVA: 0x4c97954
        private EmptyTaskTipDescription()
            : base(string.Empty, EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x4c97a08
        public bool Check(Player player, IArguments args) => true;

        // PORTED_RVA: 0x4c97a10
        public double GetPriority(EntityContext context) => double.MinValue;
    }
}
