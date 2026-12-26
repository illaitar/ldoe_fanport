// PORTED_CLASS: EnterLocationObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class EnterLocationObjectController : global::Assets.Core.Game.ControllerBase
{
    public global::UnityEngine.Collider Collider;
    private global::Assets.Core.Models.Users.LocationObject.LocationObjectModel _locationObjectModel;

    // PORTED_RVA: 0x44c6d20
    public EnterLocationObjectController()
    {
    }

    // PORTED_RVA: 0x44c6b94
    public void Init(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject)
    {
        _locationObjectModel = locationObject;
    }

    // PORTED_RVA: 0x44c6b9c
    private void OnTriggerEnter(global::UnityEngine.Collider other)
    {
        global::Assets.Core.Game.Battle.Target.DoorTriggerController component = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
        if (component != null && component.CharacterModel != null)
        {
            _locationObjectModel.CallEnter(component.CharacterModel);
        }
    }

    // PORTED_RVA: 0x44c6c58
    private void OnTriggerExit(global::UnityEngine.Collider other)
    {
        global::Assets.Core.Game.Battle.Target.DoorTriggerController component = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
        if (component != null && component.CharacterModel != null)
        {
            _locationObjectModel.CallExit(component.CharacterModel);
        }
    }

    // PORTED_RVA: 0x44c6d14
    public override void Dispose()
    {
        _locationObjectModel = null;
    }
}
