// PORTED_CLASS: Client.Models.Resources.Behaviour.StatBehaviour`1
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;

namespace Client.Models.Resources.Behaviour
{
    public abstract class StatBehaviour<T> : IStatBehaviour, IModel, ISerializableObject where T : IStatBehaviourDescription
    {
        protected readonly IResource _resource;
        protected readonly T _description;

        public abstract bool IsSerializable { get; }

        public IStatBehaviourDescription Description
        {
            // PORTED_RVA: 0x7b6e654
            get => _description;
        }

        // PORTED_RVA: 0x7b6e65c
        protected StatBehaviour(IResource resource, T description)
        {
            _resource = resource;
            _description = description;
        }

        // PORTED_RVA: 0x7b6e6a0
        public void Update(double deltaTime)
        {
            OnUpdate(deltaTime);
        }

        protected abstract void OnUpdate(double deltaTime);
        public abstract void Serialize(ISerializeWriter writer);
    }
}
