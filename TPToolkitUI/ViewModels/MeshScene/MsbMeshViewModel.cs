using HelixToolkit.Wpf.SharpDX;
using System.Windows.Data;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.Tools;
using TPToolkitUI.Services.Implementations;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public class MsbMeshViewModel : MsbElementViewModel<MsbMesh>
    {
        public IList<string> Meshes { get => AppSettings.Meshes; }

        public GroupElement3D Element3D { get; }

        public MsbMeshViewModel(MsbMesh model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(model, nodes, meshes, bones, animations, parentCollection)
        {
            Element3D = new GroupModel3D() { ItemsSource = new ObservableElement3DCollection() };
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(Name))
                    Reload3DModel();
            };
            Reload3DModel();
        }

        public void RefreshAvailableMeshes()
        {
            var name = Model.Name;
            CollectionViewSource.GetDefaultView(Meshes).Refresh();
            Name = Meshes.FirstOrDefault((m) => m.Equals(name)) ?? Meshes.FirstOrDefault();
        }

        private void Reload3DModel()
        {
            try
            {
                if (Element3D.ItemsSource != null)
                {
                    Element3D.ItemsSource.Clear();
                    var mdbMesh = MsbTool.LoadMdbMeshFromMsbMesh(Model);
                    var meshGeometryModel3Ds = MdbMeshConverter.ConvertMdbMesh(mdbMesh);
                    foreach (var model3D in meshGeometryModel3Ds)
                    {
                        Element3D.ItemsSource.Add(model3D);
                    }
                }

            }
            catch (Exception ex)
            {
                new DialogService().DisplayWarning("Mesh 3D model", $"{ex.Message}");
            }
        }
    }
}
