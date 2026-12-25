using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class GunVerticalPivotPlacementViewModel(GunVerticalPivotPlacement model) : MeshSubAttributePropertiesBaseViewModel<GunVerticalPivotPlacement>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new GunVerticalPivotPlacement() { DescriptorName = Model.DescriptorName };
            return new GunVerticalPivotPlacementViewModel(model);
        }
    }
}
