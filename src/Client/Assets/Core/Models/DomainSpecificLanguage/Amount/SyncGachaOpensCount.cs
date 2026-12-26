// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncGachaOpensCount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using LdoeClient.Models.Gacha;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncGachaOpensCount : Amount
    {
        private readonly string _gachaId;

        // PORTED_RVA: 0x47ea6a8
        public SyncGachaOpensCount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gachaId = descrNode.GetString("gacha_id", string.Empty);
        }

        // PORTED_RVA: 0x47ea738
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetGachaModel(entity).OpensCount;
        }

        // PORTED_RVA: 0x47ea7f4
        public IGachaModel GetGachaModel(IEntity entity)
        {
            return entity.Context.SyncModels.UserModel.GachasModel[_gachaId];
        }
    }
}
