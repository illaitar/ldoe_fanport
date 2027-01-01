// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.ReferencesHelper

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Assets.Core.Any.Addressable;
using Assets.Core.Curves;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public static class ReferencesHelper
    {
        // PORTED_RVA: 0x4b467ac
        public static IEither<string, IDictionary<string, object>> ParseResponse(byte[] response, string checksum)
        {
            if (DataUtility.Checksum(response, checksum))
            {
                return new Right<string, IDictionary<string, object>>(GetRepositoriesFromResponse(response));
            }

            return new Left<string, IDictionary<string, object>>("wrong_checksum");
        }

        // PORTED_RVA: 0x4b468c8
        public static void CacheResponse(string pathToCachedReferences, byte[] response)
        {
            File.WriteAllBytes(pathToCachedReferences, response);
        }

        // PORTED_RVA: 0x4b468d0
        public static void ResetCacheResponse(string pathToCachedReferences)
        {
            File.Delete(pathToCachedReferences);
        }

        // PORTED_RVA: 0x4b443cc
        public static IDictionary<string, object> GetRepositoriesFromResponse(byte[] response)
        {
            if (response != null)
            {
                return DataUtility.GetSourceReferences(response);
            }

            return EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4b4347c
        // PORTED_RVA: 0x4b468d8
        public static async IAwaiter<References> FillReferences(References references, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            references.CreateReference(context, repositories, container);
            await Task.Yield();
            return references;
        }

#pragma warning disable 1998
        // PORTED_RVA: 0x4b43ad0
        // PORTED_RVA: 0x4b46c88
        public static async IAwaiter<ReferencesAssetsContainer> LoadAssetsReferencesContainer()
        {
            // LDOE_PATCH: load all 4 reference ScriptableObjects asynchronously in parallel instead of 4 blocking WaitForCompletion calls
            BundleLoader bundleLoader = new BundleLoader("");
            var tGamepad = bundleLoader.GetAsync<GamepadSettings>("asset_GamepadSettings");
            var tCurves = bundleLoader.GetAsync<CurvesReferences>("asset_Curves");
            var tTransport = bundleLoader.GetAsync<TransportAssetsContainerSo>("asset_TransportGenerationContainerBike");
            var tMinimap = bundleLoader.GetAsync<MinimapMeshesSO>("asset_MinimapMeshesSO");
            return new ReferencesAssetsContainer
            {
                GamepadSettings = await tGamepad,
                CurveReferences = await tCurves,
                TransportAssetsContainer = await tTransport,
                MinimapMeshesSO = await tMinimap
            };
        }
#pragma warning restore 1998
    }
}
