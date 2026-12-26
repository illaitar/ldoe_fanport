// PORTED_CLASS: Client.Manager.ModelViews.AtvTurretButtonModelState
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;
using Extensions;

namespace Client.Manager.ModelViews
{
    internal class AtvTurretButtonModelState : SwitchableTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea6f3c
        public bool Activated { get; }

        // PORTED_RVA: 0x4ea6f44
        public ILabel ButtonTerm { get; }

        // PORTED_RVA: 0x4ea6f4c
        public AtvTurretButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Activated = descrNode.GetBool("activated");
            ButtonTerm = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("button_term"));
        }

        // PORTED_RVA: 0x4ea71ac
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            return ((AtvDynamicParameters)character.Transport.DynamicParameters).TurretEnabled == Activated;
        }
    }
}
