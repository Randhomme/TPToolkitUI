using System.Collections.ObjectModel;
using System.Windows.Input;

namespace TPToolkitUI.ViewModels
{
    public class CollectionEditorViewModel<T>(IEnumerable<T> collection, ObservableCollection<T>? selectedItems = null, ICommand? addCommand = null, ICommand? copyCommand = null, ICommand? pasteCommand = null)
    {
        public IEnumerable<T> Collection { get; } = collection;
        public ObservableCollection<T>? SelectedItems { get; } = selectedItems;
        public ICommand? AddCommand { get; } = addCommand;
        public ICommand? CopyCommand { get; } = copyCommand;
        public ICommand? PasteCommand { get; } = pasteCommand;
    }
}
