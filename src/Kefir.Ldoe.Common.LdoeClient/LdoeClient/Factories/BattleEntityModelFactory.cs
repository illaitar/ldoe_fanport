// PORTED_CLASS: LdoeClient.Factories.BattleEntityModelFactory
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Entities;

namespace LdoeClient.Factories
{
    public class BattleEntityModelFactory : IBattleEntityModelFactory
    {
        private readonly INow _battleNow;
        private readonly IEntityContext _entityContext;
        private readonly ITickModel _tickModel;

        // PORTED_RVA: 0x8a685c4
        public BattleEntityModelFactory(INow battleNow, IEntityContext entityContext, ITickModel tickModel)
        {
            _battleNow = battleNow;
            _entityContext = entityContext;
            _tickModel = tickModel;
        }

        // PORTED_RVA: 0x8a68624
        public IBattleEntityModel Create(int clientId, string playerIndex, IUpdater<IEntity> updater, LogChannel logChannel)
        {
            if (updater is EmptyUpdater<IBattleCharacterEntity> emptyUpdater)
            {
                return new EmptyEntityModel<IBattleCharacterEntity>(emptyUpdater);
            }

            if (updater is IUpdater<IBattleCharacterEntity> battleCharacterUpdater)
            {
                if (playerIndex == updater.Entity.Id)
                {
                    return new PlayerEntityModel(clientId, battleCharacterUpdater, _battleNow, _entityContext.Timers, logChannel);
                }

                return new BattleCharacterEntityModel(clientId, battleCharacterUpdater, _battleNow, _entityContext.Timers, logChannel);
            }

            if (updater is IUpdater<IEnemyEntity> enemyUpdater)
            {
                return new EnemyEntityModel(clientId, enemyUpdater);
            }

            if (updater is IUpdater<ILootContainerEntity> lootContainerUpdater)
            {
                return new LootContainerEntityModel(clientId, lootContainerUpdater, "loot_object", logChannel);
            }

            if (updater is IUpdater<IChestContainerEntity> chestContainerUpdater)
            {
                return new ChestContainerEntityModel(clientId, chestContainerUpdater, "chest", logChannel);
            }

            if (updater is IUpdater<ICarAlarmContainerEntity> carAlarmContainerUpdater)
            {
                return new CarAlarmContainerEntityModel(clientId, carAlarmContainerUpdater, "chest", logChannel);
            }

            if (updater is IUpdater<IContainerDoorZombieBossEntity> doorUpdater)
            {
                return new DoorEntityModel(clientId, doorUpdater);
            }

            if (updater is IUpdater<IClanChestEntity> clanChestUpdater)
            {
                return new ClanChestEntityModel(clientId, clanChestUpdater, "clan_chest", logChannel);
            }

            if (updater is IUpdater<IResourceItemEntity> resourceItemUpdater)
            {
                return new ResourceItemEntityModel(clientId, resourceItemUpdater);
            }

            if (updater is IUpdater<IResourceNodeExtendedEntity> resourceNodeExtendedUpdater)
            {
                return new ResourceNodeExtendedEntityModel(clientId, resourceNodeExtendedUpdater);
            }

            if (updater is IUpdater<IResourceNodeEntity> resourceNodeUpdater)
            {
                return new ResourceNodeEntityModel(clientId, resourceNodeUpdater);
            }

            if (updater is IUpdater<IShowerEntity> showerUpdater)
            {
                return new ShowerEntityModel(clientId, showerUpdater);
            }

            if (updater is IUpdater<IBikeEntity> bikeUpdater)
            {
                return new BikeEntityModel(clientId, bikeUpdater);
            }

            if (updater is IUpdater<IFurnitureEntity> furnitureUpdater)
            {
                return new FurnitureEntityModel(clientId, furnitureUpdater);
            }

            if (updater is IUpdater<IPvpChestEntity> pvpChestUpdater)
            {
                return new PvpChestEntityModel(clientId, pvpChestUpdater, "chest", _entityContext.Timers, logChannel);
            }

            if (updater is IUpdater<WorldObjectEntity> worldObjectUpdater)
            {
                return new WorldObjectModel(clientId, worldObjectUpdater);
            }

            if (updater is IUpdater<PoisonZoneEntity> poisonZoneUpdater)
            {
                return new PoisonZoneModel(clientId, poisonZoneUpdater, _entityContext.Timers);
            }

            ClientLogger.LogErrorFormat(LogChannel.ERROR, "Unknown entity id: {0}", updater.Entity.Description.Id);
            return null;
        }
    }
}
