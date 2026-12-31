using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.CustomAttributes;
using TPToolkitUI.Services;
using TPToolkitUI.Services.Implementations;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public partial class MsbAnimationViewModel : MsbNamedElementViewModel<MsbAnimation>, ICopyable<MsbAnimationViewModel>
    {
        private readonly ICopyPasteService copyPasteService;
        private readonly IEnumerable<MsbNodeViewModel> nodes;
        private readonly IEnumerable<MsbMeshViewModel> meshes;
        private readonly IEnumerable<MsbBoneViewModel> bones;
        private readonly IEnumerable<MsbAnimationViewModel> animations;
        private readonly CompositeObservableCollection<MsbElementViewModel> availableElements;
        private readonly HashSet<MsbMotionViewModel> motions = [];
        private bool isActive;

        public ObservableCollection<MsbMotionViewModel> SelectedMsbMotions { get; } = [];

        [Float]
        public string Duration
        {
            get => Model.Duration.ToString("F6");
            set => SetAndValidateProperty(Model.Duration.ToString(), value, Model, (m, s) => m.Duration = float.Parse(s));
        }

        public ObservableCollection<MsbMotionViewModel> MsbMotions { get; } = [];

        public MsbAnimationViewModel(ICopyPasteService copyPasteService, MsbAnimation model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> availableElements) : base(model, nodes, meshes, bones, animations)
        {
            this.copyPasteService = copyPasteService;
            this.nodes = nodes;
            this.meshes = meshes;
            this.bones = bones;
            this.animations = animations;
            this.availableElements = availableElements;
            PopulateMsbMotions(model);
            motions.UnionWith(MsbMotions);
            MsbMotions.CollectionChanged += MsbMotions_CollectionChanged;
        }

        [RelayCommand]
        private void OnAddMsbMotion()
        {
            MsbMotions.Add(new(copyPasteService, new(), availableElements));
        }

        [RelayCommand]
        private void OnCopySelectedMsbMotions()
        {
            copyPasteService.Copy(SelectedMsbMotions);
        }

        [RelayCommand]
        private void OnPasteSelectedMsbMotion()
        {
            var copiedMsbMotions = copyPasteService.Paste<MsbMotionViewModel>().ToArray();
            if (copiedMsbMotions.Length == 0)
                return;

            SelectedMsbMotions.Clear();
            foreach (var msbMotion in copiedMsbMotions)
            {
                MsbMotions.Add(msbMotion);
                SelectedMsbMotions.Add(msbMotion);
            }
        }

        [RelayCommand]
        private void OnEditMsbMotions()
        {
            IDialogService dialogService = new DialogService();
            dialogService.DisplayCollectionEditor(MsbMotions, SelectedMsbMotions, AddMsbMotionCommand, CopySelectedMsbMotionsCommand, PasteSelectedMsbMotionCommand);
        }

        private void PopulateMsbMotions(MsbAnimation model)
        {
            for (int i = 0; i < model.MsbMotions.Count; i++)
            {
                MsbMotions.Add(new(copyPasteService, model.MsbMotions[i], availableElements));
            }
        }

        internal void Activate()
        {
            if (isActive)
                return;

            isActive = true;
            foreach (var motion in motions)
                motion.Activate();
        }

        internal void Deactivate()
        {
            if (!isActive)
                return;

            isActive = false;
            foreach (var motion in motions)
                motion.Deactivate();
        }

        private void MsbMotions_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MsbMotionViewModel)e.NewItems[i];
                        motions.Add(newItem);
                        if (isActive)
                            newItem.Activate();
                        Model.MsbMotions.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                    {
                        var oldItem = (MsbMotionViewModel)e.OldItems[i];
                        oldItem.Deactivate();
                        motions.Remove(oldItem);
                        Model.MsbMotions.RemoveAt(e.OldStartingIndex);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var oldItem = (MsbMotionViewModel)e.OldItems[i];
                        oldItem.Deactivate();
                        motions.Remove(oldItem);

                        var item = (MsbMotionViewModel)e.NewItems[i];
                        motions.Add(item);
                        if (isActive)
                            item.Activate();
                        Model.MsbMotions[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = Model.MsbMotions[e.OldStartingIndex];

                    Model.MsbMotions.RemoveAt(e.OldStartingIndex);
                    Model.MsbMotions.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    foreach (var motion in motions)
                        motion.Deactivate();
                    motions.Clear();
                    Model.MsbMotions.Clear();
                    break;
            }
        }

        public MsbAnimationViewModel Copy()
        {
            var model = new MsbAnimation(Name)
            {
                Duration = float.Parse(this.Duration),
            };
            foreach (var msbMotion in Model.MsbMotions)
            {
                var copiedMsbMotion = new MsbMotion() { MsbElement = msbMotion.MsbElement };
                foreach (var msbKeyframe in msbMotion.MsbChannel1)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel1.Add(copiedMsbKeyframe);
                }
                foreach (var msbKeyframe in msbMotion.MsbChannel2)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel2.Add(copiedMsbKeyframe);
                }
                foreach (var msbKeyframe in msbMotion.MsbChannel3)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel3.Add(copiedMsbKeyframe);
                }
                foreach (var msbKeyframe in msbMotion.MsbChannel4)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel4.Add(copiedMsbKeyframe);
                }
                foreach (var msbKeyframe in msbMotion.MsbChannel5)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel5.Add(copiedMsbKeyframe);
                }
                foreach (var msbKeyframe in msbMotion.MsbChannel6)
                {
                    var copiedMsbKeyframe = new MsbKeyframe()
                    {
                        Bias = msbKeyframe.Bias,
                        Continuity = msbKeyframe.Continuity,
                        IncomingTangent = msbKeyframe.IncomingTangent,
                        OutgoingTangent = msbKeyframe.OutgoingTangent,
                        Smoothing = msbKeyframe.Smoothing,
                        Tension = msbKeyframe.Tension,
                        Time = msbKeyframe.Time,
                        Value = msbKeyframe.Value,
                    };
                    copiedMsbMotion.MsbChannel6.Add(copiedMsbKeyframe);
                }
                model.MsbMotions.Add(copiedMsbMotion);
            }
            var copy = new MsbAnimationViewModel(copyPasteService, model, nodes, meshes, bones, animations, availableElements);
            return copy;
        }
    }
}
