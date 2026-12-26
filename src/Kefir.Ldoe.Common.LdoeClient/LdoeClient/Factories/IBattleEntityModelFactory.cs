// PORTED_CLASS: LdoeClient.Factories.IBattleEntityModelFactory
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;

namespace LdoeClient.Factories
{
    public interface IBattleEntityModelFactory
    {
        IBattleEntityModel Create(int clientId, string playerIndex, IUpdater<IEntity> updater, LogChannel logChannel);
    }
}
