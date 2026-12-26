// PORTED_CLASS: Assets.Core.Models.DeepLink.TryOpenPatchNoteDeepLink
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.PatchNotes;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;

namespace Assets.Core.Models.DeepLink
{
    public class TryOpenPatchNoteDeepLink : DeepLink
    {
        private readonly string _patchNoteUrl;
        private readonly IDictionary<string, object> _dialogParams;

        // PORTED_RVA: 0x5e20f98
        public TryOpenPatchNoteDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _patchNoteUrl = descrNode.GetString("patch_note_url", "");
            _dialogParams = global::Extensions.RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x5e21070
        public override void Invoke(BattleContext context)
        {
            TryToOpenPatchNote(context.References);
        }

        // PORTED_RVA: 0x5e21080
        private async void TryToOpenPatchNote(References references)
        {
            (bool success, IDictionary<string, object> dialogParams) = await PatchNotesLoader.TryGetPatchNotesParams(_patchNoteUrl);
            if (!success)
            {
                return;
            }
            foreach (KeyValuePair<string, object> pair in _dialogParams)
            {
                if (!dialogParams.ContainsKey(pair.Key))
                {
                    dialogParams.Add(pair.Key, pair.Value);
                }
            }
            dialogParams.Add("need_to_translate", false);
            GameManager.Instance.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("patch_notes_dialog", dialogParams));
        }
    }
}
