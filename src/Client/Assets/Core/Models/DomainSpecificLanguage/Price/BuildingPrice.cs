// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.BuildingPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class BuildingPrice : Price
    {
        // PORTED_RVA: 0x4505c8c
        public BuildingPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4505c90
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            LocationModel locationModel = (LocationModel)entity;
            IEntity entity2 = arguments.GetEntity("player");
            int x = (int)arguments.GetLong("position_x");
            int y = (int)arguments.GetLong("position_y");
            return locationModel.BuilderModel.CheckRemoveFurniture(entity2, locationModel, x, y) == ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x4505f28
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IAwaiter<IEither<IValue, IFurnitureBuilding>> awaiter = RemoveBuilding(entity, arguments);
            return new PaymentResult(awaiter.IsCompleted && awaiter.GetResult().IsRight);
        }

        // PORTED_RVA: 0x4506354
        public override async IAwaiter<PaymentResult> PayAsync(IEntity entity, IArguments arguments = default)
        {
            return new PaymentResult((await RemoveBuilding(entity, arguments)).IsRight);
        }

        // PORTED_RVA: 0x45060c0
        private static IAwaiter<IEither<IValue, IFurnitureBuilding>> RemoveBuilding(IEntity entity, IArguments arguments)
        {
            LocationModel locationModel = (LocationModel)entity;
            IEntity entity2 = arguments.GetEntity("player");
            int x = (int)arguments.GetLong("position_x");
            int y = (int)arguments.GetLong("position_y");
            return locationModel.BuilderModel.RemoveFurniture(entity2, locationModel, x, y, true);
        }
    }
}
