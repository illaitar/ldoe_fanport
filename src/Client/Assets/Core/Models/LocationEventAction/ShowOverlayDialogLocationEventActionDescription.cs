// PORTED_CLASS: Assets.Core.Models.LocationEventAction.ShowOverlayDialogLocationEventActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class ShowOverlayDialogLocationEventActionDescription : LocationEventActionDescription
    {
        private readonly string _dialogId;
        private readonly KeyValuePair<string, object>[] _params;

        // PORTED_RVA: 0x5ce0e58
        public ShowOverlayDialogLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
            _params = BuildParams(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x5ce13bc
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            player.Context.ModelView.DialogsModel.ShowOverlayDialogDeferred(new DialogParams(_dialogId, BuildParamsDictionary(_params)));
        }

        // PORTED_RVA: 0x5ce0f24
        private static KeyValuePair<string, object>[] BuildParams(IDictionary<string, object> node)
        {
            if (node.Count == 0)
            {
                return Array.Empty<KeyValuePair<string, object>>();
            }
            KeyValuePair<string, object>[] array = new KeyValuePair<string, object>[node.Count];
            int num = 0;
            foreach (KeyValuePair<string, object> item in node)
            {
                array[num++] = new KeyValuePair<string, object>(item.Key, RawNodeDetacher.DetachRawValue(item.Value));
            }
            return array;
        }

        // PORTED_RVA: 0x5ce14f4
        private static IDictionary<string, object> BuildParamsDictionary(KeyValuePair<string, object>[] entries)
        {
            if (entries == null || entries.Length == 0)
            {
                return EmptyRaw.Default;
            }
            Dictionary<string, object> dictionary = new Dictionary<string, object>(entries.Length);
            for (int i = 0; i < entries.Length; i++)
            {
                dictionary[entries[i].Key] = entries[i].Value;
            }
            return dictionary;
        }
    }
}
