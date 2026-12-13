using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelixToolkit.SharpDX;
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
    public partial class MeshSceneViewModel : ObservableObject
    {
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

        [ObservableProperty]
        public partial MsbNodeViewModel? SelectedNode { get; set; }
        [ObservableProperty]
        public partial MsbMeshViewModel? SelectedMesh { get; set; }
        [ObservableProperty]
        public partial MsbBoneViewModel? SelectedBone { get; set; }
        [ObservableProperty]
        public partial MsbAnimationViewModel? SelectedAnimation { get; set; }

        public EffectsManager EffectsManager { get; }
        public HelixToolkit.Wpf.SharpDX.PerspectiveCamera Camera { get; }
        public ObservableElement3DCollection Meshes3D { get; } = new();

        public MeshSceneViewModel(IDialogService dialogService, AppSettings settings)
        {
            this.dialogService = dialogService;
            this.settings = settings;
            msbElements = new(Nodes, Meshes, Bones);
            msbElements.CollectionChanged += MsbElements_CollectionChanged;
            Nodes.CollectionChanged += Nodes_CollectionChanged;
            Meshes.CollectionChanged += Meshes_CollectionChanged;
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
                Nodes.Add(new(new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbMesh()
        {
            Meshes.Add(new(new(AppSettings.Meshes.FirstOrDefault()), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbBone()
        {
            var elementName = dialogService.PromptMsbElementName(Nodes, Meshes, Bones, Animations);
            if (!string.IsNullOrEmpty(elementName))
                Bones.Add(new(new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
        }

        [RelayCommand]
        private void OnAddMsbAnimation()
        {
            var elementName = dialogService.PromptMsbElementName(Nodes, Meshes, Bones, Animations);
            if (!string.IsNullOrEmpty(elementName))
                Animations.Add(new(new(elementName), Nodes, Meshes, Bones, Animations, msbElements));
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
                    Meshes3D.Add(node.Element3D);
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
                }
            }
        }

        private void MsbElements_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (MsbElementViewModel msbElement in msbElements)
                {
                    if (e.OldItems.Contains(msbElement.ParentElement))
                        msbElement.HasParentElement = false;
                }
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
                Nodes.Add(new(msbNode, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbNode.Name, Nodes, Meshes, Bones, Animations) });
            }
            for (int i = 0; i < msbMeshesToBeAdded.Count; i++)
                Meshes.Add(new(msbMeshesToBeAdded[i], Nodes, Meshes, Bones, Animations, msbElements));
            for (int i = 0; i < msbBonesToBeAdded.Count; i++)
            {
                var msbBone = msbBonesToBeAdded[i];
                Bones.Add(new(msbBone, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbBone.Name, Nodes, Meshes, Bones, Animations) });
            }
            for (int i = 0; i < msbAnimationsToBeAdded.Count; i++)
            {
                var msbAnimation = msbAnimationsToBeAdded[i];
                Animations.Add(new(msbAnimation, Nodes, Meshes, Bones, Animations, msbElements) { Name = GenerateName(msbAnimation.Name, Nodes, Meshes, Bones, Animations) });
            }
            msbNodesToBeAdded.Clear();
            msbMeshesToBeAdded.Clear();
            msbBonesToBeAdded.Clear();
            msbAnimationsToBeAdded.Clear();
            ResolveElements();
        }

        private void ResolveElements()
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
