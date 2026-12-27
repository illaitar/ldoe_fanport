// PORTED_CLASS: Utils.ParseTimeSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public readonly struct ParseTimeSettings
    {
        // PORTED_RVA: 0x9e789d0
        public global::Utils.ShowedTime Time { get; }

        // PORTED_RVA: 0x9e789d8
        public global::Utils.TimeFormat Format { get; }

        // PORTED_RVA: 0x9e789e0
        public bool RoundUp { get; }

        // PORTED_RVA: 0x9e789e8
        public bool ShowAnyway { get; }

        // PORTED_RVA: 0x9e789f0
        public static global::Utils.ParseTimeSettings Default { get; }

        // PORTED_RVA: 0x9e78a4c
        public static global::Utils.ParseTimeSettings DHM { get; }

        // PORTED_RVA: 0x9e78aa8
        public static global::Utils.ParseTimeSettings HMS { get; }

        // PORTED_RVA: 0x9e78b04
        static ParseTimeSettings()
        {
            Default = new global::Utils.ParseTimeSettings(global::Utils.ShowedTime.Time, global::Utils.TimeFormat.DigitalDots);
            DHM = new global::Utils.ParseTimeSettings(global::Utils.ShowedTime.Days | global::Utils.ShowedTime.Hours | global::Utils.ShowedTime.Minutes, global::Utils.TimeFormat.Words);
            HMS = new global::Utils.ParseTimeSettings(global::Utils.ShowedTime.Time, global::Utils.TimeFormat.Words);
        }

        // PORTED_RVA: 0x9e788bc
        public ParseTimeSettings(global::Utils.ShowedTime time, global::Utils.TimeFormat format)
        {
            Time = time;
            Format = format;
            RoundUp = false;
            ShowAnyway = false;
        }

        // PORTED_RVA: 0x9e788c8
        public ParseTimeSettings(global::Utils.ShowedTime time, global::Utils.TimeFormat format, bool roundUp)
        {
            Time = time;
            Format = format;
            RoundUp = roundUp;
            ShowAnyway = false;
        }

        // PORTED_RVA: 0x9e78944
        public ParseTimeSettings(global::Utils.ShowedTime time, global::Utils.TimeFormat format, bool roundUp, bool showAnyway)
        {
            Time = time;
            Format = format;
            RoundUp = roundUp;
            ShowAnyway = showAnyway;
        }
    }
}
