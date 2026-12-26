// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncCumulativePackLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.CumulativePack;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncCumulativePackLevelAmount : Amount
    {
        // PORTED_RVA: 0x47e9fc8
        public SyncCumulativePackLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e9fd0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            IEntitiesModel entitiesModel = player.Context.SyncModels.EntitiesModel;
            ICumulativePackModel cumulativePack = player.Context.SyncModels.UserModel.CumulativePackModel;
            long points = cumulativePack.Points;
            if (entitiesModel.IsPlayerContainerExist)
            {
                IPlayerEntityModel serverPlayer = entitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
                points = serverPlayer.CumulativePackPoints + cumulativePack.Points - cumulativePack.CurrentBattlePoints;
            }
            return player.Context.SyncModels.UserModel.CumulativePackModel.Description.GetCumulativePackLevel(points);
        }
    }
}
