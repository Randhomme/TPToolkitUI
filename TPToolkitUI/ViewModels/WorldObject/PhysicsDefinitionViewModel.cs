using TPToolkitLib.WorldObject.Definitions;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.WorldObject
{
    public class PhysicsDefinitionViewModel(PhysicsDefinition model) : CustomObservableValidator
    {
        public PhysicsDefinition Model { get; } = model;
    }

    public class PhysicsDefinitionViewModel<T>(T model) : PhysicsDefinitionViewModel(model) where T : PhysicsDefinition
    {
        public new T Model { get; } = model;
    }
}
