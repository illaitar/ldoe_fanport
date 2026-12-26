// PORTED_CLASS: LdoeClient.Models.Battle.Entities.BattleEntityContainer
using Framework.Legacy.Ecs.Entity;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class BattleEntityContainer : IBattleEntityContainer
    {
        private IBattleEntityModel _server;
        private IBattleEntityModel _simulated;
        private string _id;
        private ICharacterDescription _characterDescription;
        private IEntityDescription _description;
        private int _initCount;

        // PORTED_RVA: 0x8a36ca0
        public event AddContainerHandler ServerAdded;

        // PORTED_RVA: 0x8a36dd8
        public event RemoveContainerHandler ServerRemoved;

        // PORTED_RVA: 0x8a36f10
        public event AddContainerHandler SimulatedAdded;

        // PORTED_RVA: 0x8a37048
        public event RemoveContainerHandler SimulatedRemoved;

        // PORTED_RVA: 0x8a375ec
        public string Id
        {
            get
            {
                return _id;
            }
        }

        // PORTED_RVA: 0x8a375f4
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _characterDescription;
            }
        }

        // PORTED_RVA: 0x8a375fc
        public IEntityDescription Description
        {
            get
            {
                return _description;
            }
        }

        // PORTED_RVA: 0x8a37604
        public int InitCount
        {
            get
            {
                return _initCount;
            }
        }

        // PORTED_RVA: 0x8a374a8
        public bool IsServerExist
        {
            get
            {
                return _server != null;
            }
        }

        // PORTED_RVA: 0x8a375b4
        public bool IsSimulatedExist
        {
            get
            {
                return _simulated != null;
            }
        }

        // PORTED_RVA: 0x8a37180
        public void AddServerModel(IBattleEntityModel model, bool isFirstUpdate)
        {
            _server = model;
            _id = model.Id;
            _characterDescription = model.CharacterDescription;
            _description = model.Description;
            _initCount++;
            if (ServerAdded != null)
            {
                ServerAdded(this, isFirstUpdate);
            }
        }

        // PORTED_RVA: 0x8a37364
        public void AddSimulatedModel(IBattleEntityModel model, bool isFirstUpdate)
        {
            _simulated = model;
            if (SimulatedAdded != null)
            {
                SimulatedAdded(this, isFirstUpdate);
            }
        }

        // PORTED_RVA: 0x8a373b8
        public void RemoveServerModel(bool instance)
        {
            if (_server != null)
            {
                _server.Dispose();
                if (ServerRemoved != null)
                {
                    ServerRemoved(this, instance);
                }

                _server = null;
            }
        }

        // PORTED_RVA: 0x8a374b8
        public void RemoveSimulatedModel(bool instance)
        {
            if (_simulated != null)
            {
                _simulated.Dispose();
                _initCount--;
                if (SimulatedRemoved != null)
                {
                    SimulatedRemoved(this, instance);
                }

                _simulated = null;
            }
        }

        // PORTED_RVA: 0x8a375c4
        public void Clear()
        {
            RemoveServerModel(true);
            RemoveSimulatedModel(true);
            _initCount = 0;
        }

        // PORTED_RVA: 0x65b2048
        public T Server<T>() where T : IBattleEntityModel
        {
            return (T)_server;
        }

        // PORTED_RVA: 0x65b2180
        public T Simulated<T>() where T : IBattleEntityModel
        {
            return (T)_simulated;
        }

        // PORTED_RVA: 0x8a3760c
        public BattleEntityContainer()
        {
        }
    }
}
