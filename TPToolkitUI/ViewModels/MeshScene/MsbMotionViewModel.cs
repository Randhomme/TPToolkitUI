using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public partial class MsbMotionViewModel : CustomObservableValidator, ICopyable<MsbMotionViewModel>
    {
        private readonly ICopyPasteService copyPasteService;
        private bool isActive;

        public MsbMotion Model { get; }

        [ObservableProperty]
        public partial MsbElementViewModel? MsbElement { get; set; }

        public ObservableCollection<MsbKeyframeViewModel> Channel1 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> Channel2 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> Channel3 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> Channel4 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> Channel5 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> Channel6 { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel1Keyframes { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel2Keyframes { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel3Keyframes { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel4Keyframes { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel5Keyframes { get; } = [];
        public ObservableCollection<MsbKeyframeViewModel> SelectedChannel6Keyframes { get; } = [];

        public CompositeObservableCollection<MsbElementViewModel> AvailableElements { get; }

        public MsbMotionViewModel(ICopyPasteService copyPasteService, MsbMotion model, CompositeObservableCollection<MsbElementViewModel> availableElements)
        {
            this.copyPasteService = copyPasteService;
            Model = model;
            AvailableElements = availableElements;
            PopulateChannels(model);
            Channel1.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel1);
            Channel2.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel2);
            Channel3.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel3);
            Channel4.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel4);
            Channel5.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel5);
            Channel6.CollectionChanged += (s, e) => Keyframes_CollectionChanged(e, model.MsbChannel6);
        }

        [RelayCommand]
        private void OnAddChannel1Keyframe()
        {
            Channel1.Add(new(new()));
        }

        [RelayCommand]
        private void OnAddChannel2Keyframe()
        {
            Channel2.Add(new(new()));
        }

        [RelayCommand]
        private void OnAddChannel3Keyframe()
        {
            Channel3.Add(new(new()));
        }

        [RelayCommand]
        private void OnAddChannel4Keyframe()
        {
            Channel4.Add(new(new()));
        }

        [RelayCommand]
        private void OnAddChannel5Keyframe()
        {
            Channel5.Add(new(new()));
        }

        [RelayCommand]
        private void OnAddChannel6Keyframe()
        {
            Channel6.Add(new(new()));
        }

        [RelayCommand]
        private void OnCopyChannel1SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel1Keyframes);
        }
        [RelayCommand]
        private void OnCopyChannel2SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel2Keyframes);
        }
        [RelayCommand]
        private void OnCopyChannel3SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel3Keyframes);
        }
        [RelayCommand]
        private void OnCopyChannel4SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel4Keyframes);
        }
        [RelayCommand]
        private void OnCopyChannel5SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel5Keyframes);
        }
        [RelayCommand]
        private void OnCopyChannel6SelectedKeyframes()
        {
            copyPasteService.Copy(SelectedChannel6Keyframes);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel1SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length == 0)
                return;

            SelectedChannel1Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel1.Add(pastedKeyframe);
                SelectedChannel1Keyframes.Add(pastedKeyframe);
            }
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel2SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length== 0)
                return;

            SelectedChannel2Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel2.Add(pastedKeyframe);
                SelectedChannel2Keyframes.Add(pastedKeyframe);
            }
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel3SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length== 0)
                return;

            SelectedChannel3Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel3.Add(pastedKeyframe);
                SelectedChannel3Keyframes.Add(pastedKeyframe);
            }
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel4SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length== 0)
                return;

            SelectedChannel4Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel4.Add(pastedKeyframe);
                SelectedChannel4Keyframes.Add(pastedKeyframe);
            }
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel5SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length== 0)
                return;

            SelectedChannel5Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel5.Add(pastedKeyframe);
                SelectedChannel5Keyframes.Add(pastedKeyframe);
            }
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedKeyframes))]
        private void OnPasteChannel6SelectedKeyframes()
        {
            var copiedKeyframes = copyPasteService.Paste<MsbKeyframeViewModel>().ToArray();
            if (copiedKeyframes.Length== 0)
                return;

            SelectedChannel6Keyframes.Clear();
            foreach (var pastedKeyframe in copiedKeyframes)
            {
                Channel6.Add(pastedKeyframe);
                SelectedChannel6Keyframes.Add(pastedKeyframe);
            }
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

        private bool CanPasteSelectedKeyframes() => copyPasteService.CanPaste<MsbKeyframeViewModel>();

        private void CopyPasteService_ClipboardChanged(object? sender, EventArgs e)
        {
            PasteChannel1SelectedKeyframesCommand.NotifyCanExecuteChanged();
            PasteChannel2SelectedKeyframesCommand.NotifyCanExecuteChanged();
            PasteChannel3SelectedKeyframesCommand.NotifyCanExecuteChanged();
            PasteChannel4SelectedKeyframesCommand.NotifyCanExecuteChanged();
            PasteChannel5SelectedKeyframesCommand.NotifyCanExecuteChanged();
            PasteChannel6SelectedKeyframesCommand.NotifyCanExecuteChanged();
        }

        private void PopulateChannels(MsbMotion model)
        {
            for (int i = 0; i < model.MsbChannel1.Count; i++)
                Channel1.Add(new(model.MsbChannel1[i]));
            for (int i = 0; i < model.MsbChannel2.Count; i++)
                Channel2.Add(new(model.MsbChannel2[i]));
            for (int i = 0; i < model.MsbChannel3.Count; i++)
                Channel3.Add(new(model.MsbChannel3[i]));
            for (int i = 0; i < model.MsbChannel4.Count; i++)
                Channel4.Add(new(model.MsbChannel4[i]));
            for (int i = 0; i < model.MsbChannel5.Count; i++)
                Channel5.Add(new(model.MsbChannel5[i]));
            for (int i = 0; i < model.MsbChannel6.Count; i++)
                Channel6.Add(new(model.MsbChannel6[i]));
        }

        private void Keyframes_CollectionChanged(NotifyCollectionChangedEventArgs e, IList<MsbKeyframe> modelChannel)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MsbKeyframeViewModel)e.NewItems[i];
                        modelChannel.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                        modelChannel.RemoveAt(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (MsbKeyframeViewModel)e.NewItems[i];
                        modelChannel[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = modelChannel[e.OldStartingIndex];

                    modelChannel.RemoveAt(e.OldStartingIndex);
                    modelChannel.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    modelChannel.Clear();
                    break;
            }
        }

        public override string ToString()
        {
            return MsbElement?.Name ?? "None";
        }

        public MsbMotionViewModel Copy()
        {
            var model = new MsbMotion() { MsbElement = Model.MsbElement };
            foreach (var msbKeyframe in Model.MsbChannel1)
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
                model.MsbChannel1.Add(copiedMsbKeyframe);
            }
            foreach (var msbKeyframe in Model.MsbChannel2)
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
                model.MsbChannel2.Add(copiedMsbKeyframe);
            }
            foreach (var msbKeyframe in Model.MsbChannel3)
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
                model.MsbChannel3.Add(copiedMsbKeyframe);
            }
            foreach (var msbKeyframe in Model.MsbChannel4)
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
                model.MsbChannel4.Add(copiedMsbKeyframe);
            }
            foreach (var msbKeyframe in Model.MsbChannel5)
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
                model.MsbChannel5.Add(copiedMsbKeyframe);
            }
            foreach (var msbKeyframe in Model.MsbChannel6)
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
                model.MsbChannel6.Add(copiedMsbKeyframe);
            }
            return new(copyPasteService, model, AvailableElements) { MsbElement = this.MsbElement };
        }
    }
}
