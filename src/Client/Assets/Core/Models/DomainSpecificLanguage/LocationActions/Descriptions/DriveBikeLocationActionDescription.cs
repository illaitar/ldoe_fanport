// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DriveBikeLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DriveBikeLocationActionDescription : SimpleLocationActionDescription
    {
        public float SpeedLimit
        {
            // PORTED_RVA: 0x45dbd50
            get;
        }

        public float SpeedLimitSteeringModifier
        {
            // PORTED_RVA: 0x45dbd58
            get;
        }

        public float MaxSpeedNitroBuff
        {
            // PORTED_RVA: 0x45dbd60
            get;
        }

        public float MotorTorqueNitroBuff
        {
            // PORTED_RVA: 0x45dbd68
            get;
        }

        // PORTED_RVA: 0x45dbd70
        public DriveBikeLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpeedLimit = descrNode.GetFloat("speed_limit");
            SpeedLimitSteeringModifier = descrNode.GetFloat("speed_limit_steering_modifier");
            MaxSpeedNitroBuff = descrNode.GetFloat("max_speed_nitro_buff");
            MotorTorqueNitroBuff = descrNode.GetFloat("motor_torque_nitro_buff");
        }
    }
}
