using HelixToolkit.SharpDX;
using HelixToolkit.Wpf.SharpDX;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using TPToolkitUI.ViewModels;
using TPToolkitUI.ViewModels.MeshScene;

namespace TPToolkitUI.Views
{
    /// <summary>
    /// Interaction logic for MeshSceneView.xaml
    /// </summary>
    public partial class MeshSceneView : UserControl
    {
        public MeshSceneView()
        {
            InitializeComponent();
        }

        private Point selectionStart;
        private bool isSelecting;
        private bool isMarqueeSelection;

        private void ViewportHost_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is not MeshSceneViewModel)
                return;

            selectionStart = e.GetPosition(Viewport3D);
            isSelecting = true;
            isMarqueeSelection = false;
            SelectionRectangle.Visibility = Visibility.Collapsed;
            Mouse.Capture(Viewport3D, CaptureMode.Element);
            e.Handled = true;
        }

        private void ViewportHost_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (!isSelecting || e.LeftButton != MouseButtonState.Pressed)
                return;

            var currentPosition = e.GetPosition(Viewport3D);
            if (!isMarqueeSelection
                && (Math.Abs(currentPosition.X - selectionStart.X) >= SystemParameters.MinimumHorizontalDragDistance
                    || Math.Abs(currentPosition.Y - selectionStart.Y) >= SystemParameters.MinimumVerticalDragDistance))
                isMarqueeSelection = true;

            if (isMarqueeSelection)
            {
                UpdateSelectionRectangle(currentPosition);
                e.Handled = true;
            }
        }

        private void ViewportHost_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!isSelecting)
                return;

            var endPosition = e.GetPosition(Viewport3D);
            isSelecting = false;
            Mouse.Capture(null);
            SelectionRectangle.Visibility = Visibility.Collapsed;
            e.Handled = true;

            if (DataContext is not MeshSceneViewModel viewModel)
                return;

            var extendSelection = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
            if (isMarqueeSelection)
            {
                var selectedElements = FindElementsInRectangle(CreateSelectionBounds(endPosition));
                viewModel.SelectFromViewport(selectedElements, selectedElements.Count > 0 && extendSelection);
                return;
            }

            var hit = ViewportExtensions.FindHits(Viewport3D, endPosition)
                .OrderBy(result => result.Distance)
                .FirstOrDefault();
            viewModel.SelectFromViewport(hit?.ModelHit, extendSelection);
        }

        private void UpdateSelectionRectangle(Point currentPosition)
        {
            var bounds = CreateSelectionBounds(currentPosition);
            Canvas.SetLeft(SelectionRectangle, bounds.Left);
            Canvas.SetTop(SelectionRectangle, bounds.Top);
            SelectionRectangle.Width = bounds.Width;
            SelectionRectangle.Height = bounds.Height;
            SelectionRectangle.Visibility = Visibility.Visible;
        }

        private Rect CreateSelectionBounds(Point position)
        {
            return new Rect(selectionStart, position);
        }

        private List<MsbElementViewModel> FindElementsInRectangle(Rect selectionBounds)
        {
            if (DataContext is not MeshSceneViewModel viewModel)
                return [];

            var selectedElements = new List<MsbElementViewModel>();
            selectedElements.AddRange(viewModel.Nodes.Where(node => GroupIntersectsSelection(node.Element3D, selectionBounds, node.Element3D.Transform)));
            selectedElements.AddRange(viewModel.Meshes.Where(mesh => GroupIntersectsSelection(mesh.Element3D, selectionBounds)));
            return selectedElements;
        }

        private bool GroupIntersectsSelection(GroupElement3D group, Rect selectionBounds,
            System.Windows.Media.Media3D.Transform3D? groupTransform = null)
        {
            return group.ItemsSource?.OfType<MeshGeometryModel3D>()
                .Any(mesh => GeometryIntersectsSelection(mesh, selectionBounds, groupTransform)) == true;
        }

        private bool GeometryIntersectsSelection(MeshGeometryModel3D mesh, Rect selectionBounds,
            System.Windows.Media.Media3D.Transform3D? groupTransform)
        {
            if (mesh.Geometry is not MeshGeometry3D geometry
                || geometry.Positions == null
                || geometry.TriangleIndices == null
                || geometry.Positions.Count == 0
                || geometry.TriangleIndices.Count < 3)
                return false;

            var viewportBounds = Viewport3D.ViewportRectangle;
            if (viewportBounds.IsEmpty || viewportBounds.Width <= 0 || viewportBounds.Height <= 0)
                return false;

            var scaleX = Viewport3D.ActualWidth / viewportBounds.Width;
            var scaleY = Viewport3D.ActualHeight / viewportBounds.Height;
            var worldTransform = mesh.SceneNode.TotalModelMatrix;
            var projectedPositions = new Point[geometry.Positions.Count];
            var validPositions = new bool[geometry.Positions.Count];
            for (var i = 0; i < geometry.Positions.Count; i++)
            {
                var localPosition = geometry.Positions[i];
                System.Windows.Media.Media3D.Point3D worldPosition;
                if (groupTransform != null)
                {
                    var childPosition = mesh.Transform.Transform(new System.Windows.Media.Media3D.Point3D(
                        localPosition.X, localPosition.Y, localPosition.Z));
                    worldPosition = groupTransform.Transform(childPosition);
                }
                else
                {
                    var transformedPosition = System.Numerics.Vector3.Transform(localPosition, worldTransform);
                    worldPosition = new System.Windows.Media.Media3D.Point3D(
                        transformedPosition.X, transformedPosition.Y, transformedPosition.Z);
                }

                var projectedPosition = ViewportExtensions.Project(Viewport3D, worldPosition);
                var x = (projectedPosition.X - viewportBounds.X) * scaleX;
                var y = (projectedPosition.Y - viewportBounds.Y) * scaleY;
                if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y))
                    continue;

                projectedPositions[i] = new Point(x, y);
                validPositions[i] = true;
            }

            for (var i = 0; i + 2 < geometry.TriangleIndices.Count; i += 3)
            {
                var first = geometry.TriangleIndices[i];
                var second = geometry.TriangleIndices[i + 1];
                var third = geometry.TriangleIndices[i + 2];
                if (first < 0 || second < 0 || third < 0
                    || first >= projectedPositions.Length || second >= projectedPositions.Length || third >= projectedPositions.Length
                    || !validPositions[first] || !validPositions[second] || !validPositions[third])
                    continue;

                if (TriangleIntersectsRectangle(projectedPositions[first], projectedPositions[second], projectedPositions[third], selectionBounds))
                    return true;
            }

            return false;
        }

        private static bool TriangleIntersectsRectangle(Point first, Point second, Point third, Rect rectangle)
        {
            if (rectangle.Contains(first) || rectangle.Contains(second) || rectangle.Contains(third))
                return true;

            var topLeft = rectangle.TopLeft;
            var topRight = rectangle.TopRight;
            var bottomRight = rectangle.BottomRight;
            var bottomLeft = rectangle.BottomLeft;
            if (PointInTriangle(topLeft, first, second, third)
                || PointInTriangle(topRight, first, second, third)
                || PointInTriangle(bottomRight, first, second, third)
                || PointInTriangle(bottomLeft, first, second, third))
                return true;

            return SegmentsIntersect(first, second, topLeft, topRight)
                || SegmentsIntersect(first, second, topRight, bottomRight)
                || SegmentsIntersect(first, second, bottomRight, bottomLeft)
                || SegmentsIntersect(first, second, bottomLeft, topLeft)
                || SegmentsIntersect(second, third, topLeft, topRight)
                || SegmentsIntersect(second, third, topRight, bottomRight)
                || SegmentsIntersect(second, third, bottomRight, bottomLeft)
                || SegmentsIntersect(second, third, bottomLeft, topLeft)
                || SegmentsIntersect(third, first, topLeft, topRight)
                || SegmentsIntersect(third, first, topRight, bottomRight)
                || SegmentsIntersect(third, first, bottomRight, bottomLeft)
                || SegmentsIntersect(third, first, bottomLeft, topLeft);
        }

        private static bool PointInTriangle(Point point, Point first, Point second, Point third)
        {
            var firstSide = Cross(second - first, point - first);
            var secondSide = Cross(third - second, point - second);
            var thirdSide = Cross(first - third, point - third);
            return (firstSide >= 0 && secondSide >= 0 && thirdSide >= 0)
                || (firstSide <= 0 && secondSide <= 0 && thirdSide <= 0);
        }

        private static bool SegmentsIntersect(Point firstStart, Point firstEnd, Point secondStart, Point secondEnd)
        {
            var firstDirection = firstEnd - firstStart;
            var secondDirection = secondEnd - secondStart;
            var denominator = Cross(firstDirection, secondDirection);
            if (Math.Abs(denominator) < 1e-10)
                return false;

            var difference = secondStart - firstStart;
            var firstPosition = Cross(difference, secondDirection) / denominator;
            var secondPosition = Cross(difference, firstDirection) / denominator;
            return firstPosition >= 0 && firstPosition <= 1 && secondPosition >= 0 && secondPosition <= 1;
        }

        private static double Cross(Vector first, Vector second)
        {
            return first.X * second.Y - first.Y * second.X;
        }
    }
}
