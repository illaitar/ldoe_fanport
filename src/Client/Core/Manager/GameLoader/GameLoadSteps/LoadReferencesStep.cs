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

            _syncReferencesLoader = BuildSyncReferencesLoader(factories, _manager.RequestManager);
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Framework.Legacy.Core.References.IReferences, int>> syncResult =
                await _syncReferencesLoader.Load(
                    _context.ConnectionInfo.SyncReferenceUrls,
                    _context.ConnectionInfo.SyncReferencesChecksum,
                    _context.ConnectionInfo.LoadReferencesTimeOut);

            if (syncResult.IsLeft)
            {
                string message = "[" + StepId + "] Sync references loading failed: " + syncResult.AsLeft;
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException(message, new global::System.Diagnostics.StackTrace().ToString()));
                _manager.ModalDialogsManager.ShowConnectionLostDialog(string.Empty);
                return;
            }

            global::Framework.Legacy.Core.References.IReferences syncReferences = syncResult.AsRight.Item1;
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>> clientResult =
                await LoadClientReferences(syncReferences);

            if (clientResult.IsLeft)
            {
                string error = clientResult.AsLeft;
                string message = "[" + StepId + "] Single references loading failed: " + error;
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException(message, new global::System.Diagnostics.StackTrace().ToString()));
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
