// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputSourceLink
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class InputSourceLink
    {
        public static readonly global::Assets.Core.Game.Battle.InputModule.InputSourceLink EmptyLink;

        // PORTED_RVA: 0x4a86428
        static InputSourceLink()
        {
            EmptyLink = new global::Assets.Core.Game.Battle.InputModule.InputSourceLink(string.Empty, string.Empty, null);
        }

        // PORTED_RVA: 0x4a863a0
        // PORTED_RVA: 0x4a863a8
        public string Name { get; private set; }

        // PORTED_RVA: 0x4a863b0
        public string Description { get; }

        // PORTED_RVA: 0x4a863b8
        // PORTED_RVA: 0x4a863c0
        public global::Assets.Core.Game.Battle.InputModule.EventsInfo EventsInfo { get; private set; }

        // PORTED_RVA: 0x4a863c8
        public InputSourceLink(string name, string description, global::Assets.Core.Game.Battle.InputModule.EventsInfo eventsInfo)
        {
            Name = name;
            Description = description;
            EventsInfo = eventsInfo;
        }
    }
}
