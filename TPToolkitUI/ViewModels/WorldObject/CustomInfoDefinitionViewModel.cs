using TPToolkitLib.WorldObject.Definitions;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.WorldObject
{
    public class CustomInfoDefinitionViewModel(CustomInfoDefinition model) : CustomObservableValidator
    {
        public CustomInfoDefinition Model { get; } = model;
    }

    public class CustomInfoDefinitionViewModel<T>(T model) : CustomInfoDefinitionViewModel(model) where T : CustomInfoDefinition
    {
        public new T Model { get; } = model;
    }
}
