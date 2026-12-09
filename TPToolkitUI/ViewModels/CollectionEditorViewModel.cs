using System.Windows.Input;

namespace TPToolkitUI.ViewModels
{
    public class CollectionEditorViewModel(IEnumerable<object> collection, ICommand? addCommand = null)
    {
        public IEnumerable<object> Collection { get; } = collection;
        public ICommand? AddCommand { get; } = addCommand;
    }
}
