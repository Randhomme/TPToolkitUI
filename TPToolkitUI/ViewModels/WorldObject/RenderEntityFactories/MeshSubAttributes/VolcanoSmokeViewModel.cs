using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class VolcanoSmokeViewModel(VolcanoSmoke model) : MeshSubAttributePropertiesBaseViewModel<VolcanoSmoke>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new VolcanoSmoke() { DescriptorName = Model.DescriptorName };
            return new VolcanoSmokeViewModel(model);
        }
    }
}
