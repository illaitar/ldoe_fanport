// PORTED_CLASS: LdoeClient.Models.UserEntities
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Models.Entities;
using Models.Model.HybridStorageModel;
using Models.Model.Ratings.Description;

namespace LdoeClient.Models
{
    public class UserEntities : IEntities
    {
        private readonly IUserEntity _userEntity;
        private readonly IUserTempEntity _userTempEntity;
        private readonly IClanEntity _clanEntity;
        private readonly IDormitoryEntity _dormitoryEntity;
        private readonly IQuickRatingGroupEntity _quickRatingGroupEntity;

        // PORTED_RVA: 0x894c720
        public IUserEntity UserEntity => _userEntity;

        // PORTED_RVA: 0x894c728
        public IUserTempEntity UserTempEntity => _userTempEntity;

        // PORTED_RVA: 0x894c730
        public IClanEntity ClanEntity => _clanEntity;

        // PORTED_RVA: 0x894c738
        public IDormitoryEntity DormitoryEntity => _dormitoryEntity;

        // PORTED_RVA: 0x894c740
        public IQuickRatingGroupEntity QuickRatingGroupEntity => _quickRatingGroupEntity;

        // PORTED_RVA: 0x894bc2c
        public UserEntities(IEntityContext entityContext)
        {
            IDictionaryCollection<IEntityDescription> entities = entityContext.References.Get<IEntityDescription>("entities");
            _userEntity = new UserEntity(null, entities["user"], entityContext);
            _userTempEntity = new UserTempEntity(null, entities["user_temp"], entityContext, entityContext.References.Get<ClientTournamentRule>("tournaments_client").Keys);
            _clanEntity = new ClanEntity(null, entities["clan"], entityContext, entityContext.References.Get<ClientTournamentRule>("tournaments_client").Keys);
            _dormitoryEntity = new DormitoryEntity(null, entities["dormitory"], entityContext);
            _quickRatingGroupEntity = new QuickRatingGroupEntity(null, entities["quick_rating_group"], entityContext);
        }

        // PORTED_RVA: 0x894c470
        public void Reset()
        {
            _userEntity.From(ResetValue.Instance);
            _userTempEntity.From(ResetValue.Instance);
            _clanEntity.From(ResetValue.Instance);
            _dormitoryEntity.From(ResetValue.Instance);
            _quickRatingGroupEntity.From(ResetValue.Instance);
        }
    }
}
