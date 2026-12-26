// PORTED_CLASS: MarkupAttributes.TabScopeAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class TabScopeAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb2484
        public TabScopeAttribute(string path, string tabs, bool box = false, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.TabScope;
            Tabs = tabs.Split('|', StringSplitOptions.None);
            if (box)
            {
                BodyStyle = MarkupBodyStyle.Box;
            }

            Space = space;
        }
    }
}
