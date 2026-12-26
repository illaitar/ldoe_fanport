// PORTED_CLASS: Assets.Core.Any.HpHud.HpHudSettings
namespace Assets.Core.Any.HpHud
{
    public class HpHudSettings
    {
        public static readonly HpHudSettings StandardSettings = new HpHudSettings(24, 0f, 1f);
        public static readonly HpHudSettings StandardDelaySettings = new HpHudSettings(24, 0f, 1f, isCountDelay: true);
        public static readonly HpHudSettings LeftStandardSettings = new HpHudSettings(24, 0f, 1f, -50f, -20f);
        public static readonly HpHudSettings RightStandardSettings = new HpHudSettings(24, 0f, 1f, 20f, 50f);
        public static readonly HpHudSettings CritDamageSettings = new HpHudSettings(29, 0f, 1f);

        public readonly int Size;
        public readonly float Delay;
        public readonly float Speed;
        public readonly bool IsCountDelay;
        public readonly float LeftBorder;
        public readonly float RightBorder;
        public readonly float UpBorder;
        public readonly float DownBorder;

        // PORTED_RVA: 0x53442d8
        public HpHudSettings(int size, float delay, float speed, float leftBorder = -50f, float rightBorder = 50f, float downBorder = 150f, float upBorder = 180f, bool isCountDelay = false)
        {
            Size = size;
            Delay = delay;
            Speed = speed;
            LeftBorder = leftBorder;
            RightBorder = rightBorder;
            UpBorder = downBorder;
            DownBorder = upBorder;
            IsCountDelay = isCountDelay;
        }
    }
}
