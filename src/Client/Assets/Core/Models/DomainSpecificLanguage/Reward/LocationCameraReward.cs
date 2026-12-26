// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationCameraReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationCameraReward : Reward
    {
        private readonly string _cameraMode;

        // PORTED_RVA: 0x4700420
        public LocationCameraReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _cameraMode = descrNode.GetString("camera_mode", string.Empty);
        }

        // PORTED_RVA: 0x47004ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Context.ModelView.CameraModelView.SetCameraMode(_cameraMode);
            return new EmptyRewardResult(string.Empty);
        }
    }
}
