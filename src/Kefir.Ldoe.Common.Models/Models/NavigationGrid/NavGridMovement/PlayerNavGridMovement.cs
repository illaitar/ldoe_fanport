// PORTED_CLASS: Models.NavigationGrid.NavGridMovement.PlayerNavGridMovement
using Models.Maths;
using Models.NavigationGrid.NavGridRaycaster;

namespace Models.NavigationGrid.NavGridMovement
{
    public class PlayerNavGridMovement : NavGridMovement
    {
        // PORTED_RVA: 0x8b11a44
        public PlayerNavGridMovement(INavGridRaycaster raycaster, int velocityIterations)
            : base(raycaster, velocityIterations)
        {
        }

        // PORTED_RVA: 0x8b11a80
        public override void Move(Vector2D position, int cellIndex, byte nodeIndex, Vector2D offset, out Vector2D resultPosition, out int resultCellIndex, out byte resultNodeIndex)
        {
            InnerMove(position, cellIndex, nodeIndex, offset, false, out resultPosition, out resultCellIndex, out resultNodeIndex);
        }
    }
}
