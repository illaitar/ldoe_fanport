// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.VoidBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591, 1998

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public class VoidBuildingUpgraderDescription : TypedDescription, IBuildingUpgraderDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        public string UpgradeShopPackId
        {
            // PORTED_RVA: 0x4d84708
            get => string.Empty;
        }

        public string NextBuildingId
        {
            // PORTED_RVA: 0x4d84720
            get => string.Empty;
        }

        // PORTED_RVA: 0x4d84578
        public VoidBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d84580
        public ECheckBuilding CheckUpgradeAvailability(IBuilding building, IEntity entity, IBuilderModel builderModel, IArguments args, bool checkPrice = true)
        {
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4d84588
        public async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            return new Left<IValue, IBuilding>(null);
        }

        // PORTED_RVA: 0x4d84638
        public IPrice GetUpgradePrice(string buildingId)
        {
            return new FreePrice(EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4d846f0
        public string GetContentViewId(IEntity player)
        {
            return string.Empty;
        }
    }
}
