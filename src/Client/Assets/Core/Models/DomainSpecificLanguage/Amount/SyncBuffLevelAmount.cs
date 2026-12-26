// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncBuffLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using LdoeClient.Models;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncBuffLevelAmount : Amount
    {
        private readonly string _buff;

        // PORTED_RVA: 0x47e9be8
        public SyncBuffLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buff = descrNode.GetString("buff", string.Empty);
        }

        // PORTED_RVA: 0x47e9c78
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            ((Player)entity).Context.SyncModels.UserModel.BuffsModel.TryGetModel(_buff, out BuffModel buffModel);
            return buffModel.Level;
        }

        // PORTED_RVA: 0x47e9e24
        public BuffModel GetBuffModel(IEntity entity)
        {
            return ((Player)entity).Context.SyncModels.UserModel.BuffsModel.TryGetModel(_buff, out BuffModel buffModel)
                ? buffModel
                : null;
        }
    }
}
