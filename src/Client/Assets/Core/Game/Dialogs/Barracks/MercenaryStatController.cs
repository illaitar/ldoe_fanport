// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryStatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryStatController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform container;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatItemView> _statCells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatItemView>();
        private global::Assets.Core.Manager.GameManager _gameManager;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatItemView _statPrefab;

        public int StatsCount
        {
            // PORTED_RVA: 0x52bde0c
            get => _statCells.Count;
        }

        // PORTED_RVA: 0x52bcf98
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            _statPrefab = _gameManager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetComponent<global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatItemView>("prefab_StatsItem");
            Clear();
        }

        // PORTED_RVA: 0x52bdc78
        public void SetStat(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.StatViewDescription viewDescription, double value)
        {
            var view = global::UnityEngine.Object.Instantiate(_statPrefab, container);
            view.UpdateMercenaryData(_gameManager, viewDescription.Caption, viewDescription.AmountAdditionalString, viewDescription.Icon, value, viewDescription.AmountAdditionalMultiplier);
            view.SetActive(true);
            _statCells.Add(view);
        }

        // PORTED_RVA: 0x52bdc74
        public void Dispose()
        {
            Clear();
        }

        // PORTED_RVA: 0x52bde5c
        private void Clear()
        {
            foreach (var cell in _statCells)
            {
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _statCells.Clear();
        }

        // PORTED_RVA: 0x52bdff8
        public MercenaryStatController() { }
    }
}
