using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Data;
using TPToolkitLib.WorldObject.Definitions.CustomInfoFactories;
using TPToolkitUI.CustomAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.CustomInfoFactories
{
    public partial class BlackHoleCustomInfoFactoryViewModel : CustomInfoDefinitionViewModel<BlackHoleCustomInfoFactory>
    {
        [Float]
        public string Magnitude
        {
            get => Model.Magnitude.ToString("F6");
            set => SetAndValidateProperty(Model.Magnitude.ToString(), value, Model, (m, s) => m.Magnitude = float.Parse(s));
        }

        [Float(MinValue = 0)]
        public string Radius
        {
            get => Model.Radius.ToString("F6");
            set => SetAndValidateProperty(Model.Radius.ToString(), value, Model, (m, s) => m.Radius = float.Parse(s));
        }

        public string VortexEffectName
        {
            get => Model.VortexEffectName;
            set => SetAndValidateProperty(Model.VortexEffectName, value, Model, (m, s) => m.VortexEffectName = s);
        }

        [Float(MinValue = 0)]
        public string AmbientSoundMaxDistance
        {
            get => Model.AmbientSoundMaxDistance.ToString("F6");
            set => SetAndValidateProperty(Model.AmbientSoundMaxDistance.ToString(), value, Model, (m, s) => m.AmbientSoundMaxDistance = float.Parse(s));
        }

        [ObservableProperty]
        public partial bool HasAmbientSoundName { get; set; }

        public string AmbientSoundName
        {
            get => Model.AmbientSoundName;
            set => SetAndValidateProperty(Model.AmbientSoundName, value, Model, (m, s) => m.AmbientSoundName = s);
        }

        public IEnumerable<string> Effects { get => AppSettings.Effects; }
        public IEnumerable<string> SoundDialogues { get => AppSettings.SoundDialogues; }

        public BlackHoleCustomInfoFactoryViewModel(BlackHoleCustomInfoFactory model) : base(model)
        {
        }

        public void RefreshAvailableEffects()
        {
            var vortexEffectName = VortexEffectName;
            CollectionViewSource.GetDefaultView(Effects).Refresh();
            VortexEffectName = Effects.FirstOrDefault((s) => s.Equals(vortexEffectName, StringComparison.OrdinalIgnoreCase)) ?? Effects.FirstOrDefault();
        }

        public void RefreshAvailableSoundDialogues()
        {
            var ambientSoundName = AmbientSoundName;
            CollectionViewSource.GetDefaultView(SoundDialogues).Refresh();
            AmbientSoundName = HasAmbientSoundName ? SoundDialogues.FirstOrDefault((s) => s.Equals(ambientSoundName, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
        }

        partial void OnHasAmbientSoundNameChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(AmbientSoundName))
                    AmbientSoundName = SoundDialogues.FirstOrDefault();
            }
            else
                AmbientSoundName = string.Empty;
        }
    }
}
