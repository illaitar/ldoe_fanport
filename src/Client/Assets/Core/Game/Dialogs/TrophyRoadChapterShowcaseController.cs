// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterShowcaseController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterShowcaseController : IDisposable
    {
        private const int CellLimit = 6;

        private readonly GameManager _manager;
        private readonly NewTrophyRoadChapterContainer _view;
        private readonly TrophyRoadCellFactory _cellFactory;
        private readonly List<TrophyRoadCellBinder> _cells;
        private TrophyRoadChapterModel _chapter;

        // PORTED_RVA: 0x4da09b8
        public TrophyRoadChapterShowcaseController(GameManager manager, NewTrophyRoadChapterContainer view, TrophyRoadCellFactory cellFactory)
        {
            _cells = new List<TrophyRoadCellBinder>();
            _manager = manager;
            _view = view;
            _cellFactory = cellFactory;
        }

        // PORTED_RVA: 0x4da0a84
        public void Bind(TrophyRoadChapterModel chapter)
        {
            _chapter = chapter;
        }

        // PORTED_RVA: 0x4da0a8c
        public void Unbind()
        {
            _chapter = null;
        }

        // PORTED_RVA: 0x4da0a98
        public void Refresh()
        {
            if (_chapter == null)
            {
                return;
            }

            bool isVisible = _chapter.IsCollapsed;
            ApplyPresence(isVisible);
            if (isVisible)
            {
                ApplyRewards();
            }
        }

        // PORTED_RVA: 0x4da0c10
        public void Dispose()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i].Dispose();
            }

            _cells.Clear();
        }

        // PORTED_RVA: 0x4da0b6c
        private void ApplyPresence(bool isVisible)
        {
            UiToolkitViewUtils.SetDisplayed(_view.ShowcaseAnchor, isVisible);
            UiToolkitViewUtils.SetDisplayed(_view.RewardsPanel, isVisible);
        }

        // PORTED_RVA: 0x4da0d80
        private void ApplyRewards()
        {
            if (_view.RewardsPanel == null || !_cellFactory.HasTemplate)
            {
                return;
            }

            int index = 0;
            foreach (SingleRewardInfo reward in _chapter.Chapter.GetChapterShowcaseRewardsInfo(_manager))
            {
                if (index >= CellLimit)
                {
                    break;
                }

                TrophyRoadCellBinder cell = GetOrCreateCell(index);
                cell.SetDisplayed(true);
                cell.Bind(reward);
                index++;
            }

            int totalCells = _view.ShowcaseCells.Count;
            while (index < totalCells)
            {
                GetOrCreateCell(index).SetDisplayed(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4da1168
        private TrophyRoadCellBinder GetOrCreateCell(int index)
        {
            if (index < _cells.Count)
            {
                return _cells[index];
            }

            TrophyRoadCellBinder binder = _cellFactory.CreateBinder(GetCellView(index));
            _cells.Add(binder);
            return binder;
        }

        // PORTED_RVA: 0x4da1288
        private TrophyRoadCellContainer GetCellView(int index)
        {
            if (index < _view.ShowcaseCells.Count)
            {
                return _view.ShowcaseCells[index];
            }

            TrophyRoadCellContainer cellView = _cellFactory.CreateView(_view.RewardsPanel);
            _view.ShowcaseCells.Add(cellView);
            return cellView;
        }
    }
}
