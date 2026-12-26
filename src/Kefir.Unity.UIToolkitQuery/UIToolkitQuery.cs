// PORTED_CLASS: Kefir.Unity.UIToolkitQuery.QueryAttribute
// PORTED_CLASS: Kefir.Unity.UIToolkitQuery.QueryTemplateAttribute
// PORTED_CLASS: Kefir.Unity.UIToolkitQuery.QueryExtensions
using System;
using UnityEngine.UIElements;

namespace Kefir.Unity.UIToolkitQuery
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class QueryAttribute : Attribute
    {
        public string Name { get; }

        // PORTED_RVA: 0x8c675ac
        public QueryAttribute(string name)
        {
            Name = name;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class QueryTemplateAttribute : Attribute
    {
        public string TemplateName { get; }

        // PORTED_RVA: 0x8c675dc
        public QueryTemplateAttribute(string templateName)
        {
            TemplateName = templateName;
        }
    }

    public static class QueryExtensions
    {
        // PORTED_RVA: 0x68015a4
        public static T QTemplate<T>(this VisualElement root, string templateName) where T : VisualElement
        {
            TemplateContainer container = root.Q<TemplateContainer>(templateName);
            if (container == null)
                return null;
            return container.Q<T>();
        }
    }
}
