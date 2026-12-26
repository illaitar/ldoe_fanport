// PORTED_CLASS: Models.Maths.WideLine
namespace Models.Maths
{
    public struct WideLine
    {
        private Vector2D _start;
        private Vector2D _lengthVector;
        private Vector2D _widthVector;

        // PORTED_RVA: 0x8b2bf58
        public Vector2D Start => _start;

        // PORTED_RVA: 0x8b2bf60
        public Vector2D LengthVector => _lengthVector;

        // PORTED_RVA: 0x8b2bf68
        public Vector2D WidthVector => _widthVector;

        // PORTED_RVA: 0x8b2b620
        public WideLine(Vector2D start, Vector2D lengthVector, Vector2D widthVector)
        {
            _start = start;
            _lengthVector = lengthVector;
            _widthVector = widthVector;
        }
    }
}
