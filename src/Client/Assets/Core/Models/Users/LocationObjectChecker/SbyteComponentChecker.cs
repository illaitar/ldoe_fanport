// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SbyteComponentChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SbyteComponentChecker : LocationObjectCheckerBase
    {
        private readonly string _component;
        private readonly sbyte _value;

        // PORTED_RVA: 0x606556c
        public SbyteComponentChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _component = descrNode.GetString("component", "");
            _value = (sbyte)descrNode.GetInt("value", 0);
        }

        // PORTED_RVA: 0x6065638
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationSbyteObjectComponentDescription component = ((LocationObjectModel)target).Description.Components.Get<LocationSbyteObjectComponentDescription>(_component);
            return component.GetAmount(context.LocationModel, (LocationObjectModel)target) == _value;
        }
    }
}
