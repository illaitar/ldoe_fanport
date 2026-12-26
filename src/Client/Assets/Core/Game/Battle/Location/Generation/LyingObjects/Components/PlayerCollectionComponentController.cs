// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerCollectionComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerCollectionComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.PlayerCollectionComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlayerCollectionComponentContainer _container;

        // PORTED_RVA: 0x4b15cd8
        public PlayerCollectionComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.PlayerCollectionComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlayerCollectionComponentContainer)container;
        }

        // PORTED_RVA: 0x4b15db8
        protected override void OnInit()
        {
            global::Assets.Core.Models.Builder.Collections.IBuildingCollection collection = ComponentDescription.GetCollection(_context.Player);
            global::System.Collections.Generic.List<string> collectedItems = new global::System.Collections.Generic.List<string>();
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Extensions.IntPrivate> pair in collection.Description.Collections)
            {
                if (collection.Amounts.TryGetValue(pair.Key, out global::Extensions.IntPrivate amount) && amount.GetValue() >= pair.Value.GetValue())
                {
                    collectedItems.Add(pair.Key);
                }
            }
            _container.InitPlayerCollection(collection.IsCompleted, collectedItems);
        }

        // PORTED_RVA: 0x4b16460
        protected override void OnDispose()
        {
        }
    }
}
