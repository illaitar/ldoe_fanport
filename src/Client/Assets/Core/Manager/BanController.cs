using Assets.Core.Any;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Overlay.Ban;
using Assets.Core.Models.Content;
using Assets.Core.Models.Dialogs;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Bans;
using Models.Model.Bans.Descriptions;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class BanController : BaseCoreController
    {
        private readonly GameManager _manager;
        private BansModel _bansModel;
        private BanDialogModel _dialogModel;

        public bool IsBanned => _bansModel != null && _bansModel.IsBanned;

        public BanController(GameManager manager)
        {
            _manager = manager;
        }

        protected override void OnActivate()
        {
            _bansModel = _manager.Context.SyncGameManager.Models.UserEntities.UserEntity.Bans;
            _bansModel.Updated += OnBanModelUpdated;
            UpdateBan();
        }

        public BanType GetBanType()
        {
            if (GetLastBan(out BanModel model))
            {
                return model.BanType;
            }
            return BanType.BanImmediate;
        }

        public string GetBanReason()
        {
            if (GetLastBan(out BanModel model))
            {
                return model.Reason.ToString();
            }
            return string.Empty;
        }

        public long GetBanEndTs()
        {
            if (GetLastBan(out BanModel model))
            {
                return model.EndTs;
            }
            return 0L;
        }

        private void OnBanModelUpdated()
        {
            UpdateBan();
        }

        private void UpdateBan()
        {
            _bansModel.CalculateLastBan();
            bool isBanned = IsBanned;
            bool hasDialog = _manager.ModalDialogsManager.OverlayDialogs.HasDialog("ban_dialog");
            if (isBanned)
            {
                if (hasDialog)
                {
                    WriteBanState();
                    CleanupIfPermanentBan();
                    return;
                }
                CrashlyticsManager.LogCustom(string.Format("[ban] Ban window shown type={0} reason={1}", GetBanType(), GetBanReason()));
                ShowBanDialog();
                CleanupIfPermanentBan();
            }
            else if (hasDialog)
            {
                CrashlyticsManager.LogCustom("[ban] Ban lifted while the ban window is open, quitting");
                Application.Quit();
            }
        }

        private void ShowBanDialog()
        {
            OverlayDialogDescription description = _manager.Context.References.OverlayDialogs["ban_dialog"];
            ContentView contentView = _manager.Context.References.ContentViews["ban_dialog"];
            BanDialogViewDescription viewDescription = new BanDialogViewDescription(contentView.ParamsNode);
            _dialogModel = new BanDialogModel(description, viewDescription);
            WriteBanState();
            _manager.ModalDialogsManager.OverlayDialogs.Show(_dialogModel);
        }

        private void WriteBanState()
        {
            _dialogModel.IsPermanent.Value = GetBanType() == BanType.BanPermanent;
            _dialogModel.Reason.Value = GetBanReason();
            _dialogModel.EndTs.Value = GetBanEndTs();
        }

        private bool GetLastBan(out BanModel model)
        {
            model = null;
            IEither<IValue, BanModel> either = _bansModel.TryGetLastBan();
            if (!either.IsLeft)
            {
                model = either.AsRight;
                return true;
            }
            return false;
        }

        private void CleanupIfPermanentBan()
        {
            if (GetBanType() == BanType.BanPermanent)
            {
                _manager.CryptoManager.UidAuthStore.DeleteUidAuth();
            }
        }

        protected override void OnDeactivate()
        {
            _bansModel.Updated -= OnBanModelUpdated;
        }
    }
}
