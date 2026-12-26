// PORTED_CLASS: LdoeClient.Models.Gacha.GachasModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Gacha;

namespace LdoeClient.Models.Gacha
{
    public class GachasModel : IGachasModel, IEnumerable<IGachaModel>, IEnumerable
    {
        private readonly IDictionary<string, IGachaModel> _gachas = new Dictionary<string, IGachaModel>();

        // PORTED_RVA: 0x89a1d14
        // PORTED_RVA: 0x89a1db0
        public event GachasHandler Added;

        // PORTED_RVA: 0x89a1e4c
        // PORTED_RVA: 0x89a1ee8
        public event GachasHandler Removed;

        // PORTED_RVA: 0x89a2ba0
        public IGachaModel this[string id] => _gachas[id];

        // PORTED_RVA: 0x89a1f84
        public GachasModel(IUpdater<IUserEntity> updater, IModels<IGacha> gachas, ITickModel tickModel, INow userNow)
        {
            foreach (var gacha in gachas)
            {
                var model = new GachaModel(updater, gacha, userNow);
                _gachas.Add(gacha.Id, model);
                model.EnableChanged += OnEnableChanged;
            }
            tickModel.Tick += OnTick;
        }

        // PORTED_RVA: 0x89a260c
        private void OnEnableChanged(string id, bool oldValue, bool newValue)
        {
            if (!oldValue && newValue)
            {
                CallAdded(id);
            }
            if (oldValue && !newValue)
            {
                CallRemoved(id);
            }
        }

        // PORTED_RVA: 0x89a26c4
        private void OnTick()
        {
            foreach (var gacha in _gachas.Values)
            {
                gacha.Tick();
            }
        }

        // PORTED_RVA: 0x89a2a4c
        public bool TryGetGacha(string id, out IGachaModel gacha)
        {
            return _gachas.TryGetValue(id, out gacha);
        }

        // PORTED_RVA: 0x89a268c
        private void CallAdded(string id)
        {
            Added?.Invoke(id);
        }

        // PORTED_RVA: 0x89a26a8
        private void CallRemoved(string id)
        {
            Removed?.Invoke(id);
        }

        // PORTED_RVA: 0x89a2b08
        // PORTED_RVA: 0x89a2b74
        // PORTED_RVA: 0x89a2c48
        // PORTED_RVA: 0x89a2c64
        // PORTED_RVA: 0x89a3014
        // PORTED_RVA: 0x89a30c4
        // PORTED_RVA: 0x89a30cc
        // PORTED_RVA: 0x89a3104
        public IEnumerator<IGachaModel> GetEnumerator()
        {
            foreach (var gacha in _gachas.Values)
            {
                if (gacha.Enabled)
                {
                    yield return gacha;
                }
            }
        }

        // PORTED_RVA: 0x89a2b9c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
