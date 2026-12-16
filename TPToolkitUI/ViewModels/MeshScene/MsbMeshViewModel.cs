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
        private readonly HashSet<MsbElementViewModel> observedParents = [];
        private bool isSelected;
        private bool isLastSelected;

        public IList<string> Meshes { get => AppSettings.Meshes; }

        public GroupElement3D Element3D { get; }

        public MsbMeshViewModel(MsbMesh model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(model, nodes, meshes, bones, animations, parentCollection)
        {
            Element3D = new GroupModel3D
            {
                ItemsSource = new ObservableElement3DCollection(),
                Tag = this
            };
            Element3D.SceneNode.Tag = this;
            PropertyChanged += MsbMeshViewModel_PropertyChanged;
            UpdateObservedParents();
            UpdateTransform();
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
            else if (e.PropertyName == nameof(ParentElement))
            {
                UpdateObservedParents();
                UpdateTransform();
            }
        }

        private void ParentViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PositionX) || e.PropertyName == nameof(PositionY) || e.PropertyName == nameof(PositionZ)
                || e.PropertyName == nameof(RotationYaw) || e.PropertyName == nameof(RotationPitch) || e.PropertyName == nameof(RotationRoll)
                || e.PropertyName == nameof(PivotX) || e.PropertyName == nameof(PivotY) || e.PropertyName == nameof(PivotZ)
                || e.PropertyName == nameof(ParentElement))
            {
                if (e.PropertyName == nameof(ParentElement))
                    UpdateObservedParents();
                UpdateTransform();
            }
        }

        private void UpdateObservedParents()
        {
            foreach (var parent in observedParents)
                parent.PropertyChanged -= ParentViewModel_PropertyChanged;
            observedParents.Clear();

            var visitedParents = new HashSet<MsbElement>();
            var parentModel = Model.Parent;
            while (parentModel != null && visitedParents.Add(parentModel))
            {
                var parentViewModel = ParentCollection.FirstOrDefault(element => ReferenceEquals(element.Model, parentModel));
                if (parentViewModel != null && !ReferenceEquals(parentViewModel, this) && observedParents.Add(parentViewModel))
                    parentViewModel.PropertyChanged += ParentViewModel_PropertyChanged;
                parentModel = parentModel.Parent;
            }
        }

        private void UpdateTransform()
        {
            var transform = new Transform3DGroup();
            AddElementTransform(transform, Model, []);
            Element3D.Transform = transform;
        }

        public void SetSelectionState(bool isSelected, bool isLastSelected)
        {
            this.isSelected = isSelected;
            this.isLastSelected = isLastSelected;
            UpdateSelectionHighlight();
        }

        private void UpdateSelectionHighlight()
        {
            if (Element3D.ItemsSource == null)
                return;

            foreach (var meshModel in Element3D.ItemsSource.OfType<MeshGeometryModel3D>())
            {
                meshModel.RenderWireframe = isSelected;
                if (isSelected)
                    meshModel.WireframeColor = isLastSelected ? System.Windows.Media.Colors.Orange : System.Windows.Media.Colors.OrangeRed;
            }
        }

        private static void AddElementTransform(Transform3DGroup transform, MsbElement element, HashSet<MsbElement> visitedElements)
        {
            if (!visitedElements.Add(element))
                return;

            const double RadiansToDegrees = 180.0 / Math.PI;
            var rotation = element.Rotation;
            var pivot = element.Pivot;
            var pivotX = pivot.X;
            var pivotY = pivot.Y;
            var pivotZ = pivot.Z;
            var yawAngle = rotation.X * RadiansToDegrees;
            var pitchAngle = rotation.Y * RadiansToDegrees;
            var rollAngle = rotation.Z * RadiansToDegrees;
            var yawRotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), yawAngle);
            var yawTransform = new RotateTransform3D(yawRotation);
            var pitchAxis = yawTransform.Transform(new Vector3D(1, 0, 0));
            var pitchRotation = new AxisAngleRotation3D(pitchAxis, pitchAngle);
            var pitchTransform = new RotateTransform3D(pitchRotation);
            var rollAxis = pitchTransform.Transform(yawTransform.Transform(new Vector3D(0, 1, 0)));

            transform.Children.Add(new RotateTransform3D(yawRotation, pivotX, pivotY, pivotZ));
            transform.Children.Add(new RotateTransform3D(pitchRotation, pivotX, pivotY, pivotZ));
            transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(rollAxis, rollAngle), pivotX, pivotY, pivotZ));
            transform.Children.Add(new TranslateTransform3D(-pivotX, -pivotY, -pivotZ));
            transform.Children.Add(new TranslateTransform3D(element.Position.X, element.Position.Y, element.Position.Z));

            if (element.Parent != null)
                AddElementTransform(transform, element.Parent, visitedElements);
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
                        model3D.Tag = this;
                        model3D.SceneNode.Tag = this;
                        Element3D.ItemsSource.Add(model3D);
                    }
                    UpdateSelectionHighlight();
                }
            }
            catch (Exception ex)
            {
                new DialogService().DisplayWarning("Mesh 3D model", $"{ex.Message}");
            }
        }
    }
}
