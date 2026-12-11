using HelixToolkit.Wpf.SharpDX;
using System.Windows.Data;
using System.Windows.Media.Media3D;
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
            UpdateTransform();
            PropertyChanged += MsbMeshViewModel_PropertyChanged;
            Reload3DModel();
        }

        private void MsbMeshViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Name))
                Reload3DModel();
            else if (e.PropertyName == nameof(PositionX) || e.PropertyName == nameof(PositionY) || e.PropertyName == nameof(PositionZ)
                || e.PropertyName == nameof(RotationYaw) || e.PropertyName == nameof(RotationPitch) || e.PropertyName == nameof(RotationRoll)
                || e.PropertyName == nameof(PivotX) || e.PropertyName == nameof(PivotY) || e.PropertyName == nameof(PivotZ))
                UpdateTransform();
        }

        private void UpdateTransform()
        {
            const double RadiansToDegrees = 180.0 / Math.PI;
            var rotation = Model.Rotation;
            var pivot = Model.Pivot;
            var pivotX = pivot.X;
            var pivotY = pivot.Z;
            var pivotZ = -pivot.Y;
            var yawAngle = rotation.X * RadiansToDegrees;
            var pitchAngle = rotation.Y * RadiansToDegrees;
            var rollAngle = -rotation.Z * RadiansToDegrees;
            var yawAxis = new Vector3D(0, 1, 0);
            var yawRotation = new AxisAngleRotation3D(yawAxis, yawAngle);
            var yawTransform = new RotateTransform3D(yawRotation);
            var pitchAxis = yawTransform.Transform(new Vector3D(1, 0, 0));
            var pitchRotation = new AxisAngleRotation3D(pitchAxis, pitchAngle);
            var pitchTransform = new RotateTransform3D(pitchRotation);
            var rollAxis = pitchTransform.Transform(yawTransform.Transform(new Vector3D(0, 0, 1)));

            var transform = new Transform3DGroup();
            transform.Children.Add(new RotateTransform3D(yawRotation, pivotX, pivotY, pivotZ));
            transform.Children.Add(new RotateTransform3D(pitchRotation, pivotX, pivotY, pivotZ));
            transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(rollAxis, rollAngle), pivotX, pivotY, pivotZ));
            transform.Children.Add(new TranslateTransform3D(-pivotX, -pivotY, -pivotZ));
            transform.Children.Add(new TranslateTransform3D(Model.Position.X, Model.Position.Z, -Model.Position.Y));
            Element3D.Transform = transform;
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
