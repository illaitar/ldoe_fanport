// PORTED_CLASS: Framework.Legacy.Ecs.Model.SelectedChangedHandler`1
namespace Framework.Legacy.Ecs.Model
{
    // PORTED_RVA: 0x7a7eb24
    // PORTED_RVA: 0x7a7ec30
    public delegate void SelectedChangedHandler<TSelected>(global::Framework.Legacy.Ecs.Model.ISelectedModel<TSelected> model, TSelected oldValue, TSelected value) where TSelected : class, global::Framework.Legacy.Core.Identified.IIdentified;
}
