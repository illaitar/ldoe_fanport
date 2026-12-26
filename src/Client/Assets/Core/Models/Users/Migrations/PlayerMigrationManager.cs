// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PlayerMigrationManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Models.Entities;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PlayerMigrationManager
    {
        private readonly FactoryBuilder _factory;
        private readonly References _references;
        private readonly ITsNow _tsNow;
        private readonly IUserEntity _userEntity;

        // PORTED_RVA: 0x6003ff4
        public PlayerMigrationManager(FactoryBuilder factory, References references, ITsNow tsNow, IUserEntity userEntity)
        {
            _factory = factory;
            _references = references;
            _tsNow = tsNow;
            _userEntity = userEntity;
        }

        // PORTED_RVA: 0x6004068
        public bool Migrate(IDictionary<string, object> node)
        {
            var context = new MigrationContext(_factory, _references, _tsNow, _userEntity);
            var migrationsNode = _references.Migrations.GetNode("0");
            var items = migrationsNode.GetNodeList("items");
            var playerNode = node.GetNode("player");
            var rawDataVersion = playerNode.GetInt("raw_data_version", 0);

            for (int i = rawDataVersion; i < items.Count; i++)
            {
                var itemNode = items[i];
                var type = itemNode.GetString("type", "");
                var migration = _factory.Build<IMigration>(type, new object[] { itemNode, context });
                migration.Migrate(node);
            }

            if (rawDataVersion < items.Count)
            {
                playerNode["raw_data_version"] = items.Count;
            }

            return rawDataVersion <= items.Count;
        }
    }
}
