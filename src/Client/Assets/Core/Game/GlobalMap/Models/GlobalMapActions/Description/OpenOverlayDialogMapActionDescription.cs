// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.OpenOverlayDialogMapActionDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class OpenOverlayDialogMapActionDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
    {
        private readonly string _dialogId;
        private readonly global::System.Collections.Generic.KeyValuePair<string, object>[] _params;

        // PORTED_RVA: 0x484e938
        public OpenOverlayDialogMapActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
            _params = BuildParams(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x484eea4
        protected override void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            entity.Context.ModelView.DialogsModel.ShowOverlayDialogDeferred(
                new global::Assets.Core.Manager.ModelViews.DialogParams(_dialogId, BuildParamsDictionary(_params)),
                null);
        }

        // PORTED_RVA: 0x484ea0c
        private static global::System.Collections.Generic.KeyValuePair<string, object>[] BuildParams(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            if (node.Count == 0)
            {
                return global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<string, object>>();
            }
            global::System.Collections.Generic.KeyValuePair<string, object>[] result = new global::System.Collections.Generic.KeyValuePair<string, object>[node.Count];
            int index = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in node)
            {
                result[index++] = new global::System.Collections.Generic.KeyValuePair<string, object>(pair.Key, RawNodeDetacher.DetachRawValue(pair.Value));
            }
            return result;
        }

        // PORTED_RVA: 0x484efdc
        private static global::System.Collections.Generic.IDictionary<string, object> BuildParamsDictionary(global::System.Collections.Generic.KeyValuePair<string, object>[] entries)
        {
            if (entries == null || entries.Length == 0)
            {
                return EmptyRaw.Default;
            }
            global::System.Collections.Generic.Dictionary<string, object> dictionary = new global::System.Collections.Generic.Dictionary<string, object>(entries.Length);
            for (int i = 0; i < entries.Length; i++)
            {
                dictionary[entries[i].Key] = entries[i].Value;
            }
            return dictionary;
        }
    }
}
