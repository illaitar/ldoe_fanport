// PORTED_CLASS: Assets.Core.Models.Tool.Tool`1
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Tool
{
    public abstract class Tool<T> : ITool where T : IInventoryStack
    {
        protected readonly T _stack;

        public ToolDescription Description { get; }

        // PORTED_RVA: 0x7c630a8
        public IInventoryStack Stack => _stack;

        public abstract bool IsBroken { get; }

        // PORTED_RVA: 0x7c630b0
        protected Tool(ToolDescription description, T stack)
        {
            Description = description;
            _stack = stack;
        }

        // PORTED_RVA: 0x7c630f4
        public void Use(IEntity entity, IArguments arguments, float modifier)
        {
            OnUse(entity, arguments, modifier);
            Description.UseReward.Award(entity, arguments);
        }

        public abstract void Update(double deltaTime);
        public abstract void Activate();
        public abstract void Deactivate();
        protected abstract void OnUse(IEntity entity, IArguments arguments, float modifier);
    }
}
