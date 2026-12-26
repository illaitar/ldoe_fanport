// PORTED_CLASS: LdoeClient.Timelines.TimelineData
using Models.Maths;

namespace LdoeClient.Timelines
{
    public struct TimelineData
    {
        public long Ts;
        public Vector2D Position;
        public float Rotate;
        public float Velocity;
        public Vector2D Diff;

        // PORTED_RVA: 0x8924604
        public TimelineData(long ts, Vector2D position, float rotate, float velocity, Vector2D diff)
        {
            Ts = ts;
            Position = position;
            Rotate = rotate;
            Velocity = velocity;
            Diff = diff;
        }
    }
}
