namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class LoadReferencesStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private global::Assets.Core.Sync.Controllers.ISyncReferencesLoader _syncReferencesLoader;

        public override string StepId => "load_references";
        public override string StepDescription => "Подгружаем справочники";

        public LoadReferencesStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories = new global::Framework.Legacy.Core.Factories.Factories();
            global::Framework.Legacy.Core.Configs.IConfigs configs = new global::Framework.Legacy.Core.Configs.Configs(
                factories,
                new global::Framework.Legacy.Core.Config.IConfig[]
                {
                    new global::Framework.Legacy.Utility.Config.UtilityConfig(
                        new global::Framework.Legacy.Utility.SubConfig.ISubConfig[]
                        {
                            new global::Framework.Legacy.Utility.SubConfig.BaseUtilityConfig(),
                            new global::Assets.Core.Sync.Configs.UnityUtilityConfig()
                        }),
                    new global::Framework.Legacy.Ecs.Config.EcsConfig(
                        new global::Framework.Legacy.Ecs.SubConfig.ISubConfig[]
                        {
                            new global::Framework.Legacy.Ecs.SubConfig.BaseEcsConfig(),
                            new global::Models.SubConfig.GameEcsConfig(),
                            new global::Framework.Legacy.Resource.SubConfig.ResourceConfig()
                        }),
                    new global::Assets.Core.Sync.Configs.ClientConfig()
                });
            configs.Init();

            // DISABLED_SCOPE: offline mode loads authentic SyncReferences + Single References directly from bundled StreamingAssets/refs
            global::Framework.Legacy.Core.References.IReferences syncReferences = LoadBundledSyncReferences(factories);
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>> clientResult =
                await LoadBundledClientReferences(syncReferences);

            if (clientResult.IsLeft)
            {
                string error = clientResult.AsLeft;
                global::UnityEngine.Debug.LogError("[" + StepId + "] Single references loading failed: " + error);
                _manager.ModalDialogsManager.ShowNotifyAndQuitDialogWithError(
                    global::SA_Extensions_String.GetFirst(error, 30).Replace("_", " "));
                return;
            }

            global::Client.Models.References.References references = clientResult.AsRight.Item1;
            references.WarmUp();
            _context.References = references;
            _manager.InputController.SetGamepadSettings(references.GamepadSettings);
            _manager.GraphicsQualityController.ApplyDefault(references.DefaultGraphicsQuality);
            _context.SyncGameManager = new global::Assets.Core.Sync.Controllers.SyncGameManager(
                _manager.RequestManager,
                _manager.References.ClanBadwords,
                _manager.Platform,
                _manager.ModalDialogsManager.SystemNotificationDialog,
                _context,
                factories,
                syncReferences,
                _manager.NetworkContext,
                _manager);
            CallCompleted();
        }

        private static global::Framework.Legacy.Core.References.IReferences LoadBundledSyncReferences(
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories)
        {
            string syncPath = global::System.IO.Path.Combine(
                global::UnityEngine.Application.streamingAssetsPath,
                "refs",
                "f879ece59a14fb148ba68fd84ff6b6d8.bytes");
            if (!global::System.IO.File.Exists(syncPath))
            {
                global::UnityEngine.Debug.LogError("[LoadReferencesStep] Missing bundled SyncReferences: " + syncPath);
                return null;
            }

            byte[] decompressed;
            using (global::System.IO.FileStream fs = global::System.IO.File.OpenRead(syncPath))
            using (global::System.IO.Compression.GZipStream gz = new global::System.IO.Compression.GZipStream(fs, global::System.IO.Compression.CompressionMode.Decompress))
            using (global::System.IO.MemoryStream ms = new global::System.IO.MemoryStream())
            {
                gz.CopyTo(ms);
                decompressed = ms.ToArray();
            }

            global::Framework.Legacy.Core.Value.IValue decoded = new global::Framework.Legacy.Core.Decoder.MessagePackDecoder().Decode(decompressed);
            return new global::Models.References.ClientGameReferences(factories, decoded["references"], "1.55.2");
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>>> LoadBundledClientReferences(
            global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            string refsDir = global::System.IO.Path.Combine(global::UnityEngine.Application.streamingAssetsPath, "refs");
            string decPath = global::System.IO.Path.Combine(refsDir, "ba639bf1d655ab47edd76b26087c113e.refs.dec");
            string idxPath = global::System.IO.Path.Combine(refsDir, "ba639bf1d655ab47edd76b26087c113e.refs.idx");

            if (!global::Client.Models.References.ReferencesLoaders.Loaders.ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(
                null,
                decPath,
                idxPath,
                out global::System.Collections.Generic.IDictionary<string, object> repositories,
                out bool _,
                out string error,
                "bundled streaming references"))
            {
                return new global::Framework.Legacy.Core.Either.Left<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(error ?? "disk_store_load_failed");
            }

            global::Client.Models.References.ReferencesAssetsContainer container =
                await global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesHelper.LoadAssetsReferencesContainer();
            global::Client.Models.References.References references =
                await global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesHelper.FillReferences(
                    new global::Client.Models.References.References(syncReferences),
                    _context,
                    repositories,
                    container);
            return new global::Framework.Legacy.Core.Either.Right<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(
                new global::System.ValueTuple<global::Client.Models.References.References, int>(references, 0));
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>>> LoadClientReferences(
            global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader loader = BuildSingleReferencesLoader(_manager);
            global::System.Diagnostics.Stopwatch stopwatch = new global::System.Diagnostics.Stopwatch();
            stopwatch.Start();
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, object>, global::Client.Models.References.ReferencesAssetsContainer, int>> loadResult =
                await loader.Load();
            stopwatch.Restart();

            if (loadResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(loadResult.AsLeft);
            }

            global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, object>, global::Client.Models.References.ReferencesAssetsContainer, int> loaded = loadResult.AsRight;
            global::Client.Models.References.References references = await loader.CreateReferences(syncReferences, _context, loaded.Item1, loaded.Item2);
            stopwatch.Stop();
            return new global::Framework.Legacy.Core.Either.Right<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(
                new global::System.ValueTuple<global::Client.Models.References.References, int>(references, loaded.Item3));
        }

        private static global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader BuildSingleReferencesLoader(global::Assets.Core.Manager.GameManager manager)
        {
            global::System.Collections.Generic.List<string> referenceUrls = manager.ConnectionInfo.ReferenceUrls;
            string checksum = manager.ConnectionInfo.SingleReferencesChecksum;
            float timeout = manager.ConnectionInfo.LoadReferencesTimeOut;
            global::Assets.Core.Any.Platform.Environment environment = global::Assets.Core.Any.Platform.CurrentEnvironment;
            bool isMobileLocal = global::Utils.Options.IsMobileLocalReference;
            bool useUiTest = global::Assets.Core.Helpers.UiTestSettingsContainer.UseUiTestReferences;
            global::Kefir.ReferencesLocation referencesLocation = global::Utils.Options.ReferencesLocation;

            global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader loader;
            if (environment == global::Assets.Core.Any.Platform.Environment.Editor)
            {
                if (useUiTest)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.UITestEditorNoCachedReferencesLoader();
                }
                else if (referencesLocation == global::Kefir.ReferencesLocation.Local)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.EditorReferencesLoader();
                }
                else if (referencesLocation == global::Kefir.ReferencesLocation.Remote)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
                else
                {
                    throw new global::System.ArgumentOutOfRangeException();
                }
            }
            else if (environment == global::Assets.Core.Any.Platform.Environment.Runtime)
            {
                byte[] embeddedReferences = global::Assets.Core.Any.BuildExtensions.BuildEmbeddedContent.References;
                if (embeddedReferences != null)
                {
                    string storeDirectory = global::Assets.Core.Helpers.UiTestSettingsContainer.ReferencesStoreDirectory ?? global::UnityEngine.Application.persistentDataPath;
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.EmbeddedReferencesLoader(embeddedReferences, checksum, storeDirectory);
                }
                else if (isMobileLocal)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.MobileLocalReferencesLoader();
                }
                else if (useUiTest)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.UITestRemoteNoCachedReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
                else
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
            }
            else
            {
                throw new global::System.ArgumentOutOfRangeException();
            }

            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop)
            {
                loader = new global::Client.Models.References.ReferencesLoaders.Loaders.DevMigrateReferencesLoader(loader);
            }

            if (global::UnityEngine.Application.isEditor && !string.IsNullOrEmpty(global::Utils.Options.OverridenReferencesPath))
            {
                global::Client.Models.References.ReferencesLoaders.UnityCached.UnityCacheReferencesLoader.Reset();
                loader = new global::Client.Models.References.ReferencesLoaders.Loaders.OverriddenReferencesLoader(loader, global::Utils.Options.OverridenReferencesPath);
            }

            return loader;
        }

        private static global::Assets.Core.Sync.Controllers.ISyncReferencesLoader BuildSyncReferencesLoader(
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories,
            global::Assets.Core.Manager.RequestManager requestManager)
        {
            return new global::Assets.Core.Sync.Controllers.SyncReferencesLoader(factories, requestManager);
        }
    }
}
