using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.Services;
using TPToolkitUI.Services.Implementations;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public interface IMsbNamedElement
    {
        public string Name { get; set; }
    }

    public abstract class MsbNamedElementViewModel : CustomObservableValidator, IMsbNamedElement
    {
        private readonly IEnumerable<MsbNodeViewModel> nodes;
        private readonly IEnumerable<MsbMeshViewModel> meshes;
        private readonly IEnumerable<MsbBoneViewModel> bones;
        private readonly IEnumerable<MsbAnimationViewModel> animations;

        public abstract string Name { get; set; }

        public MsbNamedElementViewModel(IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations)
        {
            this.nodes = nodes;
            this.meshes = meshes;
            this.bones = bones;
            this.animations = animations;
        }

        private bool IsNameAlreadyUsed(string name)
        {
            foreach (var item in nodes)
                if (string.Equals(name, item.Name, StringComparison.OrdinalIgnoreCase))
                    return true;
            foreach (var item in meshes)
                if (string.Equals(name, item.Name, StringComparison.OrdinalIgnoreCase))
                    return true;
            foreach (var item in bones)
                if (string.Equals(name, item.Name, StringComparison.OrdinalIgnoreCase))
                    return true;
            foreach (var item in animations)
                if (string.Equals(name, item.Name, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        public static ValidationResult ValidateName(object value, ValidationContext context)
        {
            if (context.ObjectInstance is MsbMeshViewModel) // 2 meshes can have the same name in a mesh scene
                return ValidationResult.Success;
            var instance = (MsbNamedElementViewModel)context.ObjectInstance;
            var typedValue = (string)value;
            if (string.IsNullOrEmpty(typedValue))
                return new("The name cannot be empty.");
            if (instance.IsNameAlreadyUsed(typedValue))
                return new($"The name {typedValue} is already used.");
            return ValidationResult.Success;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class MsbNamedElementViewModel<T> : MsbNamedElementViewModel where T : MsbNamedElement
    {
        public T Model { get; }

        [CustomValidation(typeof(MsbNamedElementViewModel), nameof(ValidateName))]
        public override string Name
        {
            get => Model.Name;
            set => SetAndValidateProperty(Model.Name, value, Model, (m, s) => m.Name = s);
        }

        public MsbNamedElementViewModel(T model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations) : base(nodes, meshes, bones, animations)
        {
            Model = model;
        }
    }

    public abstract partial class MsbElementViewModel : MsbNamedElementViewModel
    {
        protected readonly ICopyPasteService copyPasteService;
        private bool isActive;

        public MsbElement Model { get; }
        public CompositeObservableCollection<MsbElementViewModel> ParentCollection { get; }

        [ObservableProperty]
        public partial bool HasParentElement { get; set; }

        [ObservableProperty]
        public partial MsbElementViewModel? ParentElement { get; set; }

        [ObservableProperty]
        public partial double PivotX { get; set; }
        [ObservableProperty]
        public partial double PivotY { get; set; }
        [ObservableProperty]
        public partial double PivotZ { get; set; }
        [ObservableProperty]
        public partial double PositionX { get; set; }
        [ObservableProperty]
        public partial double PositionY { get; set; }
        [ObservableProperty]
        public partial double PositionZ { get; set; }
        [ObservableProperty]
        public partial double RotationYaw { get; set; }
        [ObservableProperty]
        public partial double RotationPitch { get; set; }
        [ObservableProperty]
        public partial double RotationRoll { get; set; }

        private static double RadiansToDegrees(float radians) => radians * 180.0 / Math.PI;

        private static float DegreesToRadians(double degrees) => (float)(degrees * Math.PI / 180.0);

        public ObservableCollection<MsbAttributeViewModel> MsbAttributes { get; } = [];
        public ObservableCollection<MsbAttributeViewModel> SelectedMsbAttributes { get; } = [];

        public MsbElementViewModel(ICopyPasteService copyPasteService, MsbElement model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(nodes, meshes, bones, animations)
        {
            this.copyPasteService = copyPasteService;
            Model = model;
            ParentCollection = parentCollection;
            PopulateMsbAttributes(model);
            MsbAttributes.CollectionChanged += MsbAttributes_CollectionChanged;
            PivotX = model.Pivot.X;
            PivotY = model.Pivot.Y;
            PivotZ = model.Pivot.Z;
            PositionX = model.Position.X;
            PositionY = model.Position.Y;
            PositionZ = model.Position.Z;
            RotationYaw = RadiansToDegrees(model.Rotation.X);
            RotationPitch = RadiansToDegrees(model.Rotation.Y);
            RotationRoll = RadiansToDegrees(-model.Rotation.Z);
        }

        [RelayCommand]
        private void OnAddMsbAttribute()
        {
            MsbAttributes.Add(new(new()));
        }

        [RelayCommand]
        private void OnCopySelectedMsbAttributes()
        {
            copyPasteService.Copy(SelectedMsbAttributes);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedMsbAttributes))]
        private void OnPasteSelectedMsbAttributes()
        {
            var copiedMsbAttributes = copyPasteService.Paste<MsbAttributeViewModel>().ToArray();
            if (copiedMsbAttributes.Length == 0)
                return;

            SelectedMsbAttributes.Clear();
            foreach (var msbAttribute in copiedMsbAttributes)
            {
                MsbAttributes.Add(msbAttribute);
                SelectedMsbAttributes.Add(msbAttribute);
            }
        }

        [RelayCommand]
        private void OnEditMsbAttributes()
        {
            IDialogService dialogService = new DialogService();
            dialogService.DisplayCollectionEditor(MsbAttributes, SelectedMsbAttributes, AddMsbAttributeCommand, CopySelectedMsbAttributesCommand, PasteSelectedMsbAttributesCommand);
        }

        internal void Activate()
        {
            if (isActive)
                return;

            copyPasteService.ClipboardChanged += CopyPasteService_ClipboardChanged;
            isActive = true;
            CopyPasteService_ClipboardChanged(this, EventArgs.Empty);
        }

        internal void Deactivate()
        {
            if (!isActive)
                return;

            copyPasteService.ClipboardChanged -= CopyPasteService_ClipboardChanged;
            isActive = false;
        }

        private bool CanPasteSelectedMsbAttributes() => copyPasteService.CanPaste<MsbAttributeViewModel>();

        private void CopyPasteService_ClipboardChanged(object? sender, EventArgs e)
        {
            PasteSelectedMsbAttributesCommand.NotifyCanExecuteChanged();
        }

        private void PopulateMsbAttributes(MsbElement model)
        {
            for(int i = 0; i < model.MsbAttributes.Count; i++)
            {
                MsbAttributes.Add(new(model.MsbAttributes[i]));
            }
        }

        private void MsbAttributes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MsbAttributeViewModel)e.NewItems[i];
                        Model.MsbAttributes.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                        Model.MsbAttributes.RemoveAt(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (MsbAttributeViewModel)e.NewItems[i];
                        Model.MsbAttributes[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = Model.MsbAttributes[e.OldStartingIndex];

                    Model.MsbAttributes.RemoveAt(e.OldStartingIndex);
                    Model.MsbAttributes.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    Model.MsbAttributes.Clear();
                    break;
            }
        }

        partial void OnHasParentElementChanged(bool value)
        {
            if (value)
            {
                var parent = ParentElement is not null && IsValidParent(ParentElement)
                    ? ParentElement
                    : ParentCollection.FirstOrDefault(IsValidParent);
                if (parent is null)
                {
                    HasParentElement = false;
                    return;
                }
                ParentElement = parent;
            }
            else
                ParentElement = null;
        }

        partial void OnParentElementChanged(MsbElementViewModel? value)
        {
            if (value is not null && !IsValidParent(value))
            {
                HasParentElement = false;
                ParentElement = null;
                return;
            }

            Model.Parent = value?.Model;
        }

        private bool IsValidParent(MsbElementViewModel parent)
        {
            var visitedParents = new HashSet<MsbElement>();
            MsbElement? parentModel = parent.Model;
            while (parentModel is not null)
            {
                if (ReferenceEquals(parentModel, Model) || !visitedParents.Add(parentModel))
                    return false;
                parentModel = parentModel.Parent;
            }
            return true;
        }

        partial void OnPivotXChanged(double value)
        {
            Model.Pivot = new((float)value, Model.Pivot.Y, Model.Pivot.Z);
        }
        partial void OnPivotYChanged(double value)
        {
            Model.Pivot = new(Model.Pivot.X, (float)value, Model.Pivot.Z);
        }
        partial void OnPivotZChanged(double value)
        {
            Model.Pivot = new(Model.Pivot.X, Model.Pivot.Y, (float)value);
        }
        partial void OnPositionXChanged(double value)
        {
            Model.Position = new((float)value, Model.Position.Y, Model.Position.Z);
        }
        partial void OnPositionYChanged(double value)
        {
            Model.Position = new(Model.Position.X, (float)value, Model.Position.Z);
        }
        partial void OnPositionZChanged(double value)
        {
            Model.Position = new(Model.Position.X, Model.Position.Y, (float)value);
        }
        partial void OnRotationYawChanged(double value)
        {
            Model.Rotation = new(DegreesToRadians(value), Model.Rotation.Y, Model.Rotation.Z);
        }
        partial void OnRotationPitchChanged(double value)
        {
            Model.Rotation = new(Model.Rotation.X, DegreesToRadians(value),  Model.Rotation.Z);
        }
        partial void OnRotationRollChanged(double value)
        {
            Model.Rotation = new(Model.Rotation.X, Model.Rotation.Y, DegreesToRadians(-value));
        }
    }


    public partial class MsbElementViewModel<T> : MsbElementViewModel where T : MsbElement
    {
        public new T Model { get; }

        [CustomValidation(typeof(MsbNamedElementViewModel), nameof(ValidateName))]
        public override string Name
        {
            get => Model.Name;
            set => SetAndValidateProperty(Model.Name, value, Model, (m, s) => m.Name = s);
        }

        public MsbElementViewModel(ICopyPasteService copyPasteService, T model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(copyPasteService, model, nodes, meshes, bones, animations, parentCollection)
        {
            Model = model;
        }
    }
}
