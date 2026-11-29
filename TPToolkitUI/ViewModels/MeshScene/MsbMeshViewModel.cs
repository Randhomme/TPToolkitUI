using System.Windows.Data;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public class MsbMeshViewModel : MsbElementViewModel<MsbMesh>
    {
        public IList<string> Meshes { get => AppSettings.Meshes; }

        public MsbMeshViewModel(MsbMesh model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(model, nodes, meshes, bones, animations, parentCollection)
        {
        }

        public void RefreshAvailableMeshes()
        {
            var name = Model.Name;
            CollectionViewSource.GetDefaultView(Meshes).Refresh();
            Name = Meshes.FirstOrDefault((m) => m.Equals(name)) ?? Meshes.FirstOrDefault();
        }
    }
}
