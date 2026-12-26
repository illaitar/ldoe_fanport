// PORTED_CLASS: Assets.Core.Manager.PatchNotes.PatchNotesLoader
using Extensions;

namespace Assets.Core.Manager.PatchNotes
{
    public static class PatchNotesLoader
    {
        // PORTED_RVA: 0x5826014
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>>> TryGetPatchNotesParams(string url)
        {
            global::System.ValueTuple<bool, string, string, string> patchNote = await LoadPatchNote(url, global::I2.Loc.LocalizationManager.CurrentLanguage);
            if (!patchNote.Item1)
            {
                return new global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>>(false, global::Extensions.EmptyRaw.Default);
            }

            string spriteId = await GetSpriteId(patchNote.Item2);
            global::System.Collections.Generic.Dictionary<string, object> result = new global::System.Collections.Generic.Dictionary<string, object>();
            result.Add("title", patchNote.Item3);
            result.Add("description", patchNote.Item4);
            result.Add("image", spriteId);
            return new global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>>(true, result);
        }

        // PORTED_RVA: 0x58260e4
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>>> TryGetLocalPatchNotesParams(string path)
        {
            global::System.Collections.Generic.IDictionary<string, object> node = (global::System.Collections.Generic.IDictionary<string, object>)global::fastJSON.JSON.Parse(global::System.IO.File.ReadAllText(path));
            string spriteId = await GetSpriteId(GetImage(node));
            global::System.Collections.Generic.Dictionary<string, object> result = new global::System.Collections.Generic.Dictionary<string, object>();
            result.Add("title", GetTitle(node, global::I2.Loc.LocalizationManager.CurrentLanguage));
            result.Add("description", GetDescription(node, global::I2.Loc.LocalizationManager.CurrentLanguage));
            result.Add("image", spriteId);
            return new global::System.ValueTuple<bool, global::System.Collections.Generic.IDictionary<string, object>>(true, result);
        }

        // PORTED_RVA: 0x58261b0
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, string, string, string>> LoadPatchNote(string url, string language)
        {
            global::Assets.Core.Manager.ConnectionInitializers.ProdConnectionConfigUrlParametrizer parametrizer = new global::Assets.Core.Manager.ConnectionInitializers.ProdConnectionConfigUrlParametrizer(global::Assets.Core.Manager.GameManager.Instance);
            global::Assets.Core.Manager.Requests.GetByteRequest request = (global::Assets.Core.Manager.Requests.GetByteRequest)await global::Assets.Core.Manager.GameManager.Instance.RequestManager.SendGetBytesRequest(0f, parametrizer.Beautify(url));
            if (!string.IsNullOrEmpty(request.GetError()))
            {
                return new global::System.ValueTuple<bool, string, string, string>(false, string.Empty, "Patch Note", "Patch Note Load Error");
            }

            byte[] decompressed = global::Assets.Core.Manager.DataUtility.Decompress(request.GetByteResponse(), global::Assets.Core.Manager.CompressAlgorithm.GZip);
            string json = global::System.Text.Encoding.UTF8.GetString(decompressed);
            global::System.Collections.Generic.IDictionary<string, object> node = (global::System.Collections.Generic.IDictionary<string, object>)global::fastJSON.JSON.Parse(json);
            return new global::System.ValueTuple<bool, string, string, string>(true, GetImage(node), GetTitle(node, language), GetDescription(node, language));
        }

        // PORTED_RVA: 0x5826298
        private static string GetImage(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            return node.GetString("image", "");
        }

        // PORTED_RVA: 0x5826304
        private static string GetTitle(global::System.Collections.Generic.IDictionary<string, object> node, string language)
        {
            if (!node.ContainsKey("title"))
            {
                return string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation("ui_patch_note_dialog_title"), global::UnityEngine.Application.version);
            }

            global::System.Collections.Generic.IDictionary<string, object> titleNode = node.TryGetNode("title");
            return titleNode.GetString(titleNode.ContainsKey(language) ? language : "English", "");
        }

        // PORTED_RVA: 0x5826548
        private static string GetDescription(global::System.Collections.Generic.IDictionary<string, object> node, string language)
        {
            global::System.Collections.Generic.IDictionary<string, object> descriptionNode = node.TryGetNode("description");
            return descriptionNode.GetString(descriptionNode.ContainsKey(language) ? language : "English", "");
        }

        // PORTED_RVA: 0x5826664
        private static async global::System.Threading.Tasks.Task<string> GetSpriteId(string imageId)
        {
            return await global::Assets.Core.Manager.GameManager.Instance.LoadManager.CheckSpriteExist(imageId) ? imageId : string.Empty;
        }
    }
}
