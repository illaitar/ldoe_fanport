// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadCellFactory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadCellFactory
    {
        private readonly GameManager _manager;
        private readonly VisualTreeAsset _template;
        private readonly TrophyRoadCellPartTemplates _parts;
        private readonly Func<string, Sprite> _getSprite;

        // PORTED_RVA: 0x4d70db0
        public bool HasTemplate => _template != null;

        // PORTED_RVA: 0x4d70cd8
        public TrophyRoadCellFactory(GameManager manager, VisualTreeAsset template, TrophyRoadCellPartTemplates parts)
        {
            _manager = manager;
            _template = template;
            _parts = parts;
            _getSprite = _manager.LoadManager.GetSprite;
        }

        // PORTED_RVA: 0x4d70e10
        public TrophyRoadCellContainer CreateView(VisualElement parent)
        {
            TrophyRoadCellContainer view = UiToolkitViewUtils.Clone<TrophyRoadCellContainer>(_template, parent);
            view.Build(_parts);
            return view;
        }

        // PORTED_RVA: 0x4d70e84
        public TrophyRoadCellBinder CreateBinder(TrophyRoadCellContainer view)
        {
            return new TrophyRoadCellBinder(_manager, view, _getSprite);
        }
    }
}
