// PORTED_CLASS: Client.Game.Dialogs.UpgradeNotifyDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Content;
using Client.Models.Builder;
using Extensions;

namespace Client.Game.Dialogs
{
    public class UpgradeNotifyDescription
    {
        // PORTED_RVA: 0x511e3bc
        public string CaptionTerm { get; }

        // PORTED_RVA: 0x511e3c4
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x511e3cc
        public string ButtonLabelTerm { get; }

        // PORTED_RVA: 0x511e3d4
        public string ResourcesTextTerm { get; }

        // PORTED_RVA: 0x511e3dc
        public string NotEnoughResourcesTextTerm { get; }

        // PORTED_RVA: 0x511e3e4
        public string DefaultParameterIconId { get; }

        // PORTED_RVA: 0x511e3ec
        public IReadOnlyList<UpgradeNotifyParameterDescription> Parameters { get; }

        // PORTED_RVA: 0x511e3f4
        public UpgradeNotifyDescription(ContentView content, ECheckBuilding checkResult, string overrideButtonLabel = "")
            : this(content, checkResult, overrideButtonLabel, content.ParamsNode)
        {
        }

        // PORTED_RVA: 0x511e408
        public UpgradeNotifyDescription(ContentView content, ECheckBuilding checkResult, string overrideButtonLabel, IDictionary<string, object> parametersNode)
        {
            CaptionTerm = content.Name;
            DescriptionTerm = content.Description;
            ButtonLabelTerm = string.IsNullOrEmpty(overrideButtonLabel)
                ? content.ParamsNode.GetString("button_label", "")
                : overrideButtonLabel;

            string checkReasonKey = BuilderHelper.ConvertECheckBuildingToString(checkResult);
            string errorKey = BuilderHelper.ConvertECheckBuildingToString(ECheckBuilding.ERROR);
            IDictionary<string, object> wrongUpgradeReasons = content.ParamsNode.TryGetNode("wrong_upgrade_reasons");

            string wrongReasonText;
            if (wrongUpgradeReasons.ContainsKey(checkReasonKey))
            {
                wrongReasonText = wrongUpgradeReasons.GetString(checkReasonKey, "");
            }
            else if (checkResult != ECheckBuilding.OK && wrongUpgradeReasons.ContainsKey(errorKey))
            {
                wrongReasonText = wrongUpgradeReasons.GetString(errorKey, "");
            }
            else
            {
                wrongReasonText = content.Description;
            }

            string resourcesText = GetFirstNonEmptyString(
                content.ParamsNode,
                "resources_text",
                "resource_text",
                "resources_block_text",
                "items_text");

            ResourcesTextTerm = checkResult == ECheckBuilding.OK ? resourcesText : wrongReasonText;
            NotEnoughResourcesTextTerm = GetFirstNonEmptyString(
                content.ParamsNode,
                "not_enough_resources_text",
                "not_enough_items_text",
                "resource_not_enough_text");
            DefaultParameterIconId = GetFirstNonEmptyString(
                content.ParamsNode,
                "default_parameter_icon",
                "default_param_icon",
                "default_upgrade_parameter_icon");
            Parameters = ParseParameters(parametersNode ?? content.ParamsNode);
        }

        // PORTED_RVA: 0x511e9ec
        private static IReadOnlyList<UpgradeNotifyParameterDescription> ParseParameters(IDictionary<string, object> paramsNode)
        {
            IList<IDictionary<string, object>> nodeList = GetFirstNodeList(
                paramsNode,
                "parameters",
                "upgrade_parameters",
                "upgrade_params",
                "params_list");
            List<UpgradeNotifyParameterDescription> result = new List<UpgradeNotifyParameterDescription>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                string term = GetFirstNonEmptyString(node, "term", "name", "title", "text");
                string icon = GetFirstNonEmptyString(node, "icon", "icon_id", "sprite", "image");
                string firstAmount = GetFirstNonEmptyString(node, "amount", "value", "from", "first_amount", "old_amount");
                string secondAmount = GetFirstNonEmptyString(node, "amount_2", "second_amount", "to", "next_value", "new_amount");
                if (string.IsNullOrEmpty(term) && string.IsNullOrEmpty(firstAmount) && string.IsNullOrEmpty(secondAmount))
                {
                    continue;
                }

                result.Add(new UpgradeNotifyParameterDescription(icon, term, firstAmount, secondAmount));
            }

            return result;
        }

        // PORTED_RVA: 0x511f430
        private static IList<IDictionary<string, object>> GetFirstNodeList(IDictionary<string, object> node, params string[] keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                if (!node.ContainsKey(key))
                {
                    continue;
                }

                if (!node.TryGetValue(key, out object value))
                {
                    return new List<IDictionary<string, object>>(0);
                }

                List<IDictionary<string, object>> result = new List<IDictionary<string, object>>();
                foreach (object item in (IEnumerable)value)
                {
                    result.Add((IDictionary<string, object>)item);
                }

                return result;
            }

            return new List<IDictionary<string, object>>(0);
        }

        // PORTED_RVA: 0x511e920
        private static string GetFirstNonEmptyString(IDictionary<string, object> node, params string[] keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                string value = node.GetString(keys[i], "");
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }

            return string.Empty;
        }
    }
}
