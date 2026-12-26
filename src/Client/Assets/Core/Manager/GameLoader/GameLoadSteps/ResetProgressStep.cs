using global::Assets.Core.Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class ResetProgressStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Client.LdoeKeyStore.IKeyStoreWrapper _keyStore;

        public override string StepId => "reset_progress";
        public override string StepDescription => "Reset Progress: стираем сейвы при необходимости";

        public ResetProgressStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context, global::Client.LdoeKeyStore.IKeyStoreWrapper keyStore)
            : base(manager, context)
        {
            _keyStore = keyStore;
        }

        protected override async void OnLoad()
        {
            if (global::Assets.Core.Any.BuildExtensions.ResetProgressIntent.Resolve() == global::Assets.Core.Any.BuildExtensions.ResetProgressIntent.Reason.None)
            {
                CallCompleted();
                return;
            }

            await ResetProgress();
            global::Assets.Core.Any.BuildExtensions.ResetProgressIntent.MarkDone();
            CallCompleted();
        }

        private async global::Framework.Async.Awaiter.IAwaiter<global::Models.Unit.Unit> ResetProgress()
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> deleteAllResult =
                await _manager.CryptoManager.DeleteAll();
            _ = deleteAllResult.IsLeft;

            global::Framework.Core.Either.IEither<global::Framework.Core.Unit.Unit, global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> deleteAuthResult =
                await _keyStore.Delete("auth_token").WithTimeout(global::System.TimeSpan.FromSeconds(10.0));
            if (!deleteAuthResult.IsLeft)
            {
                _ = deleteAuthResult.AsRight.IsLeft;
            }

            string newDeviceId = global::Client.Auth.Storage.DeviceIdFactory.CreateNew();
            _context.AppClientInfo.DeviceId = newDeviceId;

            global::Framework.Core.Either.IEither<global::Framework.Core.Unit.Unit, global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> putDeviceResult =
                await _keyStore.Put("device_id", newDeviceId).WithTimeout(global::System.TimeSpan.FromSeconds(10.0));
            if (!putDeviceResult.IsLeft)
            {
                _ = putDeviceResult.AsRight.IsLeft;
            }

            global::Utils.LdoePlayerPrefs.DeleteAll();

            string offlineDbPath = global::UnityEngine.Application.isMobilePlatform
                ? global::UnityEngine.Application.persistentDataPath + "/OfflineDatabase"
                : global::UnityEngine.Application.dataPath + "/../OfflineDatabase";

            if (global::Utils.Options.IsOfflineServer && global::System.IO.Directory.Exists(offlineDbPath))
            {
                global::System.IO.Directory.Delete(offlineDbPath, true);
            }

            return global::Models.Unit.Unit.unit;
        }
    }
}
