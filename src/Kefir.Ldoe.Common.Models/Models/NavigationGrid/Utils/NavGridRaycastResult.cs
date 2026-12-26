// PORTED_CLASS: Models.NavigationGrid.Utils.NavGridRaycastResult
using Models.Maths;

namespace Models.NavigationGrid.Utils
{
    public struct NavGridRaycastResult
    {
        public int CellIndex;
        public byte NodeIndex;
        public Vector2D Position;
        public bool IsContact;
        public bool IsContactStop;
        public Vector2D ContactAlign;
        public byte ContactNode;

        // PORTED_RVA: 0x8b0d524
        public NavGridRaycastResult(Vector2D position, int cellIndex, byte nodeIndex, bool isContact, bool isContactStop, Vector2D contactAlign, byte contactNode)
        {
            Position = position;
            CellIndex = cellIndex;
            NodeIndex = nodeIndex;
            IsContact = isContact;
            IsContactStop = isContactStop;
            ContactAlign = contactAlign;
            ContactNode = contactNode;
        }
    }
}
