// PORTED_CLASS: Assets.Core.Models.Builder.WallDecorBreakTracker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Builder
{
    public sealed class WallDecorBreakTracker
    {
        private const string DamageSource = "wall_decor_break_cascade";
        private readonly IBuilderModel _builderModel;
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly Dictionary<IFurnitureBuilding, IGradableBuilding> _watchedWallByDecor = new Dictionary<IFurnitureBuilding, IGradableBuilding>();
        private bool _isDetached;

        // PORTED_RVA: 0x5e749ac
        public WallDecorBreakTracker(IBuilderModel builderModel, Player player, LocationModel location)
        {
            _builderModel = builderModel;
            _player = player;
            _location = location;
            Subscribe();
        }

        // PORTED_RVA: 0x5e75008
        public void Attach()
        {
            if (_isDetached)
            {
                _isDetached = false;
                Subscribe();
            }
        }

        // PORTED_RVA: 0x5e7501c
        public void Detach()
        {
            if (!_isDetached)
            {
                _isDetached = true;
                Unsubscribe();
            }
        }

        // PORTED_RVA: 0x5e74a80
        private void Subscribe()
        {
            _builderModel.OnAddWallDecorBuilding += OnWallDecorAdded;
            _builderModel.OnRemoveWallDecorBuilding += OnWallDecorRemoved;
            _builderModel.OnTranslateWallDecorBuilding += OnWallDecorTranslated;
            foreach (IFurnitureBuilding decor in _builderModel.WallDecors.Values)
            {
                WatchWallFor(decor);
            }
        }

        // PORTED_RVA: 0x5e75034
        private void Unsubscribe()
        {
            _builderModel.OnAddWallDecorBuilding -= OnWallDecorAdded;
            _builderModel.OnRemoveWallDecorBuilding -= OnWallDecorRemoved;
            _builderModel.OnTranslateWallDecorBuilding -= OnWallDecorTranslated;
            foreach (IGradableBuilding wall in _watchedWallByDecor.Values)
            {
                wall.BrokenStateChanged -= OnWallBrokenStateChanged;
            }
            _watchedWallByDecor.Clear();
        }

        // PORTED_RVA: 0x5e75474
        private void WatchWallFor(IFurnitureBuilding decor)
        {
            if (_watchedWallByDecor.ContainsKey(decor))
            {
                return;
            }

            if (_builderModel.TryGetWallModel(decor.X, decor.Y, out IGradableBuilding wall))
            {
                _watchedWallByDecor[decor] = wall;
                wall.BrokenStateChanged += OnWallBrokenStateChanged;
            }
        }

        // PORTED_RVA: 0x5e75720
        private void UnwatchWallFor(IFurnitureBuilding decor)
        {
            if (_watchedWallByDecor.TryGetValue(decor, out IGradableBuilding wall))
            {
                _watchedWallByDecor.Remove(decor);
                wall.BrokenStateChanged -= OnWallBrokenStateChanged;
            }
        }

        // PORTED_RVA: 0x5e75878
        private void OnWallDecorAdded(IFurnitureBuilding decor)
        {
            WatchWallFor(decor);
        }

        // PORTED_RVA: 0x5e7587c
        private void OnWallDecorRemoved(IFurnitureBuilding decor)
        {
            UnwatchWallFor(decor);
        }

        // PORTED_RVA: 0x5e75880
        private void OnWallDecorTranslated(IFurnitureBuilding decor, int oldX, int oldY, int newX, int newY)
        {
            UnwatchWallFor(decor);
            WatchWallFor(decor);
        }

        // PORTED_RVA: 0x5e758a8
        private void OnWallBrokenStateChanged(IBuilding wall, bool isBroken)
        {
            if (isBroken && _builderModel.TryGetWallDecorModel(wall.X, wall.Y, out IFurnitureBuilding decor) && !decor.IsBroken)
            {
                decor.DamageBuilding(_player, _location, decor.GetHealth(_location), false, DamageSource, string.Empty);
            }
        }
    }
}
