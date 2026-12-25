using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class BoardingEffectPointViewModel : MeshSubAttributePropertiesBaseViewModel<BoardingEffectPoint>
    {
        public BoardingEffectPointViewModel(BoardingEffectPoint model) : base(model)
        {
        }

        public override MeshSubAttributeViewModel Copy()
        {
            var model = new BoardingEffectPoint() { DescriptorName = Model.DescriptorName };
            return new BoardingEffectPointViewModel(model);
        }
    }
}
