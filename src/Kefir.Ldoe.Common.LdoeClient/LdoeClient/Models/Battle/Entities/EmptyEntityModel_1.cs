// PORTED_CLASS: LdoeClient.Models.Battle.Entities.EmptyEntityModel`1
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class EmptyEntityModel<T> : IBattleEntityModel where T : IEntity
    {
        private readonly EmptyUpdater<T> _emptyUpdater;

        // PORTED_RVA: 0x8602598
        public string Id
        {
            get
            {
                return _emptyUpdater.Entity.Id;
            }
        }

        // PORTED_RVA: 0x8602640
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _emptyUpdater.Entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
            }
        }

        // PORTED_RVA: 0x860278c
        public IEntityDescription Description
        {
            get
            {
                return _emptyUpdater.Entity.Description;
            }
        }

        // PORTED_RVA: 0x8602834
        public IEntity EntityForBehavior
        {
            get
            {
                return _emptyUpdater.Entity;
            }
        }

        // PORTED_RVA: 0x8602568
        public EmptyEntityModel(EmptyUpdater<T> emptyUpdater)
        {
            _emptyUpdater = emptyUpdater;
        }

        // PORTED_RVA: 0x860284c
        public void Dispose()
        {
        }
    }
}
