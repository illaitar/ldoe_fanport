// PORTED_CLASS: LdoeClient.Models.Migration.Migrations
#pragma warning disable 0414
using System.Collections.Generic;

namespace LdoeClient.Models.Migration
{
    public class Migrations : IMigrations
    {
        private readonly IDictionary<int, IMigration> _migrations = new Dictionary<int, IMigration>();
        private readonly IList<int> _versions = new List<int>();

        // PORTED_RVA: 0x8980a94
        public Migrations()
        {
        }
    }
}
