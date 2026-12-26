// PORTED_CLASS: Assets.Core.Models.Tool.FishingRodDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Tool
{
    public class FishingRodDescription : global::Assets.Core.Models.Description.Description
    {
        public IAmount FloaterMass { get; private set; }
        public IAmount FloaterSize { get; private set; }
        public IAmount FloaterBouncy { get; private set; }
        public IAmount FloaterAcceleration { get; private set; }
        public IAmount FloaterGravityAcceleration { get; private set; }
        public IAmount FloaterDamping { get; private set; }
        public IAmount FloaterDamage { get; private set; }

        // PORTED_RVA: 0x5b9b4ec
        public FishingRodDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FloaterMass = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_mass", 1));
            FloaterSize = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_size", 1));
            FloaterBouncy = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_bouncy", 1));
            FloaterAcceleration = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_acceleration", 1));
            FloaterGravityAcceleration = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_gravity_acceleration", 1));
            FloaterDamping = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_damping", 1));
            FloaterDamage = BuildTypedDescription<IAmount>(descrNode.GetValue("floater_damage", 1));
        }
    }
}
