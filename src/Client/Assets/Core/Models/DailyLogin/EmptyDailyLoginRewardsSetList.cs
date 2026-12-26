// PORTED_CLASS: Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DailyLogin
{
    public class EmptyDailyLoginRewardsSetList : IDailyLoginRewardsSetList, IIdentified
    {
        // PORTED_RVA: 0x5e2c640
        public string Id => string.Empty;

        // PORTED_RVA: 0x5e2c658
        public bool SkipOnlyForAds => false;

        // PORTED_RVA: 0x5e2c660
        public IRequirement ActiveRequirement => Requirement.ExpliticTrueRequirement;

        public IAmount StartTs { get; }
        public IAmount EndTs { get; }

        // PORTED_RVA: 0x5e2c6c8
        public IList<DailyLoginDialogWeekDescription> Weeks => new List<DailyLoginDialogWeekDescription>();

        // PORTED_RVA: 0x5e2c730
        public PaymentDescription SkipDayPayment => null;

        // PORTED_RVA: 0x5e2c738
        public int AllRewardsCount => 0;

        // PORTED_RVA: 0x5e2c740
        public string HeaderTerm => string.Empty;

        // PORTED_RVA: 0x5e2c758
        public EmptyDailyLoginRewardsSetList()
        {
            StartTs = FactoryManager.Factory.Build<IAmount>(0);
            EndTs = FactoryManager.Factory.Build<IAmount>(0);
        }
    }
}
