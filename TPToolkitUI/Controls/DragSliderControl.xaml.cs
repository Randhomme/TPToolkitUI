using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TPToolkitUI.Controls
{
    public partial class DragSliderControl : UserControl
    {
        private bool isPointerDown;
        private bool isTextBeingEdited;
        private bool isUpdatingText;
        private bool pointerStartedOverTextBox;
        private bool isDragCursorHidden;
        private double pointerStartValue;
        private Point dragAnchorPosition;
        private System.Drawing.Point dragAnchorScreenPosition;
        private double dragRemainder;

        public DragSliderControl()
        {
            InitializeComponent();
            Cursor = Cursors.Arrow;
            UpdateText();
        }

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(double),
                typeof(DragSliderControl),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue),
                IsFinite);

        public double Minimum
        {
            get => (double)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(
                nameof(Minimum),
                typeof(double),
                typeof(DragSliderControl),
                new FrameworkPropertyMetadata(double.MinValue, OnMinimumChanged, CoerceMinimum),
                IsFinite);

        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                nameof(Maximum),
                typeof(double),
                typeof(DragSliderControl),
                new FrameworkPropertyMetadata(double.MaxValue, OnMaximumChanged, CoerceMaximum),
                IsFinite);

        public double Step
        {
            get => (double)GetValue(StepProperty);
            set => SetValue(StepProperty, value);
        }

        public static readonly DependencyProperty StepProperty =
            DependencyProperty.Register(
                nameof(Step),
                typeof(double),
                typeof(DragSliderControl),
                new PropertyMetadata(1d),
                IsPositiveFinite);

        public double DragStepPixels
        {
            get => (double)GetValue(DragStepPixelsProperty);
            set => SetValue(DragStepPixelsProperty, value);
        }

        public static readonly DependencyProperty DragStepPixelsProperty =
            DependencyProperty.Register(
                nameof(DragStepPixels),
                typeof(double),
                typeof(DragSliderControl),
                new PropertyMetadata(10d),
                IsPositiveFinite);

        private static bool IsFinite(object value)
        {
            var number = (double)value;
            return !double.IsNaN(number) && !double.IsInfinity(number);
        }

        private static bool IsPositiveFinite(object value)
        {
            var number = (double)value;
            return number > 0 && !double.IsInfinity(number);
        }

        private static object CoerceValue(DependencyObject dependencyObject, object baseValue)
        {
            var control = (DragSliderControl)dependencyObject;
            return System.Math.Max(control.Minimum, System.Math.Min(control.Maximum, (double)baseValue));
        }

        private static object CoerceMinimum(DependencyObject dependencyObject, object baseValue)
        {
            var control = (DragSliderControl)dependencyObject;
            return System.Math.Min((double)baseValue, control.Maximum);
        }

        private static object CoerceMaximum(DependencyObject dependencyObject, object baseValue)
        {
            var control = (DragSliderControl)dependencyObject;
            return System.Math.Max((double)baseValue, control.Minimum);
        }

        private static void OnMinimumChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var control = (DragSliderControl)dependencyObject;
            control.CoerceValue(MaximumProperty);
            control.CoerceValue(ValueProperty);
        }

        private static void OnMaximumChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var control = (DragSliderControl)dependencyObject;
            control.CoerceValue(MinimumProperty);
            control.CoerceValue(ValueProperty);
        }

        private static void OnValueChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var control = (DragSliderControl)dependencyObject;
            if (control.ValueTextBox is not null && !control.isTextBeingEdited)
                control.UpdateText();
        }

        private void UpdateText()
        {
            isUpdatingText = true;
            ValueTextBox.Text = Value.ToString("R", CultureInfo.CurrentCulture);
            ValueTextBox.ToolTip = null;
            isUpdatingText = false;
        }

        private void ValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isUpdatingText)
                return;

            SetTextEditing(true);
            isPointerDown = false;
            dragRemainder = 0;
            if (Mouse.Captured == this)
                Mouse.Capture(null);
        }

        private void CommitText()
        {
            if (double.TryParse(ValueTextBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var value)
                && !double.IsNaN(value)
                && !double.IsInfinity(value))
            {
                Value = value;
                SetTextEditing(false);
                UpdateText();
                if (ValueTextBox.IsKeyboardFocused)
                    Focus();
            }
            else
            {
                ValueTextBox.ToolTip = "Enter a valid number.";
            }
        }

        private void SetTextEditing(bool isEditing)
        {
            isTextBeingEdited = isEditing;
            ValueTextBox.IsHitTestVisible = isEditing;
            ValueTextBox.IsTabStop = isEditing;
            Cursor = isEditing ? Cursors.Arrow : Cursors.SizeWE;
        }

        private void SetDragCursorHidden(bool isHidden)
        {
            if (isDragCursorHidden == isHidden)
                return;

            isDragCursorHidden = isHidden;
            if (isHidden)
                System.Windows.Forms.Cursor.Hide();
            else
                System.Windows.Forms.Cursor.Show();
        }

        private bool IsPointerOverTextBox(MouseEventArgs e)
        {
            var position = e.GetPosition(ValueTextBox);
            return position.X >= 0 && position.X < ValueTextBox.ActualWidth
                && position.Y >= 0 && position.Y < ValueTextBox.ActualHeight;
        }

        private void ApplySteps(double steps)
        {
            double newValue;
            try
            {
                newValue = (double)((decimal)Value + (decimal)steps * (decimal)Step);
            }
            catch (OverflowException)
            {
                newValue = Value + steps * Step;
            }

            if (!double.IsNaN(newValue) && !double.IsInfinity(newValue))
                Value = newValue;
        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            ApplySteps(-1);
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            ApplySteps(1);
        }

        private void ValueTextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            CommitText();
        }

        private void ValueTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitText();
                e.Handled = true;
            }
        }

        private void Control_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isPointerDown = false;
            dragRemainder = 0;
            if (isTextBeingEdited)
                return;

            pointerStartedOverTextBox = IsPointerOverTextBox(e);
            pointerStartValue = Value;
            isPointerDown = true;
            dragAnchorPosition = e.GetPosition(this);
            dragAnchorScreenPosition = System.Windows.Forms.Cursor.Position;
            Mouse.Capture(this, CaptureMode.SubTree);
        }

        private void Control_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (!isPointerDown)
            {
                Cursor = !isTextBeingEdited && IsPointerOverTextBox(e) ? Cursors.SizeWE : Cursors.Arrow;
                return;
            }

            if (e.LeftButton != MouseButtonState.Pressed)
                return;

            e.Handled = true;
            var currentPosition = e.GetPosition(this).X;
            var movement = currentPosition - dragAnchorPosition.X;
            if (movement != 0)
                SetDragCursorHidden(true);

            var acceleration = System.Math.Max(1, System.Math.Abs(movement) / DragStepPixels);
            dragRemainder += movement * acceleration;
            System.Windows.Forms.Cursor.Position = dragAnchorScreenPosition;

            var steps = System.Math.Truncate(dragRemainder / DragStepPixels);
            if (steps == 0)
                return;

            dragRemainder -= steps * DragStepPixels;
            ApplySteps(steps);
        }

        private void Control_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!isPointerDown)
                return;

            var activateTextBox = pointerStartedOverTextBox && Value == pointerStartValue;
            isPointerDown = false;
            dragRemainder = 0;
            if (Mouse.Captured == this)
                Mouse.Capture(null);
            SetDragCursorHidden(false);

            if (activateTextBox)
            {
                SetTextEditing(true);
                ValueTextBox.Focus();
                ValueTextBox.SelectAll();
            }
        }

        private void Control_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!isPointerDown)
                Cursor = Cursors.Arrow;
        }

        private void Control_LostMouseCapture(object sender, MouseEventArgs e)
        {
            isPointerDown = false;
            dragRemainder = 0;
            SetDragCursorHidden(false);
        }
    }
}
