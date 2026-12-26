// PORTED_CLASS: Models.NavigationGrid.NavGridMovement.NavGridMovement
using Models.Maths;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGrid.NavGridRaycaster;
using Models.NavigationGrid.Utils;

namespace Models.NavigationGrid.NavGridMovement
{
    public abstract class NavGridMovement : INavGridMovement
    {
        private readonly INavGridRaycaster _raycaster;
        private readonly int _velocityIterations;

        // PORTED_RVA: 0x8b117cc
        protected NavGridMovement(INavGridRaycaster raycaster, int velocityIterations)
        {
            _raycaster = raycaster;
            _velocityIterations = velocityIterations;
        }

        public abstract void Move(Vector2D position, int cellIndex, byte nodeIndex, Vector2D offset, out Vector2D resultPosition, out int resultCellIndex, out byte resultNodeIndex);

        // PORTED_RVA: 0x8b11808
        protected void InnerMove(Vector2D position, int cellIndex, byte nodeIndex, Vector2D offset, bool ignoreTriangles, out Vector2D resultPosition, out int resultCellIndex, out byte resultNodeIndex)
        {
            Vector2D target = position + offset;
            byte ignoreNodeIndex = nodeIndex;
            for (int i = 0; i < _velocityIterations; i++)
            {
                NavGridRaycastResult navGridRaycastResult = _raycaster.Raycast(position, cellIndex, nodeIndex, target, ignoreTriangles, ignoreNodeIndex, ObstacleLayer.All);
                position = navGridRaycastResult.Position;
                cellIndex = navGridRaycastResult.CellIndex;
                nodeIndex = navGridRaycastResult.NodeIndex;
                ignoreNodeIndex = navGridRaycastResult.ContactNode;
                if (!navGridRaycastResult.IsContact || navGridRaycastResult.IsContactStop)
                {
                    break;
                }
                Vector2D a = target - position;
                target = position + navGridRaycastResult.ContactAlign * Vector2D.Dot(a, navGridRaycastResult.ContactAlign);
            }
            resultPosition = position;
            resultCellIndex = cellIndex;
            resultNodeIndex = nodeIndex;
        }
    }
}
