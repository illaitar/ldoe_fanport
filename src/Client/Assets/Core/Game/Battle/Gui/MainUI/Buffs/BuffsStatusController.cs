// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffsStatusController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffsStatusController : global::Assets.Core.Game.ControllerBase
    {
        private const int GeneralSlotIndex = 0;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _alphaAnimation;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffsStatusContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionsController _descriptionsController;
        private global::Assets.Core.Models.Effects.ActivePerksProvider _activePerksProvider;
        private bool _generalActive;
        private global::System.Nullable<global::Assets.Core.Models.PlayerPerks.ItemPerkGroup> _openGroup;

        // PORTED_RVA: 0x4cfdb48
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionsController descriptionsController)
        {
            _manager = manager;
            _descriptionsController = descriptionsController;
            _descriptionsController.Closed += OnDescriptionsClosed;
            _root.SetActive(false);

            var cells = _container.Cells;
            for (int i = 0; i < cells.Count; i++)
            {
                cells[i].Init((global::Assets.Core.Models.PlayerPerks.ItemPerkGroup)i, manager.Player.BuffProgress);
                cells[i].Clicked += OnCellClicked;
            }

            _activePerksProvider = new global::Assets.Core.Models.Effects.ActivePerksProvider(manager);
            _activePerksProvider.PerkActivated += OnItemPerkActivated;
            _activePerksProvider.PerkEnded += OnItemPerkEnded;
            _activePerksProvider.Attach();

            _manager.ModelView.SecondsRate.OnTick += OnSecondsTick;

            var activePerks = _activePerksProvider.GetActive();
            if (activePerks.Count > 0)
            {
                Show(activePerks);
            }
        }

        // PORTED_RVA: 0x4cfdfc8
        private void OnCellClicked(global::Assets.Core.Models.PlayerPerks.ItemPerkGroup group, int visibleIndex)
        {
            _openGroup = group;
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Models.Effects.ActiveItemPerkInfo>, global::Assets.Core.Models.Effects.ActiveItemPerkInfo>.Get(out var groupPerks))
            {
                foreach (var perk in _activePerksProvider.GetActive())
                {
                    if (perk.Group.HasValue && perk.Group.Value == group)
                    {
                        groupPerks.Add(perk);
                    }
                }
                _descriptionsController.Show(group, visibleIndex, groupPerks, _generalActive);
            }
        }

        // PORTED_RVA: 0x4cfe4bc
        private void OnDescriptionsClosed()
        {
            _openGroup = null;
        }

        // PORTED_RVA: 0x4cfe4c4
        private void OnItemPerkActivated(global::Assets.Core.Models.Effects.ActiveItemPerkInfo info)
        {
            Show(_activePerksProvider.GetActive());
        }

        // PORTED_RVA: 0x4cfe4f0
        private void OnItemPerkEnded(string perkId, int grade)
        {
            Show(_activePerksProvider.GetActive());
        }

        // PORTED_RVA: 0x4cfdf3c
        private void Show(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Effects.ActiveItemPerkInfo> activePerks)
        {
            if (!_root.activeSelf)
            {
                _root.SetActive(true);
                _alphaAnimation.Stop();
                _alphaAnimation.ClearCallbacks();
                _alphaAnimation.Play(false, null);
            }
            UpdateCells(activePerks);
        }

        // PORTED_RVA: 0x4cfe51c
        private void UpdateCells(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Effects.ActiveItemPerkInfo> activePerks)
        {
            var cells = _container.Cells;
            double now = _manager.TsNow.Now;
            bool generalActive = false;
            bool otherActive = false;
            int visibleIndex = 0;
            int openGroupVisibleIndex = -1;
            int openGroupCount = 0;

            for (int i = 0; i < cells.Count; i++)
            {
                var group = (global::Assets.Core.Models.PlayerPerks.ItemPerkGroup)i;
                int count = 0;
                global::Assets.Core.Models.Effects.ActiveItemPerkInfo? oldest = null;

                foreach (var perk in activePerks)
                {
                    if (perk.Group.HasValue && perk.Group.Value == group)
                    {
                        count++;
                        if (!oldest.HasValue || GetStartTs(perk) < GetStartTs(oldest.Value))
                        {
                            oldest = perk;
                        }
                    }
                }

                if (count == 0)
                {
                    cells[i].Hide();
                }
                else
                {
                    cells[i].Show(visibleIndex, count, oldest.Value, now);
                    if (_openGroup.HasValue && _openGroup.Value == group)
                    {
                        openGroupVisibleIndex = visibleIndex;
                        openGroupCount = count;
                    }
                    if (i == GeneralSlotIndex)
                    {
                        generalActive = true;
                    }
                    else
                    {
                        otherActive = true;
                    }
                    visibleIndex++;
                }
            }

            _container.Separator.SetActive(generalActive && otherActive);
            _generalActive = generalActive;
            RefreshOpenDescriptions(activePerks, generalActive, openGroupVisibleIndex, openGroupCount);
        }

        // PORTED_RVA: 0x4cfeb44
        private void RefreshOpenDescriptions(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Effects.ActiveItemPerkInfo> activePerks, bool generalActive, int openGroupVisibleIndex, int openGroupCount)
        {
            if (!_openGroup.HasValue)
            {
                return;
            }
            if (openGroupCount == 0)
            {
                _descriptionsController.Hide();
                return;
            }

            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Models.Effects.ActiveItemPerkInfo>, global::Assets.Core.Models.Effects.ActiveItemPerkInfo>.Get(out var groupPerks))
            {
                foreach (var perk in activePerks)
                {
                    if (perk.Group.HasValue && perk.Group.Value == _openGroup.Value)
                    {
                        groupPerks.Add(perk);
                    }
                }
                _descriptionsController.Show(_openGroup.Value, openGroupVisibleIndex, groupPerks, generalActive);
            }
        }

        // PORTED_RVA: 0x4cfeb38
        private static double GetStartTs(global::Assets.Core.Models.Effects.ActiveItemPerkInfo perk)
        {
            return perk.EndTs - perk.TotalSeconds;
        }

        // PORTED_RVA: 0x4cff088
        private void OnSecondsTick()
        {
            double now = _manager.TsNow.Now;
            foreach (var cell in _container.Cells)
            {
                cell.Tick(now);
            }
        }

        // PORTED_RVA: 0x4cff250
        public override void Dispose()
        {
            if (_alphaAnimation != null)
            {
                _alphaAnimation.Stop();
            }
            _descriptionsController.Closed -= OnDescriptionsClosed;
            if (_activePerksProvider != null)
            {
                _activePerksProvider.Detach();
                _activePerksProvider.PerkActivated -= OnItemPerkActivated;
                _activePerksProvider.PerkEnded -= OnItemPerkEnded;
                _activePerksProvider = null;
            }
            foreach (var cell in _container.Cells)
            {
                cell.Clicked -= OnCellClicked;
                cell.Dispose();
            }
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
        }

        // PORTED_RVA: 0x4cff5d0
        public BuffsStatusController()
        {
        }
    }
}
