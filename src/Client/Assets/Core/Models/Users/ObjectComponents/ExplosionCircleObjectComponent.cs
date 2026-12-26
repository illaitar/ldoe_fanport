// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ExplosionCircleObjectComponent
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ExplosionCircleObjectComponent : ObjectComponentDescription
    {
        public readonly float Time;
        public readonly float Radius;
        public readonly string Sound;
        private readonly string _checkerId;

        // PORTED_RVA: 0x5faf930
        public ExplosionCircleObjectComponent(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = descrNode.GetFloat("time", 0f);
            Radius = descrNode.GetFloat("radius", 0f);
            Sound = descrNode.GetString("sound", string.Empty);
            _checkerId = descrNode.GetString("checker_id", string.Empty);
        }

        // PORTED_RVA: 0x5fafa88
        public bool Check(BattleContext context, ILocationObject throwableItem)
        {
            CharacterModel owner = throwableItem.GetProperty<CharacterModel>("owner");
            return context.References.LocationObjectCheckers[_checkerId].Check(context, owner, throwableItem, EmptyReasoner.Default);
        }

        // PORTED_RVA: 0x5fafc58
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fafc5c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
