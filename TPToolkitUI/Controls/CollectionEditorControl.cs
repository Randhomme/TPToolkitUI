using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace TPToolkitUI.Controls
{
    [TemplatePart(Name = "PART_DataGrid", Type = typeof(DataGrid))]
    [TemplatePart(Name = "PART_ButtonsPanel", Type = typeof(StackPanel))]
    [TemplatePart(Name = "PART_AddButton", Type = typeof(Button))]
    [TemplatePart(Name = "PART_DeleteSelectedButton", Type = typeof(Button))]
    [TemplatePart(Name = "PART_MoveUpButton", Type = typeof(Button))]
    [TemplatePart(Name = "PART_MoveDownButton", Type = typeof(Button))]
    public partial class CollectionEditorControl : Control
    {
        private IList? EditableList => ItemsSource as IList;
        private IList<ItemWrapper> SelectedWrappers => dataGrid?.SelectedItems.OfType<ItemWrapper>().ToList() ?? [];
        private INotifyCollectionChanged? observableItemsSource, _selectedItemsNotifier;
        private Type? itemsType;
        private DataGrid? dataGrid;
        private StackPanel? buttonsPanel;
        private Button? addButton;
        private Button? deleteSelectedButton;
        private Button? moveUpButton;
        private Button? moveDownButton;
        private readonly RelayCommand<object> deleteCommand;
        private readonly RelayCommand deleteSelectedCommand;
        private readonly RelayCommand moveUpCommand;
        private readonly RelayCommand moveDownCommand;
        private readonly DataGridColumn deleteButtonColumn;
        private bool isUpdatingSelection, wrappersReady, pendingSelectionApply, isSortingItems;

        public CollectionEditorControl()
        {
            Columns = [];
            deleteSelectedCommand = new RelayCommand(DeleteSelectedItems, CanDeleteSelectedItems);
            deleteCommand = new RelayCommand<object>(DeleteItem);
            moveUpCommand = new RelayCommand(() => MoveSelectedItems(-1), () => CanMoveSelectedItems(-1));
            moveDownCommand = new RelayCommand(() => MoveSelectedItems(1), () => CanMoveSelectedItems(1));
            var buttonFactory = new FrameworkElementFactory(typeof(Button));
            var imageFactory = new FrameworkElementFactory(typeof(Image));
            imageFactory.SetValue(Image.SourceProperty, new BitmapImage(new Uri("pack://application:,,,/TPToolkitUI;component/Images/Cross.png")));
            buttonFactory.AppendChild(imageFactory);
            buttonFactory.SetValue(Button.CommandProperty, deleteCommand);
            buttonFactory.SetBinding(Button.CommandParameterProperty, new Binding("Item"));
            deleteButtonColumn = new DataGridTemplateColumn()
            {
                CanUserSort = false,
                CellTemplate = new DataTemplate()
                {
                    VisualTree = buttonFactory,
                },
            };
        }

        internal ObservableCollection<ItemWrapper>? Wrappers
        {
            get => (ObservableCollection<ItemWrapper>)GetValue(WrappersProperty);
        }

        private static readonly DependencyPropertyKey WrappersPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(Wrappers), typeof(ObservableCollection<ItemWrapper>), typeof(CollectionEditorControl), new PropertyMetadata(null));

        internal static readonly DependencyProperty WrappersProperty = WrappersPropertyKey.DependencyProperty;

        public bool GridOnlyMode
        {
            get => (bool)GetValue(GridOnlyModeProperty);
            set => SetValue(GridOnlyModeProperty, value);
        }

        public static readonly DependencyProperty GridOnlyModeProperty =
            DependencyProperty.Register(nameof(GridOnlyMode), typeof(bool), typeof(CollectionEditorControl), new PropertyMetadata(false));

        public bool ShowDeleteButtonColumn
        {
            get => (bool)GetValue(ShowDeleteButtonColumnProperty);
            set => SetValue(ShowDeleteButtonColumnProperty, value);
        }

        public static readonly DependencyProperty ShowDeleteButtonColumnProperty =
            DependencyProperty.Register(nameof(ShowDeleteButtonColumn), typeof(bool), typeof(CollectionEditorControl), new PropertyMetadata(true, OnShowDeleteButtonColumnChanged));

        public bool ShowButtonsPanel
        {
            get => (bool)GetValue(ShowButtonsPanelProperty);
            set => SetValue(ShowButtonsPanelProperty, value);
        }

        public static readonly DependencyProperty ShowButtonsPanelProperty =
            DependencyProperty.Register(nameof(ShowButtonsPanel), typeof(bool), typeof(CollectionEditorControl), new PropertyMetadata(true, OnShowButtonsPanelChanged));

        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(CollectionEditorControl), new PropertyMetadata(null, OnItemsSourceChanged));

        internal ItemWrapper? SelectedWrapper
        {
            get { return (ItemWrapper?)GetValue(SelectedWrapperProperty); }
            set { SetValue(SelectedWrapperProperty, value); }
        }

        private static readonly DependencyProperty SelectedWrapperProperty =
            DependencyProperty.Register(nameof(SelectedWrapper), typeof(ItemWrapper), typeof(CollectionEditorControl), new FrameworkPropertyMetadata(null, OnSelectedItemWrapperChanged) { BindsTwoWayByDefault = true, DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

        public object? SelectedItem
        {
            get { return (object?)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(CollectionEditorControl), new FrameworkPropertyMetadata(null, OnSelectedItemChanged) { BindsTwoWayByDefault = true, DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }

        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(CollectionEditorControl), new FrameworkPropertyMetadata(-1) { BindsTwoWayByDefault = true, DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

        public ObservableCollection<DataGridColumn> Columns
        {
            get { return (ObservableCollection<DataGridColumn>)GetValue(ColumnsProperty); }
            set { SetValue(ColumnsProperty, value); }
        }

        public static readonly DependencyProperty ColumnsProperty =
            DependencyProperty.Register(nameof(Columns), typeof(ObservableCollection<DataGridColumn>), typeof(CollectionEditorControl));

        public bool OverrideColumnsFromTemplate
        {
            get { return (bool)GetValue(OverrideColumnsFromTemplateProperty); }
            set { SetValue(OverrideColumnsFromTemplateProperty, value); }
        }

        public static readonly DependencyProperty OverrideColumnsFromTemplateProperty =
            DependencyProperty.Register(nameof(OverrideColumnsFromTemplate), typeof(bool), typeof(CollectionEditorControl), new PropertyMetadata(true));

        public IList SelectedItems
        {
            get { return (IList)GetValue(SelectedItemsProperty); }
            set { SetValue(SelectedItemsProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemsProperty =
            DependencyProperty.Register(nameof(SelectedItems), typeof(IList), typeof(CollectionEditorControl), new PropertyMetadata(null, OnSelectedItemsChanged));

        public ICommand? AddCommand
        {
            get { return (ICommand)GetValue(AddCommandProperty); }
            set { SetValue(AddCommandProperty, value); }
        }

        public static readonly DependencyProperty AddCommandProperty =
            DependencyProperty.Register(nameof(AddCommand), typeof(ICommand), typeof(CollectionEditorControl), new PropertyMetadata(null, OnAddCommandChanged));

        public ICommand? CopyCommand
        {
            get { return (ICommand)GetValue(CopyCommandProperty); }
            set { SetValue(CopyCommandProperty, value); }
        }

        public static readonly DependencyProperty CopyCommandProperty =
            DependencyProperty.Register(nameof(CopyCommand), typeof(ICommand), typeof(CollectionEditorControl));

        public ICommand? PasteCommand
        {
            get { return (ICommand)GetValue(PasteCommandProperty); }
            set { SetValue(PasteCommandProperty, value); }
        }

        public static readonly DependencyProperty PasteCommandProperty =
            DependencyProperty.Register(nameof(PasteCommand), typeof(ICommand), typeof(CollectionEditorControl));

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CollectionEditorControl)d;
            control.DetachFromOldItemsSource();
            control.AttachToNewItemsSource(e.NewValue);
            control.GetItemsType();
            control.UpdateAddButton();
        }

        private static void OnAddCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((CollectionEditorControl)d).UpdateAddButton();
        }

        private static void OnShowDeleteButtonColumnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((CollectionEditorControl)d).UpdateDeleteButtonColumn();
        }

        private static void OnShowButtonsPanelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((CollectionEditorControl)d).UpdateButtonsPanel();
        }

        private static void OnSelectedItemWrapperChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(e.NewValue is ItemWrapper wrapper)
            {
                var control = (CollectionEditorControl)d;
                control.SelectedItem = wrapper.Item;
            }
            else
            {
                var control = (CollectionEditorControl)d;
                control.SelectedItem = null;
            }
        }

        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            
        }

        private static void OnSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CollectionEditorControl)d;
            control.DetachFromOldSelectedItems();
            control.AttachToNewSelectedItems(e.NewValue);
        }

        private void DetachFromOldSelectedItems()
        {
            _selectedItemsNotifier?.CollectionChanged -= OnSelectedItemsCollectionChanged;
        }

        private void AttachToNewSelectedItems(object newValue)
        {
            _selectedItemsNotifier = newValue as INotifyCollectionChanged;

            if (_selectedItemsNotifier != null)
            {
                _selectedItemsNotifier.CollectionChanged += OnSelectedItemsCollectionChanged;
                ApplySelectedItemsToDataGridSelectionIfPossible();
            }
        }

        private void OnSelectedItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (isUpdatingSelection || dataGrid == null)
                return;

            isUpdatingSelection = true;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (var item in e.NewItems)
                    {
                        var wrapper = Wrappers.FirstOrDefault((w) => w.Item == item);
                        dataGrid.SelectedItems.Add(wrapper);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (var item in e.OldItems)
                    {
                        var wrapper = Wrappers.FirstOrDefault((w) => w.Item == item);
                        dataGrid.SelectedItems.Remove(wrapper);
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    {
                        dataGrid.SelectedItems.Clear();
                        break;
                    }
            }

            if (dataGrid.SelectedItems.Count > 0)
                dataGrid.ScrollIntoView(dataGrid.SelectedItems[dataGrid.SelectedItems.Count - 1]);

            isUpdatingSelection = false;
        }

        private void DetachFromOldItemsSource()
        {
            wrappersReady = false;

            observableItemsSource?.CollectionChanged -= OnItemsSourceCollectionChanged;

            if (Wrappers != null)
            {
                foreach (var wrapper in Wrappers)
                    wrapper.Dispose();

                Wrappers.Clear();
            }

            observableItemsSource = null;
        }

        private void AttachToNewItemsSource(object newValue)
        {
            if (Wrappers == null)
                SetValue(WrappersPropertyKey, new ObservableCollection<ItemWrapper>());

            if (newValue is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                    Wrappers!.Add(new ItemWrapper(item));
            }

            observableItemsSource = newValue as INotifyCollectionChanged;
            observableItemsSource?.CollectionChanged += OnItemsSourceCollectionChanged;

            wrappersReady = true;
        }

        private void OnItemsSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (isSortingItems)
                return;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        var index = e.NewStartingIndex;
                        foreach (var item in e.NewItems)
                        {
                            Wrappers?.Insert(index, new ItemWrapper(item));
                            index++;
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    RemoveWrapper(e.OldStartingIndex);
                    UpdateFromIndex(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    ResetWrappers();
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        foreach (var item in e.OldItems)
                            RemoveWrapper(item);
                        var index = e.NewStartingIndex;
                        foreach (var item in e.NewItems)
                        {
                            Wrappers?.Insert(index, new ItemWrapper(item));
                            index++;
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    Wrappers?.Move(e.OldStartingIndex, e.NewStartingIndex);
                    UpdateFromIndex(Math.Min(e.OldStartingIndex, e.NewStartingIndex), Math.Max(e.OldStartingIndex, e.NewStartingIndex) + 1);
                    break;
            }
            moveUpCommand.NotifyCanExecuteChanged();
            moveDownCommand.NotifyCanExecuteChanged();
        }

        private void RemoveWrapper(object item)
        {
            var wrapper = Wrappers.FirstOrDefault(w => ReferenceEquals(w.Item, item));
            if (wrapper != null)
            {
                wrapper.Dispose();
                Wrappers?.Remove(wrapper);
            }
        }

        private void RemoveWrapper(int index)
        {
            if (Wrappers != null && index < Wrappers.Count)
            {
                var wrapper = Wrappers[index];
                if (wrapper != null)
                {
                    wrapper.Dispose();
                    Wrappers.RemoveAt(index);
                }
            }
        }

        private void ResetWrappers()
        {
            if (Wrappers != null)
            {
                foreach (var wrapper in Wrappers)
                    wrapper.Dispose();

                Wrappers.Clear();

                if (ItemsSource is IEnumerable enumerable)
                {
                    foreach (var item in enumerable)
                        Wrappers.Add(new ItemWrapper(item));
                }
            }
        }

        private void UpdateAddButton()
        {
            if (addButton == null)
                return;

            addButton.Command = AddCommand;
            addButton.Visibility = AddCommand != null ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateDeleteButtonColumn()
        {
            if (dataGrid == null)
                return;

            if (ShowDeleteButtonColumn)
            {
                if (!dataGrid.Columns.Contains(deleteButtonColumn))
                    dataGrid.Columns.Add(deleteButtonColumn);
            }
            else
            {
                dataGrid.Columns.Remove(deleteButtonColumn);
            }
        }

        private void UpdateButtonsPanel()
        {
            if (buttonsPanel == null)
                return;

            buttonsPanel.Visibility = ShowButtonsPanel ? Visibility.Visible : Visibility.Collapsed;
        }

        public override void OnApplyTemplate()
        {
            if (dataGrid != null)
            {
                dataGrid.PreviewMouseDown -= OnDataGridPreviewMouseDown;
                dataGrid.SelectionChanged -= DataGrid_SelectionChanged;
                dataGrid.LoadingRow -= DataGrid_LoadingRow;
                dataGrid.Sorting -= OnDataGridSorting;
                dataGrid.Columns.Clear();
                dataGrid.SelectedItems.Clear();
                dataGrid.CommandBindings.Clear();
            }

            base.OnApplyTemplate();

            dataGrid = GetTemplateChild("PART_DataGrid") as DataGrid;
            buttonsPanel = GetTemplateChild("PART_ButtonsPanel") as StackPanel;
            addButton = GetTemplateChild("PART_AddButton") as Button;
            deleteSelectedButton = GetTemplateChild("PART_DeleteSelectedButton") as Button;
            moveUpButton = GetTemplateChild("PART_MoveUpButton") as Button;
            moveDownButton = GetTemplateChild("PART_MoveDownButton") as Button;
            UpdateButtonsPanel();
            if (dataGrid != null)
            {
                dataGrid.PreviewMouseDown += OnDataGridPreviewMouseDown;
                dataGrid.SelectionChanged += DataGrid_SelectionChanged;
                dataGrid.LoadingRow += DataGrid_LoadingRow;
                dataGrid.Sorting += OnDataGridSorting;
                if (pendingSelectionApply)
                    ApplySelectedItemsToDataGridSelectionIfPossible();
                if (Columns.Count > 0)
                {
                    if (OverrideColumnsFromTemplate)
                        dataGrid.Columns.Clear();
                    foreach (var column in Columns)
                    {
                        dataGrid.Columns.Add(column);
                    }
                }
                UpdateDeleteButtonColumn();
                dataGrid.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, OnCopyExecuted, OnCopyCanExecute));
                dataGrid.CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, OnPasteExecuted, OnPasteCanExecute));
            }
            UpdateAddButton();
            deleteSelectedButton?.Command = deleteSelectedCommand;
            moveUpButton?.Command = moveUpCommand;
            moveDownButton?.Command = moveDownCommand;
        }

        private void OnDataGridPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid && !grid.IsKeyboardFocusWithin)
            {
                grid.Focus();
                Keyboard.Focus(grid);
            }
        }

        private void OnCopyExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (CopyCommand?.CanExecute(null) == true)
                CopyCommand.Execute(null);
        }

        private void OnCopyCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = CopyCommand?.CanExecute(null) == true;
        }

        private void OnPasteExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (PasteCommand?.CanExecute(null) == true)
                PasteCommand.Execute(null);
        }

        private void OnPasteCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = PasteCommand?.CanExecute(null) == true;
        }

        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = e.Row.GetIndex() + 1;
        }

        private void OnDataGridSorting(object sender, DataGridSortingEventArgs e)
        {
            var editableList = EditableList;
            var sortPropertyPath = GetSortPropertyPath(e.Column);
            if (editableList == null || editableList.IsReadOnly || Wrappers == null || string.IsNullOrWhiteSpace(sortPropertyPath))
                return;

            var direction = e.Column.SortDirection == ListSortDirection.Ascending
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;
            var sortedView = new ListCollectionView(Wrappers);
            sortedView.SortDescriptions.Add(new SortDescription(sortPropertyPath, direction));
            sortedView.Refresh();
            var sortedWrappers = sortedView.Cast<ItemWrapper>().ToList();
            if (sortedWrappers.Count != editableList.Count)
                return;

            e.Handled = true;
            if (dataGrid != null)
                foreach (var column in dataGrid.Columns)
                    if (!ReferenceEquals(column, e.Column))
                        column.SortDirection = null;
            e.Column.SortDirection = direction;
            isSortingItems = true;
            try
            {
                var moveMethod = editableList.GetType().GetMethod("Move", [typeof(int), typeof(int)]);
                if (moveMethod != null)
                {
                    for (var i = 0; i < sortedWrappers.Count; i++)
                    {
                        var currentIndex = Wrappers.IndexOf(sortedWrappers[i]);
                        if (currentIndex != i)
                        {
                            moveMethod.Invoke(editableList, [currentIndex, i]);
                            Wrappers.Move(currentIndex, i);
                        }
                    }
                }
                else
                {
                    for (var i = 0; i < sortedWrappers.Count; i++)
                        editableList[i] = sortedWrappers[i].Item;

                    for (var i = 0; i < sortedWrappers.Count; i++)
                    {
                        var currentIndex = Wrappers.IndexOf(sortedWrappers[i]);
                        if (currentIndex != i)
                            Wrappers.Move(currentIndex, i);
                    }
                }
            }
            finally
            {
                isSortingItems = false;
            }

            UpdateFromIndex(0);
            moveUpCommand.NotifyCanExecuteChanged();
            moveDownCommand.NotifyCanExecuteChanged();
        }

        private static string GetSortPropertyPath(DataGridColumn column)
        {
            var path = column.SortMemberPath;
            if (string.IsNullOrWhiteSpace(path) && column is DataGridBoundColumn boundColumn && boundColumn.Binding is Binding binding)
                path = binding.Path?.Path ?? string.Empty;

            if (string.IsNullOrWhiteSpace(path) || path == nameof(ItemWrapper.Display) || path == nameof(ItemWrapper.Item) || path.StartsWith(nameof(ItemWrapper.Item) + ".", StringComparison.Ordinal))
                return path;

            return $"{nameof(ItemWrapper.Item)}.{path}";
        }

        private void UpdateFromIndex(int startIndex, int stopIndex = -1)
        {
            if (dataGrid != null)
            {
                if (stopIndex < 0)
                    stopIndex = dataGrid.Items.Count;
                for (int i = startIndex; i < stopIndex; i++)
                {
                    if (dataGrid.ItemContainerGenerator.ContainerFromIndex(i) is DataGridRow row)
                    {
                        row.Header = i + 1;
                    }
                }
            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyDataGridSelectionToSelectedItemsIfPossible(e.AddedItems, e.RemovedItems);
            moveUpCommand.NotifyCanExecuteChanged();
            moveDownCommand.NotifyCanExecuteChanged();
            deleteSelectedCommand.NotifyCanExecuteChanged();
        }

        private void ApplyDataGridSelectionToSelectedItemsIfPossible(IList addedItems, IList removedItems)
        {
            if (isUpdatingSelection || dataGrid == null || SelectedItems == null)
                return;

            isUpdatingSelection = true;

            try
            {
                foreach (var w in addedItems.OfType<ItemWrapper>())
                    SelectedItems.Add(w.Item);
                foreach (var w in removedItems.OfType<ItemWrapper>())
                    SelectedItems.Remove(w.Item);
            }
            finally
            {
                isUpdatingSelection = false;
            }
        }

        private void ApplySelectedItemsToDataGridSelectionIfPossible()
        {
            if (!wrappersReady || dataGrid == null || Wrappers == null)
            {
                pendingSelectionApply = true;
                return;
            }

            if (isUpdatingSelection)
                return;

            isUpdatingSelection = true;

            try
            {
                dataGrid.SelectedItems.Clear();

                foreach(var item in SelectedItems)
                {
                    var wrapper = Wrappers.FirstOrDefault((w) => w.Item == item);
                    dataGrid.SelectedItems.Add(wrapper);
                }
                if (dataGrid.SelectedItems.Count > 0)
                    dataGrid.ScrollIntoView(dataGrid.SelectedItems[dataGrid.SelectedItems.Count - 1]);
            }
            finally
            {
                isUpdatingSelection = false;
                pendingSelectionApply = false;
            }
        }

        private void GetItemsType()
        {
            itemsType = ItemsSource?.GetType().GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IList<>))?.GetGenericArguments()[0];
        }

        private void DeleteItem(object? item)
        {
            if (EditableList != null)
            {
                var index = EditableList.IndexOf(item);
                EditableList.RemoveAt(index);
                UpdateFromIndex(index);
            }
        }

        private void DeleteSelectedItems()
        {
            if (Wrappers != null)
            {
                var indices = SelectedWrappers
                    .Select(i => Wrappers.IndexOf(i))
                    .OrderBy(i => i)
                    .ToList();
                foreach (var wrapper in SelectedWrappers)
                {
                    EditableList?.Remove(wrapper.Item);
                }
                UpdateFromIndex(indices.FirstOrDefault());
            }
        }

        private bool MoveItem(int oldIndex, int newIndex)
        {
            if (EditableList == null)
                return false;

            var moveMethod = EditableList.GetType().GetMethod("Move", [typeof(int), typeof(int)]);
            if (moveMethod != null)
            {
                moveMethod.Invoke(EditableList, [oldIndex, newIndex]);
                return true;
            }
            (EditableList[oldIndex], EditableList[newIndex]) = (EditableList[newIndex], EditableList[oldIndex]);
            return false;
        }

        private bool CanDeleteSelectedItems()
        {
            return dataGrid?.SelectedItems.Count > 0;
        }

        private void MoveSelectedItems(int direction)
        {
            var selectedItems = SelectedWrappers;

            if (selectedItems.Count <= 0 || EditableList == null)
                return;

            var items = selectedItems.Select(w => w.Item).ToList();
            var indices = items
                .Select(i => EditableList.IndexOf(i))
                .OrderBy(i => i)
                .ToList();
            var preservesItemIdentity = true;

            if (direction < 0) // Up
            {
                for (int i = 0; i < indices.Count; i++)
                {
                    var index = indices[i];
                    preservesItemIdentity &= MoveItem(index, index + direction);
                }
                UpdateFromIndex(indices.FirstOrDefault() + direction, indices.LastOrDefault() + 1);
            }
            else // Down
            {
                for (int i = indices.Count - 1; i >= 0; i--)
                {
                    var index = indices[i];
                    preservesItemIdentity &= MoveItem(index, index + direction);
                }
                UpdateFromIndex(indices.FirstOrDefault(), indices.LastOrDefault() + direction);
            }

            if (!preservesItemIdentity)
                RestoreSelection(items);

            moveUpCommand.NotifyCanExecuteChanged();
            moveDownCommand.NotifyCanExecuteChanged();
        }

        private bool CanMoveSelectedItems(int direction)
        {
            var selectedItems = SelectedWrappers;
            
            if (selectedItems.Count <= 0 || EditableList == null)
                return false;

            var indices = selectedItems.Select(w => EditableList.IndexOf(w.Item)).OrderBy(i => i).ToList();

            if (indices.Any(i => i < 0))
                return false;

            return direction < 0 ? indices.First() + direction >= 0 : indices.Last() < EditableList.Count - direction;
        }

        private void RestoreSelection(IEnumerable<object> items)
        {
            if (dataGrid != null)
            {
                dataGrid.SelectedItems.Clear();

                foreach (var wrapper in Wrappers.Where(w => items.Contains(w.Item)))
                    dataGrid.SelectedItems.Add(wrapper);
            }
        }
    }

    public sealed class ItemWrapper : ObservableObject, IDisposable
    {
        public object Item { get; }

        public string Display => Item.ToString();

        public ItemWrapper(object item)
        {
            Item = item;

            if (item is INotifyPropertyChanged npc)
                npc.PropertyChanged += OnItemPropertyChanged;
        }

        private void OnItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(nameof(Display));
        }

        public void Dispose()
        {
            if (Item is INotifyPropertyChanged npc)
                npc.PropertyChanged -= OnItemPropertyChanged;
        }
    }
}
