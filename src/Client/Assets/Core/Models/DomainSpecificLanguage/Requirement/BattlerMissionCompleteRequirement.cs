// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BattlerMissionCompleteRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.BattlerData;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BattlerMissionCompleteRequirement : Requirement
    {
        private readonly string _missionId;

        // PORTED_RVA: 0x47500b0
        public BattlerMissionCompleteRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _missionId = descrNode.GetString("mission_id", "");
        }

        // PORTED_RVA: 0x4750164
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IEither<IValue, IBattlerMission> either = entity.Context.SyncModels.UserEntities.UserEntity.BattlerModel.Get(_missionId);
            if (!either.IsRight)
            {
                return false;
            }
            return either.AsRight.IsOnceCompleted;
        }
    }
}
