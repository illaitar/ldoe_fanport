// PORTED_CLASS: Assets.Core.Models.Actions.EmptyActionDescription
using System;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class EmptyActionDescription : IActionDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5f68aa8
        // PORTED_RVA: 0x5f68cd8
        public static IActionDescription Instance { get; } = new EmptyActionDescription();

        // PORTED_RVA: 0x5f68b00
        public string Id => string.Empty;

        // PORTED_RVA: 0x5f68b18
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5f68b20
        public IPrice Price { get; }

        // PORTED_RVA: 0x5f68b28
        public IReward Reward { get; }

        // PORTED_RVA: 0x5f68b30
        public bool Check(IEntity entity, IArguments arguments = null)
        {
            return true;
        }

        // PORTED_RVA: 0x5f68b38
        public void Make(IEntity entity, IArguments arguments = null)
        {
        }

        // PORTED_RVA: 0x5f68b3c
        public IAwaiter<ValueTuple<bool, IRewardResult>> MakeAsync(IEntity entity, IArguments arguments = null)
        {
            return null;
        }

        // PORTED_RVA: 0x5f68b44
        public EmptyActionDescription()
        {
            Requirement = new TrueRequirement(Consts.TrueRequirementNode);
            Price = new FreePrice(Consts.FreePriceNode);
            Reward = new EmptyReward(EmptyRaw.Default);
        }
    }
}
