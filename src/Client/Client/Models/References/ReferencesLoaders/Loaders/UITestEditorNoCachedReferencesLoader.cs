// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.UITestEditorNoCachedReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Manager;
using Client.Models.References.ReferencesLoaders.EditorJSONLoader;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class UITestEditorNoCachedReferencesLoader : IReferencesLoader
    {
        private static readonly string DataPath;

        // PORTED_RVA: 0x4b48a48
        static UITestEditorNoCachedReferencesLoader()
        {
            DataPath = Application.dataPath + "/References/";
        }

        // PORTED_RVA: 0x4b48a40
        public UITestEditorNoCachedReferencesLoader()
        {
        }

        // PORTED_RVA: 0x4b48908
        // PORTED_RVA: 0x4b48ae8
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            IDictionary<string, object> attributes = (IDictionary<string, object>)JSON.Parse(File.ReadAllText(DataPath + "references.json"), true);
            IDictionary<string, object> repositories = await new JsonReferencesLoader(DataPath).LoadAsync(attributes);
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
        }

        // PORTED_RVA: 0x4b489c0
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }
    }
}
