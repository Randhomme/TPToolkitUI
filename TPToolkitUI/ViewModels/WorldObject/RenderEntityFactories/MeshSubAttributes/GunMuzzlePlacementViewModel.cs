using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class GunMuzzlePlacementViewModel(GunMuzzlePlacement model) : MeshSubAttributePropertiesBaseViewModel<GunMuzzlePlacement>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new GunMuzzlePlacement() { DescriptorName = Model.DescriptorName };
            return new GunMuzzlePlacementViewModel(model);
        }
    }
}
