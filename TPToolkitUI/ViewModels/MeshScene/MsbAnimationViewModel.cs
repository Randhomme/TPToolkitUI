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
            MsbMotions.CollectionChanged += MsbMotions_CollectionChanged;
        }

        [RelayCommand]
        private void OnAddMsbMotion()
        {
            MsbMotions.Add(new(copyPasteService, new(), availableElements));
        }

        [RelayCommand]
        private void OnEditMsbMotions()
        {
            IDialogService dialogService = new DialogService();
            dialogService.DisplayCollectionEditor(MsbMotions, AddMsbMotionCommand);
        }

        private void PopulateMsbMotions(MsbAnimation model)
        {
            for (int i = 0; i < model.MsbMotions.Count; i++)
            {
                MsbMotions.Add(new(copyPasteService, model.MsbMotions[i], availableElements));
            }
        }

        private void MsbMotions_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MsbMotionViewModel)e.NewItems[i];
                        Model.MsbMotions.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                        Model.MsbMotions.RemoveAt(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (MsbMotionViewModel)e.NewItems[i];
                        Model.MsbMotions[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = Model.MsbMotions[e.OldStartingIndex];

                    Model.MsbMotions.RemoveAt(e.OldStartingIndex);
                    Model.MsbMotions.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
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
