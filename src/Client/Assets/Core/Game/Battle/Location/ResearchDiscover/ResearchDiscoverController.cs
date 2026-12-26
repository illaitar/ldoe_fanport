// PORTED_CLASS: Assets.Core.Game.Battle.Location.ResearchDiscover.ResearchDiscoverController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.ResearchDiscover
{
    public class ResearchDiscoverController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        public global::Assets.Core.Game.Battle.Location.Triggers.UseTriggerContainer Container;
        public string ResearchId;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject _simpleLocationObject;

        // PORTED_RVA: 0x4ac5a04
        // PORTED_RVA: 0x4ac5ab4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ac5b64
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _simpleLocationObject;

        // PORTED_RVA: 0x4ac5b6c
        // PORTED_RVA: 0x4ac5b74
        public string Id { get; private set; }

        // PORTED_RVA: 0x4ac5b7c
        public float Radius => Container.Radius;

        // PORTED_RVA: 0x4ac5b94
        public string ControllerTag => "research_discover";

        // PORTED_RVA: 0x4ac5bd4
        public global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ac5bec
        // PORTED_RVA: 0x4ac5bf4
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ac5bfc
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ac5c14
        // PORTED_RVA: 0x4ac5c1c
        public global::Assets.Core.Models.Research.IResearch Research { get; private set; }

        // PORTED_RVA: 0x4ac5c24
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            Id = ControllerTag;
            _manager = manager;
            Research = _manager.Player.Researches[ResearchId];
            _simpleLocationObject = new global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject("research_discover");
            _simpleLocationObject.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("position").Value = Container.Transform.position;
            _simpleLocationObject.SetBounds(Container.Collider.bounds);
            _simpleLocationObject.SetAsPrimitiveProperty("research_id", ResearchId);
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_simpleLocationObject, battleController.BattleContext);
            _locationObjectController.Init();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ac5e94
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default) => false;

        // PORTED_RVA: 0x4ac5e9c
        public void Discover()
        {
            Research.Discover(_manager.Player);
        }

        // PORTED_RVA: 0x4ac5f58
        public override void Dispose()
        {
            _locationObjectController.Dispose();
            IsInitialized = false;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ac5fa0
        public ResearchDiscoverController()
        {
        }
    }
}
