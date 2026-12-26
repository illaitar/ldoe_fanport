// PORTED_CLASS: Models.Maths.AARect2D
namespace Models.Maths
{
    public struct AARect2D
    {
        private readonly Vector2D _leftBottom;
        private readonly Vector2D _rightTop;
        private readonly Vector2D _size;
        private readonly Vector2D _center;

        // PORTED_RVA: 0x8b2ae48
        public Vector2D LeftBottom => _leftBottom;

        // PORTED_RVA: 0x8b2ae50
        public Vector2D RightTop => _rightTop;

        // PORTED_RVA: 0x8b2ae58
        public float Width => _size.x;

        // PORTED_RVA: 0x8b2ae60
        public float Height => _size.y;

        // PORTED_RVA: 0x8b2ae68
        public Vector2D Size => _size;

        // PORTED_RVA: 0x8b2ae70
        public Vector2D Center => _center;

        // PORTED_RVA: 0x8b2ad88
        public AARect2D(Vector2D leftBottom, Vector2D rightTop)
        {
            _leftBottom = leftBottom;
            _rightTop = rightTop;
            _size = rightTop - leftBottom;
            _center = leftBottom + _size * 0.5f;
        }
    }
}
