// PORTED_CLASS: LdoeClient.Models.Builder.BuilderActionButtons
using System.Collections.Generic;
using LdoeClient.Utils;

namespace LdoeClient.Models.Builder
{
    public class BuilderActionButtons
    {
        public readonly Selection<HashSet<string>> Show;
        public readonly Selection<bool> Hide;
        public readonly Selection<string> Tooltip;
        public readonly Selection<string> Loading;
        public readonly Selection<string> Default;
        public readonly Selection<bool> ClickOk;
        public readonly Selection<bool> ClickCancel;
        public readonly Selection<bool> ClickPickup;
        public readonly Selection<bool> ClickReplace;
        public readonly Selection<bool> ClickRotate;
        public readonly Selection<bool> ClickSwitch;

        // PORTED_RVA: 0x89e5340
        public BuilderActionButtons()
        {
            Show = new Selection<HashSet<string>>();
            Hide = new Selection<bool>();
            Tooltip = new Selection<string>();
            Loading = new Selection<string>();
            Default = new Selection<string>();
            ClickOk = new Selection<bool>();
            ClickCancel = new Selection<bool>();
            ClickPickup = new Selection<bool>();
            ClickReplace = new Selection<bool>();
            ClickRotate = new Selection<bool>();
            ClickSwitch = new Selection<bool>();
        }
    }
}
