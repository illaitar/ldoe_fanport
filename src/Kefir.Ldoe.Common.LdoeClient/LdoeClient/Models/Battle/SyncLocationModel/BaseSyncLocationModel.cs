// PORTED_CLASS: LdoeClient.Models.Battle.SyncLocationModel.BaseSyncLocationModel
using Models.Maths;
using Models.Model.BuilderSettings;
using Models.Model.HidingZoneDescription;
using Models.Model.NavigationDescription;
using Models.NavigationGrid.NavGrid;

namespace LdoeClient.Models.Battle.SyncLocationModel
{
    public abstract class BaseSyncLocationModel : ISyncLocationModel
    {
        public abstract Int2 GridSize { get; }
        public abstract float CellSize { get; }
        public abstract INavigationDescription Navigation { get; }
        public abstract float LeaveBorderSize { get; }
        public abstract Vector2D Size { get; }
        public abstract bool IsBuilderAvailable { get; }
        public abstract IBuilderSettingsDescription BuilderSettings { get; }
        public abstract IHidingZoneDescription HidingZone { get; }
        public abstract string Id { get; }

        public abstract void Initialize(INavGrid navGrid);

        // PORTED_RVA: 0x8a1b164
        protected BaseSyncLocationModel()
        {
        }
    }
}
