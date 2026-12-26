// PORTED_CLASS: Terrain.Shape
namespace Terrain
{
    [global::System.Serializable]
    public abstract class Shape
    {
        public global::UnityEngine.Color Color;
        public float Opacity;
        public float Falloff;
        public global::Terrain.ShapeType ShapeType;

        public abstract void Apply(global::UnityEngine.Color[] target, int resolution, float density);

        // PORTED_RVA: 0x543c31c
        protected Shape(global::UnityEngine.Color color, global::Terrain.ShapeType type, float opacity = 1f, float falloff = 0f)
        {
            Color = color;
            Opacity = opacity;
            Falloff = falloff;
            ShapeType = type;
        }
    }
}
