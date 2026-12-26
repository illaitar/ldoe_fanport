// PORTED_CLASS: Assets.Core.Manager.ModelViews.RecipeUnlockObserver
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Manager.ModelViews
{
    public class RecipeUnlockObserver : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly DecorativeNotifyQueue _decorativeNotifyQueue;
        private readonly DialogModelView _dialogsModel;
        private readonly List<IRequirementObserver> _observers = new List<IRequirementObserver>();
        private readonly Dictionary<IRequirementObserver, (string, bool, string, string, string)> _observerData = new Dictionary<IRequirementObserver, (string, bool, string, string, string)>();

        // PORTED_RVA: 0x5846c28
        public RecipeUnlockObserver(GameManager manager)
        {
            _manager = manager;
            _decorativeNotifyQueue = manager.ModelView.DecorativeNotifyQueue;
            _dialogsModel = manager.EntityContext.ModelView.DialogsModel;
        }

        // PORTED_RVA: 0x5846d60
        protected override void OnActivate()
        {
            Player player = _manager.Player;
            References references = _manager.References;
            foreach (KeyValuePair<string, IWorkbenchDescription> workbenchPair in references.Workbenches)
            {
                IWorkbenchDescription workbench = workbenchPair.Value;
                if (!workbench.RecipeUnlockNotify && string.IsNullOrEmpty(workbench.RecipeUnlockAnalyticsCategory))
                {
                    continue;
                }

                foreach (string recipeId in workbench.Recipes.Keys)
                {
                    IWorkbenchRecipeDescription recipe = references.WorkbenchRecipes[recipeId];
                    if (string.IsNullOrEmpty(recipe.VisibleRequirementId))
                    {
                        continue;
                    }

                    bool notify;
                    if (workbench.RecipeUnlockNotify && !string.IsNullOrEmpty(recipe.RewardStack.Item1))
                    {
                        notify = true;
                    }
                    else if (!string.IsNullOrEmpty(workbench.RecipeUnlockAnalyticsCategory))
                    {
                        notify = false;
                    }
                    else
                    {
                        continue;
                    }

                    IRequirement requirement = references.Requirements[recipe.VisibleRequirementId].Requirement;
                    if (requirement.Type == "true" || requirement.Type == "false")
                    {
                        continue;
                    }

                    if (requirement.Check(player, player.Context.Arguments))
                    {
                        continue;
                    }

                    IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, new object[] { player, requirement });
                    observer.Completed += OnRequirementCompleted;
                    observer.Attach();
                    _observers.Add(observer);
                    _observerData[observer] = (recipe.RewardStack.Item1, notify, workbenchPair.Key, recipeId, workbench.RecipeUnlockAnalyticsCategory);
                }
            }
        }

        // PORTED_RVA: 0x5847d68
        private void OnRequirementCompleted(IRequirementObserver observer)
        {
            if (!_observerData.Remove(observer, out (string, bool, string, string, string) data))
            {
                return;
            }

            observer.Completed -= OnRequirementCompleted;
            observer.Detach();
            _observers.Remove(observer);
            _manager.ModelView.RecipeUnlockModelView.NotifyRecipeUnlocked();

            if (!string.IsNullOrEmpty(data.Item5))
            {
                _manager.AnalyticsManager.CustomTrack(true, true, data.Item5, "learn_recipe", data.Item3, 1, data.Item4);
            }

            if (!data.Item2)
            {
                return;
            }

            if (!_manager.References.InventoryStackViews.TryGetValue(data.Item1, out InventoryStackView stackView))
            {
                return;
            }

            string sprite = stackView.Sprite;
            _decorativeNotifyQueue.Enqueue("new_skin_notify", () =>
            {
                Dictionary<string, object> dialogParams = new Dictionary<string, object>
                {
                    { "caption_term", "ui_recipes_widget_new_recipes" },
                    { "sprite", sprite }
                };
                _dialogsModel.ShowOverlayDialog(new DialogParams("new_skin_notify", dialogParams));
            });
        }

        // PORTED_RVA: 0x58480c8
        protected override void OnDeactivate()
        {
            foreach (IRequirementObserver observer in _observers)
            {
                observer.Completed -= OnRequirementCompleted;
                observer.Detach();
            }

            _observers.Clear();
            _observerData.Clear();
        }
    }
}
