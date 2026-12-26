// PORTED_CLASS: Assets.Core.Ecs.UpdatedItems.UpdatableAction
using System;
using Client.Models.Common;

namespace Assets.Core.Ecs.UpdatedItems
{
    public class UpdatableAction : IUpdated
    {
        private readonly Action<double> _action;

        // PORTED_RVA: 0x5b62874
        public UpdatableAction(Action<double> action)
        {
            _action = action;
        }

        // PORTED_RVA: 0x5b628a4
        public void Update(double deltaTime)
        {
            _action(deltaTime);
        }
    }
}
