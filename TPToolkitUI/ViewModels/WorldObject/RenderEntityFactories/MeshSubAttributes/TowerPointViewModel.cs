using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class TowerPointViewModel(TowerPoint model) : MeshSubAttributePropertiesBaseViewModel<TowerPoint>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new TowerPoint() { DescriptorName = Model.DescriptorName };
            return new TowerPointViewModel(model);
        }
    }
}
