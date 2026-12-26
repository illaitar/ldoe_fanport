// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.BaseMigrationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public abstract class BaseMigrationData : TypedDescription, IMigrationData, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x6049e10
        protected BaseMigrationData(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
        }
    }
}
