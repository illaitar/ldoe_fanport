// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ProducerArrowsTipDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Producers;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public sealed class ProducerArrowsTipDescription : ITaskTipDescription
    {
        private readonly ProducerQuestTask _task;
        private static IRequirement _insideLocation;

        // PORTED_RVA: 0x4c97ad8
        public string Id => _task.Id;

        // PORTED_RVA: 0x4c97af0
        public string Type => "producer_arrows";

        // PORTED_RVA: 0x4c97b30
        public float Duration => -1f;

        // PORTED_RVA: 0x4c97b38
        public ITaskTipDescription Arrow => _task.Arrow;

        // PORTED_RVA: 0x4c97b50
        public ProducerArrowsTipDescription(ProducerQuestTask task)
        {
            _task = task;
        }

        // PORTED_RVA: 0x4c97b80
        public bool Check(Player player, IArguments args)
        {
            if (_insideLocation == null)
            {
                _insideLocation = Description.BuildTypedDescription<IRequirement>(
                    new Dictionary<string, object>
                    {
                        { "type", "inside_location" },
                    });
            }

            if (_task.State != TaskState.Paused && _task.State != TaskState.InProcess)
            {
                return false;
            }

            return _insideLocation.Check(player, args);
        }

        // PORTED_RVA: 0x4c97d5c
        public double GetPriority(EntityContext context)
        {
            ITaskTipDescription arrow = _task.Arrow;
            if (arrow != null && arrow.Check(context.Player, context.Arguments))
            {
                return arrow.GetPriority(context);
            }

            return double.MinValue;
        }
    }
}
