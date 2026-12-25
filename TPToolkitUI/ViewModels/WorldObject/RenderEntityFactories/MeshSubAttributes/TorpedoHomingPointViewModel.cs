using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class TorpedoHomingPointViewModel(TorpedoHomingPoint model) : MeshSubAttributePropertiesBaseViewModel<TorpedoHomingPoint>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new TorpedoHomingPoint() { DescriptorName = Model.DescriptorName };
            return new TorpedoHomingPointViewModel(model);
        }
    }
}
