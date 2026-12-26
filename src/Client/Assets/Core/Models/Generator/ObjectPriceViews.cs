// PORTED_CLASS: Assets.Core.Models.Generator.ObjectPriceViews
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Generator
{
    public class ObjectPriceViews : global::Assets.Core.Models.Description.Description
    {
        private const string DefaultCaption = "ui_bunker_objects_repair_dialog_title";
        private const string DefaultDescription = "ui_bunker_objects_repair_dialog_description";
        private const string DefaultConfirm = "ui_bunker_objects_repair_dialog_repair_button";

        public string Caption { get; private set; }
        public string Description { get; private set; }
        public string Confirm { get; private set; }
        public List<ObjectPriceView> StacksPrice { get; private set; }

        // PORTED_RVA: 0x5dd2e64
        public ObjectPriceViews(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Caption = descrNode.GetString("caption", DefaultCaption);
            Description = descrNode.GetString("description", DefaultDescription);
            Confirm = descrNode.GetString("confirm", DefaultConfirm);
            StacksPrice = new List<ObjectPriceView>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("stacks_price"))
            {
                StacksPrice.Add(new ObjectPriceView(node.GetString("stack_id", ""), node.GetInt("amount", 0)));
            }
        }
    }
}
