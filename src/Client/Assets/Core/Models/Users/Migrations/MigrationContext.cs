// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Models.Entities;

namespace Assets.Core.Models.Users.Migrations
{
    public class MigrationContext
    {
        // PORTED_RVA: 0x5ffc8c4
        // PORTED_RVA: 0x5ffc8cc
        public FactoryBuilder Factory { get; private set; }

        // PORTED_RVA: 0x5ffc8d4
        // PORTED_RVA: 0x5ffc8dc
        public References References { get; private set; }

        // PORTED_RVA: 0x5ffc8e4
        // PORTED_RVA: 0x5ffc8ec
        public ITsNow TsNow { get; private set; }

        // PORTED_RVA: 0x5ffc8f4
        public IUserEntity UserEntity { get; }

        // PORTED_RVA: 0x5ffc8fc
        public MigrationContext(FactoryBuilder factory, References references, ITsNow tsNow, IUserEntity userEntity)
        {
            Factory = factory;
            References = references;
            TsNow = tsNow;
            UserEntity = userEntity;
        }
    }
}
