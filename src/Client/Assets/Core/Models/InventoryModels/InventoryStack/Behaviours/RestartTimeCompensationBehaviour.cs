// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.RestartTimeCompensationBehaviour
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.TsNow;
using Extensions;
using LdoeClient.Models;
using Models.Model.Long;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class RestartTimeCompensationBehaviour : InventoryStackBehaviourDescription<IWeaponTimeInventoryStack>
    {
        private readonly double _additionalCompensation;
        private readonly ISaveProvider _saveProvider;
        private IWeaponTimeInventoryStack _stack;
        private IServerRestartTimeModel _restartTimeModel;
        private IAbstractUserModel _userModel;
        private ILong _serverStartedAt;
        private ITsNow _tsNow;

        // PORTED_RVA: 0x5dad8a4
        public RestartTimeCompensationBehaviour(string id, IDictionary<string, object> descrNode)
            : this(id, descrNode, RealSaveProvider.Instance)
        {
        }

        // PORTED_RVA: 0x5dad938
        public RestartTimeCompensationBehaviour(string id, IDictionary<string, object> descrNode, ISaveProvider saveProvider = null, IServerRestartTimeModel restartTimeModel = null, IAbstractUserModel userModel = null, ILong serverStartedAt = null, ITsNow tsNow = null)
            : base(id, descrNode)
        {
            _additionalCompensation = descrNode.GetDouble("additional_compensation_seconds", 300.0);
            _saveProvider = saveProvider ?? RealSaveProvider.Instance;
            _restartTimeModel = restartTimeModel;
            _userModel = userModel;
            _serverStartedAt = serverStartedAt;
            _tsNow = tsNow;
        }

        // PORTED_RVA: 0x5dada78
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            if (!(stack is IWeaponTimeInventoryStack weaponTimeStack))
            {
                return;
            }
            if (_restartTimeModel == null)
            {
                _restartTimeModel = entity.Context.SyncModels.RestartTimeModel;
            }
            if (_userModel == null)
            {
                _userModel = entity.Context.SyncModels.UserModel;
            }
            if (_serverStartedAt == null)
            {
                _serverStartedAt = entity.Context.SyncModels.UserEntities.UserTempEntity.ServerStartedAt;
            }
            if (_tsNow == null)
            {
                _tsNow = entity.Context.TsNow;
            }
            _stack = weaponTimeStack;
            if (_restartTimeModel.IsRestartTime)
            {
                if (weaponTimeStack.HasRestartTime())
                {
                    return;
                }
                _restartTimeModel.ChangeRestartTime += OnRestartTime;
                OnRestartTime(_restartTimeModel.RestartTs);
            }
            else
            {
                if (!_userModel.IsInited)
                {
                    _userModel.Inited += OnUserModelInited;
                }
                else
                {
                    ConsumeRestartTime(weaponTimeStack);
                }
                _restartTimeModel.ChangeRestartTime += OnRestartTime;
            }
        }

        // PORTED_RVA: 0x5dae738
        private void OnUserModelInited(bool isFirstWhole)
        {
            ConsumeRestartTime(_stack);
        }

        // PORTED_RVA: 0x5dae50c
        private void ConsumeRestartTime(IWeaponTimeInventoryStack weaponTimeInventoryStack)
        {
            if (!weaponTimeInventoryStack.HasRestartTime())
            {
                return;
            }
            weaponTimeInventoryStack.ConsumeRestartTime(_tsNow.Now, _serverStartedAt.Value, _additionalCompensation);
        }

        // PORTED_RVA: 0x5dae340
        private void OnRestartTime(long restartTs)
        {
            if (_stack == null)
            {
                return;
            }
            _stack.SetServerRestartTime(restartTs * 0.001, _tsNow.Now);
            _saveProvider.Save();
        }

        // PORTED_RVA: 0x5dae740
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IWeaponTimeInventoryStack stack, double deltaTime)
        {
        }

        // PORTED_RVA: 0x5dae744
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
            if (_restartTimeModel != null)
            {
                _restartTimeModel.ChangeRestartTime -= OnRestartTime;
            }
            if (_userModel != null)
            {
                _userModel.Inited -= OnUserModelInited;
            }
        }
    }
}
