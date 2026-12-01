using TPToolkitLib.WorldObject.Definitions;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.WorldObject
{
    public class AiEntityDefinitionViewModel(AiEntityDefinition model) : CustomObservableValidator
    {
        public AiEntityDefinition Model { get; } = model;
    }

    public class AiEntityDefinitionViewModel<T>(T model) : AiEntityDefinitionViewModel(model) where T : AiEntityDefinition
    {
        public new T Model { get; } = model;
    }
}
