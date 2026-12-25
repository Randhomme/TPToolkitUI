using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class FullyCloakedEffectPointViewModel(FullyCloakedEffectPoint model) : MeshSubAttributePropertiesBaseViewModel<FullyCloakedEffectPoint>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new FullyCloakedEffectPoint() { DescriptorName = Model.DescriptorName };
            return new FullyCloakedEffectPointViewModel(model);
        }
    }
}
