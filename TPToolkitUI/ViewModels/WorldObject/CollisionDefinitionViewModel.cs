using TPToolkitLib.WorldObject.Definitions;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.WorldObject
{
    public class CollisionDefinitionViewModel(CollisionDefinition model) : CustomObservableValidator
    {
        public CollisionDefinition Model { get; } = model;
    }

    public class CollisionDefinitionViewModel<T>(T model) : CollisionDefinitionViewModel(model) where T : CollisionDefinition
    {
        public new T Model { get; } = model;
    }
}
