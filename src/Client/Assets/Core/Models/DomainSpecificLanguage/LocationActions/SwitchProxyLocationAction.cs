// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SwitchProxyLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SwitchProxyLocationAction : ProxyLocationActionBase<SwitchProxyLocationActionDescription>
    {
        // PORTED_RVA: 0x45b34b8
        public SwitchProxyLocationAction(SwitchProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b3530
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45b3534
        protected override void OnStart()
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPoolAndPrepare(_context.StandardArguments);
            arguments.Set("owner", _owner);
            arguments.Set("target", _target);

            foreach ((string actionId, IRequirement requirement) in Description.Cases)
            {
                if (requirement.Check(_context.Player, arguments))
                {
                    DoAction(actionId);
                    break;
                }
            }

            arguments.Release();
            Complete();
        }

        // PORTED_RVA: 0x45b3874
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45b3878
        protected override void Disposed()
        {
        }
    }
}
