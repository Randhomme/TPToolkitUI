using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class FlagAttachmentPointViewModel(FlagAttachmentPoint model) : MeshSubAttributePropertiesBaseViewModel<FlagAttachmentPoint>(model)
    {
        public override MeshSubAttributeViewModel Copy()
        {
            var model = new FlagAttachmentPoint() { DescriptorName = Model.DescriptorName };
            return new FlagAttachmentPointViewModel(model);
        }
    }
}
