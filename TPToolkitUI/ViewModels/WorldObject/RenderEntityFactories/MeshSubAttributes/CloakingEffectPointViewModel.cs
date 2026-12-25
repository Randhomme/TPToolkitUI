using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class CloakingEffectPointViewModel : MeshSubAttributePropertiesBaseViewModel<CloakingEffectPoint>
    {
        public CloakingEffectPointViewModel(CloakingEffectPoint model) : base(model)
        {
        }

        public override MeshSubAttributeViewModel Copy()
        {
            var model = new CloakingEffectPoint() { DescriptorName = Model.DescriptorName };
            return new CloakingEffectPointViewModel(model);
        }
    }
}
