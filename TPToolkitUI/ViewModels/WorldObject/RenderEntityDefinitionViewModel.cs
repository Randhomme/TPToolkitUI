using TPToolkitLib.WorldObject.Definitions;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.WorldObject
{
    public class RenderEntityDefinitionViewModel(RenderEntityDefinition model) : CustomObservableValidator
    {
        public RenderEntityDefinition Model { get; } = model;
    }

    public class RenderEntityDefinitionViewModel<T>(T model) : RenderEntityDefinitionViewModel(model) where T : RenderEntityDefinition
    {
        public new T Model { get; } = model;
    }
}
