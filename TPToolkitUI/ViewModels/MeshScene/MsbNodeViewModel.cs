using HelixToolkit;
using HelixToolkit.Maths;
using HelixToolkit.SharpDX;
using HelixToolkit.Wpf.SharpDX;
using System.Numerics;
using AxisAngleRotation3D = System.Windows.Media.Media3D.AxisAngleRotation3D;
using RotateTransform3D = System.Windows.Media.Media3D.RotateTransform3D;
using Transform3DGroup = System.Windows.Media.Media3D.Transform3DGroup;
using TranslateTransform3D = System.Windows.Media.Media3D.TranslateTransform3D;
using Vector3D = System.Windows.Media.Media3D.Vector3D;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public class MsbNodeViewModel : MsbElementViewModel<MsbNode>
    {
        private const float NodeCubeSize = 0.25f;
        private readonly HashSet<MsbElementViewModel> observedParents = [];

        public GroupElement3D Element3D { get; }

        public MsbNodeViewModel(MsbNode model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(model, nodes, meshes, bones, animations, parentCollection)
        {
            var outline = new LineGeometryModel3D
            {
                Geometry = CreateCubeOutlineGeometry(),
                Color = System.Windows.Media.Colors.Orange,
                Thickness = 2,
                FixedSize = true
            };
            var diagonals = new LineGeometryModel3D
            {
                Geometry = CreateDiagonalGeometry(),
                Color = System.Windows.Media.Colors.White,
                Thickness = 2,
                FixedSize = true
            };
            var forward = new LineGeometryModel3D
            {
                Geometry = CreateForwardGeometry(),
                Color = System.Windows.Media.Colors.Cyan,
                Thickness = 3,
                FixedSize = true
            };
            Element3D = new GroupModel3D { ItemsSource = new ObservableElement3DCollection { outline, diagonals, forward } };
            PropertyChanged += MsbNodeViewModel_PropertyChanged;
            UpdateObservedParents();
            UpdateTransform();
        }

        private void MsbNodeViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (IsTransformProperty(e.PropertyName))
                UpdateTransform();
            else if (e.PropertyName == nameof(ParentElement))
            {
                UpdateObservedParents();
                UpdateTransform();
            }
        }

        private void ParentViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (IsTransformProperty(e.PropertyName) || e.PropertyName == nameof(ParentElement))
            {
                if (e.PropertyName == nameof(ParentElement))
                    UpdateObservedParents();
                UpdateTransform();
            }
        }

        private static bool IsTransformProperty(string? propertyName)
        {
            return propertyName == nameof(PositionX) || propertyName == nameof(PositionY) || propertyName == nameof(PositionZ)
                || propertyName == nameof(RotationYaw) || propertyName == nameof(RotationPitch) || propertyName == nameof(RotationRoll)
                || propertyName == nameof(PivotX) || propertyName == nameof(PivotY) || propertyName == nameof(PivotZ);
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

        private static LineGeometry3D CreateCubeOutlineGeometry()
        {
            var lineBuilder = new LineBuilder();
            lineBuilder.AddBox(new Vector3(0, 0, 0), NodeCubeSize, NodeCubeSize, NodeCubeSize);
            return lineBuilder.ToLineGeometry3D();
        }

        private static LineGeometry3D CreateDiagonalGeometry()
        {
            var halfSize = NodeCubeSize / 2;
            var lineBuilder = new LineBuilder();
            lineBuilder.AddLine(new Vector3(-halfSize, -halfSize, -halfSize), new Vector3(halfSize, halfSize, halfSize));
            lineBuilder.AddLine(new Vector3(-halfSize, -halfSize, halfSize), new Vector3(halfSize, halfSize, -halfSize));
            lineBuilder.AddLine(new Vector3(-halfSize, halfSize, -halfSize), new Vector3(halfSize, -halfSize, halfSize));
            lineBuilder.AddLine(new Vector3(-halfSize, halfSize, halfSize), new Vector3(halfSize, -halfSize, -halfSize));
            return lineBuilder.ToLineGeometry3D();
        }

        private static LineGeometry3D CreateForwardGeometry()
        {
            var halfSize = NodeCubeSize / 2;
            var tipZ = halfSize * 0.95f;
            var arrowBaseZ = -halfSize * 0.0f;
            var arrowHalfWidth = halfSize * 0.7f;
            var lineBuilder = new LineBuilder();
            lineBuilder.AddLine(new Vector3(0, -tipZ, 0), new Vector3(0, tipZ, 0));
            lineBuilder.AddLine(new Vector3(0, tipZ, 0), new Vector3(-arrowHalfWidth, arrowBaseZ, 0));
            lineBuilder.AddLine(new Vector3(0, tipZ, 0), new Vector3(arrowHalfWidth, arrowBaseZ, 0));
            return lineBuilder.ToLineGeometry3D();
        }
    }
}
