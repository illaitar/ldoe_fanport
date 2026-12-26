// PORTED_CLASS: Models.NavigationGrid.NavGridPathfinder.NavGridPathfinder
using Models.NavigationGrid.NavGrid;

namespace Models.NavigationGrid.NavGridPathfinder
{
    public abstract class NavGridPathfinder
    {
        protected readonly INavGrid _navGrid;

        // PORTED_RVA: 0x8b1179c
        protected NavGridPathfinder(INavGrid navGrid)
        {
            _navGrid = navGrid;
        }
    }
}
