// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ILocationObjectChecker
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Core.Models.Typed;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public interface ILocationObjectChecker : ITypedDescription, IDescription, IIdentified, ITyped
    {
        bool Check(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner);
    }
}
