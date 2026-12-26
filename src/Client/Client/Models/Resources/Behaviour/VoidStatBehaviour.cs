// PORTED_CLASS: Client.Models.Resources.Behaviour.VoidStatBehaviour
using System;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Client.Models.Resources.Behaviour
{
    public class VoidStatBehaviour : IStatBehaviour, IModel, ISerializableObject
    {
        public static readonly VoidStatBehaviour Instance = new VoidStatBehaviour();

        public IStatBehaviourDescription Description
        {
            // PORTED_RVA: 0x4b2d764
            get => VoidStatBehaviourDescription.Instance;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x4b2d7bc
            get => false;
        }

        // PORTED_RVA: 0x4b2d7c4
        public void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4b2d7c8
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x4b2d800
        public VoidStatBehaviour()
        {
        }
    }
}
