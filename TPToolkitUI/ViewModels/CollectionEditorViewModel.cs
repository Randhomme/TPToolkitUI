using System.Windows.Input;

namespace TPToolkitUI.ViewModels
{
    public class CollectionEditorViewModel<T>(IEnumerable<T> collection, IList<T>? selectedItems = null, ICommand? addCommand = null, ICommand? copyCommand = null, ICommand? pasteCommand = null)
    {
        public IEnumerable<T> Collection { get; } = collection;
        public IList<T>? SelectedItems { get; } = selectedItems;
        public ICommand? AddCommand { get; } = addCommand;
        public ICommand? CopyCommand { get; } = copyCommand;
        public ICommand? PasteCommand { get; } = pasteCommand;
    }
}
