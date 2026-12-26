// PORTED_CLASS: Assets.Core.Models.Users.Migrations.Migration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Models.Users.Migrations
{
    public abstract class Migration : IMigration
    {
        protected readonly MigrationContext Context;

        // PORTED_RVA: 0x5ffc894
        protected Migration(IDictionary<string, object> node, MigrationContext context)
        {
            Context = context;
        }

        public abstract void Migrate(IDictionary<string, object> node);
    }
}
