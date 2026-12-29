using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelixToolkit.SharpDX;
using HelixToolkit.SharpDX.Model.Scene;
using HelixToolkit.Wpf.SharpDX;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Windows.Media.Media3D;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.Tools;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;
using TPToolkitUI.ViewModels.MeshScene;

namespace TPToolkitUI.ViewModels
{
    public partial class MeshSceneViewModel : ObservableObject, IDisposable
    {
        private readonly ICopyPasteService copyPasteService;
        private readonly IDialogService dialogService;
        private readonly AppSettings settings;
        private IList<MsbNode> msbNodesToBeAdded = [];
        private IList<MsbMesh> msbMeshesToBeAdded = [];
        private IList<MsbBone> msbBonesToBeAdded = [];
        private IList<MsbAnimation> msbAnimationsToBeAdded = [];

        public ObservableCollection<MsbNodeViewModel> Nodes { get; } = [];
        public ObservableCollection<MsbMeshViewModel> Meshes { get; } = [];
        public ObservableCollection<MsbBoneViewModel> Bones { get; } = [];
        public ObservableCollection<MsbAnimationViewModel> Animations { get; } = [];
        private readonly CompositeObservableCollection<MsbElementViewModel> msbElements;
        private readonly List<MsbElementViewModel> selectionOrder = [];
        private readonly HashSet<MsbElementViewModel> selectedElementItems = [];
        private readonly HashSet<MsbElementViewModel> activeElements = [];
        private readonly HashSet<MsbAnimationViewModel> activeAnimations = [];
        private HashSet<MsbElementViewModel> highlightedElementItems = [];
        private bool isUpdatingSelection;

        [ObservableProperty]
        public partial MsbNodeViewModel? SelectedNode { get; set; }
        [ObservableProperty]
        public partial MsbMeshViewModel? SelectedMesh { get; set; }
        [ObservableProperty]
        public partial MsbBoneViewModel? SelectedBone { get; set; }
        [ObservableProperty]
        public partial MsbAnimationViewModel? SelectedAnimation { get; set; }

        public ObservableCollection<MsbNodeViewModel> SelectedNodes { get; } = [];
        public ObservableCollection<MsbMeshViewModel> SelectedMeshes { get; } = [];
        public ObservableCollection<MsbBoneViewModel> SelectedBones { get; } = [];
        public ObservableCollection<MsbAnimationViewModel> SelectedAnimations { get; } = [];

        public EffectsManager EffectsManager { get; }
        public HelixToolkit.Wpf.SharpDX.PerspectiveCamera Camera { get; }
        public ObservableElement3DCollection Meshes3D { get; } = new();

        public MeshSceneViewModel(ICopyPasteService copyPasteService, IDialogService dialogService, AppSettings settings)
        {
            this.copyPasteService = copyPasteService;
            this.copyPasteService.ClipboardChanged += CopyPasteService_ClipboardChanged;
            this.dialogService = dialogService;
            this.settings = settings;
            msbElements = new(Nodes, Meshes, Bones);
            msbElements.CollectionChanged += MsbElements_CollectionChanged;
            Nodes.CollectionChanged += Nodes_CollectionChanged;
            Meshes.CollectionChanged += Meshes_CollectionChanged;
            Animations.CollectionChanged += Animations_CollectionChanged;
            SelectedNodes.CollectionChanged += SelectedNodes_CollectionChanged;
            SelectedMeshes.CollectionChanged += SelectedMeshes_CollectionChanged;
            EffectsManager = new MdbMeshEffectsManager();
            Camera = new HelixToolkit.Wpf.SharpDX.PerspectiveCamera
            {
                Position = new Point3D(20, 5, 0),
                LookDirection = new Vector3D(-20, -5, 0),
                UpDirection = new Vector3D(0, 0, 1),
                FieldOfView = 45,
                FarPlaneDistance = 50000,
                NearPlaneDistance = 0.1
            };
        }

        public void Dispose()
        {
            EffectsManager.Dispose();
        }

        public void RefreshCollections()
        {
            for (int i = 0; i < Meshes.Count; i++)
            {
                Meshes[i].RefreshAvailableMeshes();
            }
        }

        [RelayCommand]
        private void OnImportMeshScene()
        {
            var msbFilePaths = dialogService.BrowseFilesImport("Select a mesh scene files", "Mesh scene (.msb)|*.msb", ".msb", settings.LastMSBImportDirectory);
            if (msbFilePaths.Length > 0)
            {
                settings.LastMSBImportDirectory = Path.GetDirectoryName(msbFilePaths[0]);
                dialogService.StartAsyncWorkWithProgress((p, l) => ImportMeshScene(msbFilePaths, p, l), true, true);
                UpdateCollections();
            }
        }

        [RelayCommand]
        private void OnExportMeshScene()
        {
            var msbFilePath = dialogService.BrowseFileExport("Save your mesh scene to a file", "Mesh scene (.msb)|*.msb", ".msb", settings.LastMSBExportDirectory);
            if (!string.IsNullOrWhiteSpace(msbFilePath))
            {
                settings.LastMSBExportDirectory = Path.GetDirectoryName(msbFilePath);
                dialogService.StartAsyncWorkWithProgress((p, l) => ExportMeshScene(msbFilePath, p, l), true, true);
            }
        }

        [RelayCommand]
        private void OnClearMeshScene()
        {
            if (dialogService.DisplayWarningWithConfirm("Clear mesh scene ?", "This will clear everything in the current mesh scene.\nDo you want to continue ?"))
                ClearMeshScene();
        }

        [RelayCommand]
        private void OnAddMsbNode()
        {
            var elementName = dialogService.PromptMsbElementName(Nodes, Meshes, Bones, Animations);
            if (!string.IsNullOrEmpty(elementName))
                Nodes.Add(new(copyPasteService, new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbMesh()
        {
            Meshes.Add(new(copyPasteService, new(AppSettings.Meshes.FirstOrDefault()), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbBone()
        {
            var elementName = dialogService.PromptMsbElementName(Nodes, Meshes, Bones, Animations);
            if (!string.IsNullOrEmpty(elementName))
                Bones.Add(new(copyPasteService, new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbAnimation()
        {
            var elementName = dialogService.PromptMsbElementName(Nodes, Meshes, Bones, Animations);
            if (!string.IsNullOrEmpty(elementName))
                Animations.Add(new(copyPasteService, new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnCopySelectedNodes()
        {
            copyPasteService.Copy(SelectedNodes);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedNodes))]
        private void OnPasteSelectedNodes()
        {
            var copiedNodes = copyPasteService.Paste<MsbNodeViewModel>().ToList();
            if (copiedNodes.Count == 0)
                return;

            SelectedNodes.Clear();
            foreach (var pastedNode in copiedNodes)
            {
                pastedNode.Name = GenerateName(pastedNode.Name, Nodes, Meshes, Bones, Animations);
                if (pastedNode.ParentElement != null)
                    pastedNode.HasParentElement = msbElements.Contains(pastedNode.ParentElement);
                Nodes.Add(pastedNode);
                SelectedNodes.Add(pastedNode);
            }
        }

        [RelayCommand]
        private void OnCopySelectedMeshes()
        {
            copyPasteService.Copy(SelectedMeshes);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedMeshes))]
        private void OnPasteSelectedMeshes()
        {
            var copiedMeshes = copyPasteService.Paste<MsbMeshViewModel>().ToList();
            if (copiedMeshes.Count == 0)
                return;

            SelectedMeshes.Clear();
            foreach (var pastedMesh in copiedMeshes)
            {
                if (pastedMesh.ParentElement != null)
                    pastedMesh.HasParentElement = msbElements.Contains(pastedMesh.ParentElement);
                Meshes.Add(pastedMesh);
                SelectedMeshes.Add(pastedMesh);
            }
        }

        [RelayCommand]
        private void OnCopySelectedBones()
        {
            copyPasteService.Copy(SelectedBones);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedBones))]
        private void OnPasteSelectedBones()
        {
            var copiedBones = copyPasteService.Paste<MsbBoneViewModel>().ToList();
            if (copiedBones.Count == 0)
                return;

            SelectedBones.Clear();
            foreach (var pastedBone in copiedBones)
            {
                pastedBone.Name = GenerateName(pastedBone.Name, Nodes, Meshes, Bones, Animations);
                if (pastedBone.ParentElement != null)
                    pastedBone.HasParentElement = msbElements.Contains(pastedBone.ParentElement);
                Bones.Add(pastedBone);
                SelectedBones.Add(pastedBone);
            }
        }

        [RelayCommand]
        private void OnCopySelectedAnimations()
        {
            copyPasteService.Copy(SelectedAnimations);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedAnimations))]
        private void OnPasteSelectedAnimations()
        {
            var copiedAnimations = copyPasteService.Paste<MsbAnimationViewModel>().ToList();
            if (copiedAnimations.Count == 0)
                return;

            SelectedAnimations.Clear();
            foreach (var pastedAnimation in copiedAnimations)
            {
                pastedAnimation.Name = GenerateName(pastedAnimation.Name, Nodes, Meshes, Bones, Animations);

                foreach (var msbMotion in pastedAnimation.MsbMotions)
                {
                    msbMotion.MsbElement = msbElements.FirstOrDefault((e) => msbMotion.Model.MsbElement == e.Model);
                    if (msbMotion.MsbElement != null && !msbElements.Contains(msbMotion.MsbElement))
                    {
                        msbMotion.MsbElement = null;
                    }
                }
                Animations.Add(pastedAnimation);
                SelectedAnimations.Add(pastedAnimation);
            }
        }

        private bool CanPasteSelectedNodes() => copyPasteService.CanPaste<MsbNodeViewModel>();
        private bool CanPasteSelectedMeshes() => copyPasteService.CanPaste<MsbMeshViewModel>();
        private bool CanPasteSelectedBones() => copyPasteService.CanPaste<MsbBoneViewModel>();
        private bool CanPasteSelectedAnimations() => copyPasteService.CanPaste<MsbAnimationViewModel>();

        private void CopyPasteService_ClipboardChanged(object? sender, EventArgs e)
        {
            PasteSelectedNodesCommand.NotifyCanExecuteChanged();
            PasteSelectedMeshesCommand.NotifyCanExecuteChanged();
            PasteSelectedBonesCommand.NotifyCanExecuteChanged();
            PasteSelectedAnimationsCommand.NotifyCanExecuteChanged();
        }

        private void Animations_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (MsbAnimationViewModel animation in e.NewItems)
                    {
                        activeAnimations.Add(animation);
                        animation.Activate();
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (MsbAnimationViewModel animation in e.OldItems)
                    {
                        animation.Deactivate();
                        activeAnimations.Remove(animation);
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    foreach (MsbAnimationViewModel animation in e.OldItems)
                    {
                        animation.Deactivate();
                        activeAnimations.Remove(animation);
                    }
                    foreach (MsbAnimationViewModel animation in e.NewItems)
                    {
                        activeAnimations.Add(animation);
                        animation.Activate();
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    foreach (var animation in activeAnimations)
                        animation.Deactivate();
                    activeAnimations.Clear();
                    break;
            }
        }

        partial void OnSelectedNodeChanged(MsbNodeViewModel? value)
        {
            if (isUpdatingSelection)
                return;

            if (value != null)
                MarkAsLastSelected(value);
            UpdateSelectionHighlights();
            FocusCameraOnElement(value);
        }

        partial void OnSelectedMeshChanged(MsbMeshViewModel? value)
        {
            if (isUpdatingSelection)
                return;

            if (value != null)
                MarkAsLastSelected(value);
            UpdateSelectionHighlights();
            FocusCameraOnElement(value);
        }

        private void SelectedNodes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (isUpdatingSelection)
                return;

            UpdateSelectionOrder(e, SelectedNodes);
            UpdatePrimarySelectionFromOrder();
            UpdateSelectionHighlights();
        }

        private void SelectedMeshes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (isUpdatingSelection)
                return;

            UpdateSelectionOrder(e, SelectedMeshes);
            UpdatePrimarySelectionFromOrder();
            UpdateSelectionHighlights();
        }

        private void UpdateSelectionOrder(NotifyCollectionChangedEventArgs e, IEnumerable<MsbElementViewModel> selectedItems)
        {
            var addedItems = e.NewItems?.OfType<MsbElementViewModel>() ?? [];
            var removedItems = e.OldItems?.OfType<MsbElementViewModel>() ?? [];

            if (e.Action is NotifyCollectionChangedAction.Add or NotifyCollectionChangedAction.Replace)
            {
                foreach (var item in addedItems)
                {
                    AddToSelectedItems(item);
                    MarkAsLastSelected(item);
                }
            }

            if (e.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace)
            {
                foreach (var item in removedItems)
                {
                    RemoveFromSelectedItems(item);
                    if (ReferenceEquals(item, SelectedNode))
                        SetPrimarySelection(null, SelectedMesh);
                    else if (ReferenceEquals(item, SelectedMesh))
                        SetPrimarySelection(SelectedNode, null);
                    if (!IsSelected(item))
                        selectionOrder.Remove(item);
                }
            }

            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                if (selectedItems == SelectedNodes)
                {
                    selectedElementItems.RemoveWhere(item => item is MsbNodeViewModel);
                    if (SelectedNode != null && !selectedItems.Contains(SelectedNode))
                        SetPrimarySelection(null, SelectedMesh);
                }
                else
                {
                    selectedElementItems.RemoveWhere(item => item is MsbMeshViewModel);
                    if (SelectedMesh != null && !selectedItems.Contains(SelectedMesh))
                        SetPrimarySelection(SelectedNode, null);
                }
                selectionOrder.RemoveAll(item => !IsSelected(item));
                foreach (var item in selectedItems)
                {
                    AddToSelectedItems(item);
                    if (!selectionOrder.Contains(item))
                        selectionOrder.Add(item);
                }
            }
        }

        private void UpdatePrimarySelectionFromOrder()
        {
            MsbNodeViewModel? lastSelectedNode = null;
            MsbMeshViewModel? lastSelectedMesh = null;
            for (var i = selectionOrder.Count - 1; i >= 0; i--)
            {
                var item = selectionOrder[i];
                if (lastSelectedNode == null && item is MsbNodeViewModel node && IsSelected(node))
                    lastSelectedNode = node;
                else if (lastSelectedMesh == null && item is MsbMeshViewModel mesh && IsSelected(mesh))
                    lastSelectedMesh = mesh;
                if (lastSelectedNode != null && lastSelectedMesh != null)
                    break;
            }

            SetPrimarySelection(lastSelectedNode, lastSelectedMesh);
            FocusCameraOnElement(selectionOrder.LastOrDefault(IsSelected));
        }

        private void SetPrimarySelection(MsbNodeViewModel? node, MsbMeshViewModel? mesh)
        {
            isUpdatingSelection = true;
            try
            {
                SelectedNode = node;
                SelectedMesh = mesh;
            }
            finally
            {
                isUpdatingSelection = false;
            }
        }

        private void FocusCameraOnElement(MsbElementViewModel? element)
        {
            if (element == null)
                return;

            var elementTransform = element switch
            {
                MsbNodeViewModel node => node.Element3D.Transform,
                MsbMeshViewModel meshViewModel => meshViewModel.Element3D.Transform,
                _ => null
            };
            if (elementTransform == null)
                return;

            var localFocusPoint = element is MsbMeshViewModel selectedMesh ? selectedMesh.FocusPoint : new Point3D();
            var elementPosition = elementTransform.Transform(localFocusPoint);
            var currentTarget = Camera.Position + Camera.LookDirection;
            var offset = elementPosition - currentTarget;
            Camera.Position += offset;
        }

        private void AddToSelectedItems(MsbElementViewModel item)
        {
            if (item is MsbNodeViewModel or MsbMeshViewModel)
                selectedElementItems.Add(item);
        }

        private void RemoveFromSelectedItems(MsbElementViewModel item)
        {
            selectedElementItems.Remove(item);
        }

        private void MarkAsLastSelected(MsbElementViewModel item)
        {
            selectionOrder.Remove(item);
            selectionOrder.Add(item);
        }

        private bool IsSelected(MsbElementViewModel item)
        {
            return ReferenceEquals(item, SelectedNode) || ReferenceEquals(item, SelectedMesh)
                || selectedElementItems.Contains(item);
        }

        public void SelectFromViewport(object? modelHit, bool extendSelection)
        {
            var element = FindViewModelFromHit(modelHit);
            if (element is not MsbNodeViewModel && element is not MsbMeshViewModel)
            {
                SelectFromViewport([], false);
                return;
            }

            var selection = extendSelection ? GetCurrentViewportSelection() : [];
            if (extendSelection)
            {
                if (selection.Contains(element))
                {
                    var lastSelectedInCategory = element is MsbNodeViewModel
                        ? selection.LastOrDefault(item => item is MsbNodeViewModel)
                        : selection.LastOrDefault(item => item is MsbMeshViewModel);
                    selection.Remove(element);
                    if (!ReferenceEquals(element, lastSelectedInCategory))
                        selection.Add(element);
                }
                else
                {
                    selection.Add(element);
                }
            }
            else
            {
                selection.Add(element);
            }

            ApplyViewportSelection(selection, element);
            FocusCameraOnElement(element);
        }

        public void SelectFromViewport(IEnumerable<MsbElementViewModel> elements, bool extendSelection)
        {
            var selection = extendSelection ? GetCurrentViewportSelection() : [];
            foreach (var element in elements)
            {
                if (element is MsbNodeViewModel or MsbMeshViewModel)
                {
                    selection.Remove(element);
                    selection.Add(element);
                }
            }

            ApplyViewportSelection(selection);
        }

        private void ApplyViewportSelection(IEnumerable<MsbElementViewModel> elements, MsbElementViewModel? lastInteractedElement = null)
        {
            var selection = elements
                .Where(element => element is MsbNodeViewModel or MsbMeshViewModel)
                .Distinct()
                .ToList();
            var selectedNodes = selection.OfType<MsbNodeViewModel>().ToList();
            var selectedMeshes = selection.OfType<MsbMeshViewModel>().ToList();
            var lastSelectedNode = lastInteractedElement is MsbNodeViewModel interactedNode && selectedNodes.Contains(interactedNode)
                ? interactedNode
                : selectedNodes.LastOrDefault();
            var lastSelectedMesh = lastInteractedElement is MsbMeshViewModel interactedMesh && selectedMeshes.Contains(interactedMesh)
                ? interactedMesh
                : selectedMeshes.LastOrDefault();

            isUpdatingSelection = true;
            try
            {
                SelectedNodes.Clear();
                SelectedMeshes.Clear();
                foreach (var node in selectedNodes)
                    SelectedNodes.Add(node);
                foreach (var mesh in selectedMeshes)
                    SelectedMeshes.Add(mesh);
                SelectedNode = lastSelectedNode;
                SelectedMesh = lastSelectedMesh;
                selectedElementItems.Clear();
                selectedElementItems.UnionWith(selectedNodes);
                selectedElementItems.UnionWith(selectedMeshes);
                selectionOrder.Clear();
                selectionOrder.AddRange(selection);
            }
            finally
            {
                isUpdatingSelection = false;
            }

            UpdateSelectionHighlights();
        }

        private List<MsbElementViewModel> GetCurrentViewportSelection()
        {
            return selectionOrder.Where(IsSelected).ToList();
        }

        private MsbElementViewModel? FindViewModelFromHit(object? modelHit)
        {
            if (modelHit is Element3D element3D && element3D.Tag is MsbElementViewModel viewModel)
                return viewModel;

            var sceneNode = modelHit as SceneNode;
            while (sceneNode != null)
            {
                if (sceneNode.Tag is MsbElementViewModel taggedViewModel)
                    return taggedViewModel;
                sceneNode = sceneNode.Parent;
            }

            return null;
        }

        private void UpdateSelectionHighlights()
        {
            MsbNodeViewModel? lastSelectedNode = null;
            MsbMeshViewModel? lastSelectedMesh = null;
            for (int i = selectionOrder.Count - 1; i >= 0; i--)
            {
                if (lastSelectedNode != null && lastSelectedMesh != null)
                    break;
                var item = selectionOrder[i];
                if (lastSelectedNode == null && item is MsbNodeViewModel node)
                {
                    lastSelectedNode = node;
                }
                else if (lastSelectedMesh == null && item is MsbMeshViewModel mesh)
                {
                    lastSelectedMesh = mesh;
                }
            }
            var currentSelectedItems = new HashSet<MsbElementViewModel>(selectedElementItems);
            if (SelectedNode != null)
                currentSelectedItems.Add(SelectedNode);
            if (SelectedMesh != null)
                currentSelectedItems.Add(SelectedMesh);

            foreach (var item in highlightedElementItems)
                SetSelectionState(item, currentSelectedItems.Contains(item), lastSelectedNode, lastSelectedMesh);
            foreach (var item in currentSelectedItems)
            {
                if (!highlightedElementItems.Contains(item))
                    SetSelectionState(item, true, lastSelectedNode, lastSelectedMesh);
            }

            highlightedElementItems = currentSelectedItems;
        }

        private static void SetSelectionState(MsbElementViewModel item, bool isSelected, MsbNodeViewModel? lastSelectedNode, MsbMeshViewModel? lastSelectedMesh)
        {
            if (item is MsbNodeViewModel node)
                node.SetSelectionState(isSelected, ReferenceEquals(node, lastSelectedNode));
            else if (item is MsbMeshViewModel mesh)
                mesh.SetSelectionState(isSelected, ReferenceEquals(mesh, lastSelectedMesh));
        }

        private void Nodes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (MsbNodeViewModel node in e.OldItems)
                    Meshes3D.Remove(node.Element3D);
            }
            else if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (MsbNodeViewModel node in e.NewItems)
                {
                    Meshes3D.Add(node.Element3D);
                    UpdateSelectionHighlights();
                }
            }
        }

        private void Meshes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (MsbMeshViewModel mesh in e.OldItems)
                {
                    Meshes3D.Remove(mesh.Element3D);
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (MsbMeshViewModel mesh in e.NewItems)
                {
                    Meshes3D.Add(mesh.Element3D);
                    UpdateSelectionHighlights();
                }
            }
        }

        private void MsbElements_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (MsbElementViewModel element in e.NewItems)
                {
                    activeElements.Add(element);
                    element.Activate();
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (MsbElementViewModel element in e.OldItems)
                {
                    element.Deactivate();
                    activeElements.Remove(element);
                    foreach (var item in msbElements)
                    {
                        if (ReferenceEquals(element, item.ParentElement))
                            item.HasParentElement = false;
                    }
                }

                //foreach (MsbElementViewModel msbElement in msbElements)
                //{
                //    if (e.OldItems.Contains(msbElement.ParentElement))
                //        msbElement.HasParentElement = false;
                //}
            }
            else if (e.Action == NotifyCollectionChangedAction.Replace)
            {
                foreach (MsbElementViewModel element in e.OldItems)
                {
                    element.Deactivate();
                    activeElements.Remove(element);
                }
                foreach (MsbElementViewModel element in e.NewItems)
                {
                    activeElements.Add(element);
                    element.Activate();
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                foreach (var element in activeElements)
                    element.Deactivate();
                activeElements.Clear();
            }
        }

        private string GenerateName(string prefix, params IEnumerable<IMsbNamedElement>[] collections)
        {
            string newPrefix = prefix;
            int i = newPrefix.Length - 1;
            while (i >= 0 && char.IsDigit(newPrefix[i]))
            {
                i--;
            }

            if (i < newPrefix.Length - 1)
            {
                newPrefix = newPrefix.Substring(0, i + 1);
            }
            var c = 0;
            bool shouldKeppSameName = true;
            foreach (var collection in collections)
            {
                foreach (var namedMapObject in collection)
                {
                    if (namedMapObject.Name.StartsWith(newPrefix))
                    {
                        if (namedMapObject.Name.Equals(prefix))
                            shouldKeppSameName = false;
                        var s = namedMapObject.Name.Substring(newPrefix.Length);
                        if (int.TryParse(s, out int j))
                        {
                            if (j > c) c = j;
                        }
                    }
                }
            }
            return shouldKeppSameName ? prefix : newPrefix + (c + 1);
        }

        private MsbScene GenerateMsbSceneForExport(string msbSceneName)
        {
            var msbScene = new MsbScene() { Name = msbSceneName };
            for (int i = 0; i < Nodes.Count; i++)
                msbScene.MsbNodes.Add(Nodes[i].Model);
            for (int i = 0; i < Meshes.Count; i++)
                msbScene.MsbMeshes.Add(Meshes[i].Model);
            for (int i = 0; i < Bones.Count; i++)
                msbScene.MsbBones.Add(Bones[i].Model);
            for (int i = 0; i < Animations.Count; i++)
                msbScene.MsbAnimations.Add(Animations[i].Model);
            msbScene.RootMsbElement = FindRootElement(msbScene);
            return msbScene;
        }

        private MsbElement? FindRootElement(MsbScene msbScene)
        {
            for (int i = 0; i < msbScene.MsbNodes.Count; i++)
            {
                var e = msbScene.MsbNodes[i];
                if (e.Parent == null)
                    return e;
            }
            for (int i = 0; i < msbScene.MsbMeshes.Count; i++)
            {
                var e = msbScene.MsbMeshes[i];
                if (e.Parent == null)
                    return e;
            }
            return null;
        }

        private void ImportMeshScene(string[] msbFilePaths, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Importing mesh scene ...");
            try
            {
                var newMsbScene = MsbTool.MeshSceneFromMsbs(msbFilePaths);
                msbNodesToBeAdded = newMsbScene.MsbNodes;
                msbMeshesToBeAdded = newMsbScene.MsbMeshes;
                msbBonesToBeAdded = newMsbScene.MsbBones;
                msbAnimationsToBeAdded = newMsbScene.MsbAnimations;
                progress.Report("Mesh scene successfully imported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to import mesh scene");
            }
        }

        private void ExportMeshScene(string msbFilePath, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Importing mesh scene ...");
            try
            {
                MsbTool.MeshSceneToMsb(GenerateMsbSceneForExport(Path.GetFileName(msbFilePath)), msbFilePath);
                progress.Report("Mesh scene successfully exported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to export mesh scene");
            }
        }

        private void ClearMeshScene()
        {
            Nodes.Clear();
            Meshes.Clear();
            Bones.Clear();
            Animations.Clear();
            Meshes3D.Clear();
        }

        private void UpdateCollections()
        {
            for (int i = 0; i < msbNodesToBeAdded.Count; i++)
            {
                var msbNode = msbNodesToBeAdded[i];
                Nodes.Add(new(copyPasteService, msbNode, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbNode.Name, Nodes, Meshes, Bones, Animations) });
            }
            for (int i = 0; i < msbMeshesToBeAdded.Count; i++)
                Meshes.Add(new(copyPasteService, msbMeshesToBeAdded[i], Nodes, Meshes, Bones, Animations, msbElements));
            for (int i = 0; i < msbBonesToBeAdded.Count; i++)
            {
                var msbBone = msbBonesToBeAdded[i];
                Bones.Add(new(copyPasteService, msbBone, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbBone.Name, Nodes, Meshes, Bones, Animations) });
            }
            for (int i = 0; i < msbAnimationsToBeAdded.Count; i++)
            {
                var msbAnimation = msbAnimationsToBeAdded[i];
                Animations.Add(new(copyPasteService, msbAnimation, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbAnimation.Name, Nodes, Meshes, Bones, Animations) });
            }
            msbNodesToBeAdded.Clear();
            msbMeshesToBeAdded.Clear();
            msbBonesToBeAdded.Clear();
            msbAnimationsToBeAdded.Clear();
            ResolveElementsByRef();
        }

        private void ResolveElementsByRef()
        {
            for (int i = 0; i < Nodes.Count; i++)
            {
                var node = Nodes[i];
                node.ParentElement = msbElements.FirstOrDefault((e) => node.Model.Parent == e.Model);
                node.HasParentElement = node.ParentElement != null;
            }
            for (int i = 0; i < Meshes.Count; i++)
            {
                var mesh = Meshes[i];
                mesh.ParentElement = msbElements.FirstOrDefault((e) => mesh.Model.Parent == e.Model);
                mesh.HasParentElement = mesh.ParentElement != null;
            }
            for (int i = 0; i < Bones.Count; i++)
            {
                var bone = Bones[i];
                bone.ParentElement = msbElements.FirstOrDefault((e) => bone.Model.Parent == e.Model);
                bone.HasParentElement = bone.ParentElement != null;
            }
            for (int i = 0; i < Animations.Count; i++)
            {
                var animation = Animations[i];
                for(int j = 0; j < animation.MsbMotions.Count; j++)
                {
                    var msbMotion = animation.MsbMotions[j];
                    msbMotion.MsbElement = msbElements.FirstOrDefault((e) => msbMotion.Model.MsbElement == e.Model);
                }
            }
        }
    }
}


