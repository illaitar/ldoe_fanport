// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MilestonesThresholdAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MilestonesThresholdAmount : Amount
    {
        private readonly string _resource;
        private readonly int _step;

        // PORTED_RVA: 0x47da8f4
        public MilestonesThresholdAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
            _step = descrNode.GetInt("step", 0);
        }

        // PORTED_RVA: 0x47da9bc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.SyncModels.UserModel.Resources.TryGetValue(_resource, out IResource res) && res is MilestonesResource milestones)
            {
                IReadOnlyList<int> thresholds = milestones.Description.Thresholds;
                int index = _step - 1;
                if (index >= 0 && index < thresholds.Count)
                {
                    return thresholds[index];
                }
            }
            return 0.0;
        }
    }
}
