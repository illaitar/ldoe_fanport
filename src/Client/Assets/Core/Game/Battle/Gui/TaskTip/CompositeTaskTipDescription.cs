// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.CompositeTaskTipDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class CompositeTaskTipDescription : TaskTipDescription
    {
        private readonly ICollection<ITaskTipDescription> _tips;

        // PORTED_RVA: 0x4c965d4
        public ICollection<ITaskTipDescription> TaskTips => _tips;

        // PORTED_RVA: 0x4c965dc
        public CompositeTaskTipDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _tips = CreateTypedDescriptionList<ITaskTipDescription>(descrNode.GetNodeList("tips"));
        }

        // PORTED_RVA: 0x4c9666c
        public override bool Check(Player player, IArguments args)
        {
            return Requirement.Check(player, args) && _tips.Any(tip => tip.Check(player, args));
        }

        // PORTED_RVA: 0x4c96818
        public override double GetPriority(EntityContext context)
        {
            return _tips.Select(task => task.GetPriority(context)).Prepend(double.MinValue).Max();
        }
    }
}
