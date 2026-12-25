using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class ToweePointViewModel(ToweePoint model) : MeshSubAttributePropertiesBaseViewModel<ToweePoint>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new ToweePoint() { DescriptorName = Model.DescriptorName };
            return new ToweePointViewModel(model);
        }
    }
}
