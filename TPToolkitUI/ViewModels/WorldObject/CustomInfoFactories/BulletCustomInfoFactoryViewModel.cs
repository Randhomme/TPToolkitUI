using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Data;
using TPToolkitLib.WorldObject.Definitions.CustomInfoFactories;
using TPToolkitLib.WorldObject.Enums;
using TPToolkitUI.CustomAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.CustomInfoFactories
{
    public partial class BulletCustomInfoFactoryViewModel : CustomInfoDefinitionViewModel<BulletCustomInfoFactory>
    {
        public string HitEffect
        {
            get => Model.HitEffect;
            set => SetAndValidateProperty(Model.HitEffect, value, Model, (m, s) => m.HitEffect = s);
        }

        public string BulletEffect
        {
            get => Model.BulletEffect;
            set => SetAndValidateProperty(Model.BulletEffect, value, Model, (m, s) => m.BulletEffect = s);
        }

        [Int]
        public string DamageHitPoints
        {
            get => Model.DamageHitPoints.ToString();
            set => SetAndValidateProperty(Model.DamageHitPoints.ToString(), value, Model, (m, s) => m.DamageHitPoints = int.Parse(s));
        }

        public DecalDamageSize DecalDamageSize
        {
            get => Model.DecalDamageSize;
            set => SetAndValidateProperty(Model.DecalDamageSize, value, Model, (m, d) => m.DecalDamageSize = d);
        }

        [Float(MinValue = 0)]
        public string ImpactSoundMaxDistance
        {
            get => Model.ImpactSoundMaxDistance.ToString("F6");
            set => SetAndValidateProperty(Model.ImpactSoundMaxDistance.ToString(), value, Model, (m, s) => m.ImpactSoundMaxDistance = float.Parse(s));
        }

        [Float(MinValue = 0)]
        public string ImpactSoundVolume
        {
            get => Model.ImpactSoundVolume.ToString("F6");
            set => SetAndValidateProperty(Model.ImpactSoundVolume.ToString(), value, Model, (m, s) => m.ImpactSoundVolume = float.Parse(s));
        }

        [Float(MinValue = 0)]
        public string TravelSoundMaxDistance
        {
            get => Model.TravelSoundMaxDistance.ToString("F6");
            set => SetAndValidateProperty(Model.TravelSoundMaxDistance.ToString(), value, Model, (m, s) => m.TravelSoundMaxDistance = float.Parse(s));
        }

        [Float(MinValue = 0)]
        public string TravelSoundVolume
        {
            get => Model.TravelSoundVolume.ToString("F6");
            set => SetAndValidateProperty(Model.TravelSoundVolume.ToString(), value, Model, (m, s) => m.TravelSoundVolume = float.Parse(s));
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundHullWood { get; set; }

        public string RicochetSoundHullWood
        {
            get => Model.RicochetSoundHullWood;
            set => SetAndValidateProperty(Model.RicochetSoundHullWood, value, Model, (m, s) => m.RicochetSoundHullWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0HullWood { get; set; }

        public string ImpactSound0HullWood
        {
            get => Model.ImpactSound0HullWood;
            set => SetAndValidateProperty(Model.ImpactSound0HullWood, value, Model, (m, s) => m.ImpactSound0HullWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1HullWood { get; set; }

        public string ImpactSound1HullWood
        {
            get => Model.ImpactSound1HullWood;
            set => SetAndValidateProperty(Model.ImpactSound1HullWood, value, Model, (m, s) => m.ImpactSound1HullWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2HullWood { get; set; }

        public string ImpactSound2HullWood
        {
            get => Model.ImpactSound2HullWood;
            set => SetAndValidateProperty(Model.ImpactSound2HullWood, value, Model, (m, s) => m.ImpactSound2HullWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3HullWood { get; set; }

        public string ImpactSound3HullWood
        {
            get => Model.ImpactSound3HullWood;
            set => SetAndValidateProperty(Model.ImpactSound3HullWood, value, Model, (m, s) => m.ImpactSound3HullWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4HullWood { get; set; }

        public string ImpactSound4HullWood
        {
            get => Model.ImpactSound4HullWood;
            set => SetAndValidateProperty(Model.ImpactSound4HullWood, value, Model, (m, s) => m.ImpactSound4HullWood = s);
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundHullReInforcedWood { get; set; }

        public string RicochetSoundHullReInforcedWood
        {
            get => Model.RicochetSoundHullReInforcedWood;
            set => SetAndValidateProperty(Model.RicochetSoundHullReInforcedWood, value, Model, (m, s) => m.RicochetSoundHullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0HullReInforcedWood { get; set; }

        public string ImpactSound0HullReInforcedWood
        {
            get => Model.ImpactSound0HullReInforcedWood;
            set => SetAndValidateProperty(Model.ImpactSound0HullReInforcedWood, value, Model, (m, s) => m.ImpactSound0HullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1HullReInforcedWood { get; set; }

        public string ImpactSound1HullReInforcedWood
        {
            get => Model.ImpactSound1HullReInforcedWood;
            set => SetAndValidateProperty(Model.ImpactSound1HullReInforcedWood, value, Model, (m, s) => m.ImpactSound1HullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2HullReInforcedWood { get; set; }

        public string ImpactSound2HullReInforcedWood
        {
            get => Model.ImpactSound2HullReInforcedWood;
            set => SetAndValidateProperty(Model.ImpactSound2HullReInforcedWood, value, Model, (m, s) => m.ImpactSound2HullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3HullReInforcedWood { get; set; }

        public string ImpactSound3HullReInforcedWood
        {
            get => Model.ImpactSound3HullReInforcedWood;
            set => SetAndValidateProperty(Model.ImpactSound3HullReInforcedWood, value, Model, (m, s) => m.ImpactSound3HullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4HullReInforcedWood { get; set; }

        public string ImpactSound4HullReInforcedWood
        {
            get => Model.ImpactSound4HullReInforcedWood;
            set => SetAndValidateProperty(Model.ImpactSound4HullReInforcedWood, value, Model, (m, s) => m.ImpactSound4HullReInforcedWood = s);
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundHullIron { get; set; }

        public string RicochetSoundHullIron
        {
            get => Model.RicochetSoundHullIron;
            set => SetAndValidateProperty(Model.RicochetSoundHullIron, value, Model, (m, s) => m.RicochetSoundHullIron = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0HullIron { get; set; }

        public string ImpactSound0HullIron
        {
            get => Model.ImpactSound0HullIron;
            set => SetAndValidateProperty(Model.ImpactSound0HullIron, value, Model, (m, s) => m.ImpactSound0HullIron = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1HullIron { get; set; }

        public string ImpactSound1HullIron
        {
            get => Model.ImpactSound1HullIron;
            set => SetAndValidateProperty(Model.ImpactSound1HullIron, value, Model, (m, s) => m.ImpactSound1HullIron = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2HullIron { get; set; }

        public string ImpactSound2HullIron
        {
            get => Model.ImpactSound2HullIron;
            set => SetAndValidateProperty(Model.ImpactSound2HullIron, value, Model, (m, s) => m.ImpactSound2HullIron = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3HullIron { get; set; }

        public string ImpactSound3HullIron
        {
            get => Model.ImpactSound3HullIron;
            set => SetAndValidateProperty(Model.ImpactSound3HullIron, value, Model, (m, s) => m.ImpactSound3HullIron = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4HullIron { get; set; }

        public string ImpactSound4HullIron
        {
            get => Model.ImpactSound4HullIron;
            set => SetAndValidateProperty(Model.ImpactSound4HullIron, value, Model, (m, s) => m.ImpactSound4HullIron = s);
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundSailCloth { get; set; }

        public string RicochetSoundSailCloth
        {
            get => Model.RicochetSoundSailCloth;
            set => SetAndValidateProperty(Model.RicochetSoundSailCloth, value, Model, (m, s) => m.RicochetSoundSailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0SailCloth { get; set; }

        public string ImpactSound0SailCloth
        {
            get => Model.ImpactSound0SailCloth;
            set => SetAndValidateProperty(Model.ImpactSound0SailCloth, value, Model, (m, s) => m.ImpactSound0SailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1SailCloth { get; set; }

        public string ImpactSound1SailCloth
        {
            get => Model.ImpactSound1SailCloth;
            set => SetAndValidateProperty(Model.ImpactSound1SailCloth, value, Model, (m, s) => m.ImpactSound1SailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2SailCloth { get; set; }

        public string ImpactSound2SailCloth
        {
            get => Model.ImpactSound2SailCloth;
            set => SetAndValidateProperty(Model.ImpactSound2SailCloth, value, Model, (m, s) => m.ImpactSound2SailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3SailCloth { get; set; }

        public string ImpactSound3SailCloth
        {
            get => Model.ImpactSound3SailCloth;
            set => SetAndValidateProperty(Model.ImpactSound3SailCloth, value, Model, (m, s) => m.ImpactSound3SailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4SailCloth { get; set; }

        public string ImpactSound4SailCloth
        {
            get => Model.ImpactSound4SailCloth;
            set => SetAndValidateProperty(Model.ImpactSound4SailCloth, value, Model, (m, s) => m.ImpactSound4SailCloth = s);
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundWallStone { get; set; }

        public string RicochetSoundWallStone
        {
            get => Model.RicochetSoundWallStone;
            set => SetAndValidateProperty(Model.RicochetSoundWallStone, value, Model, (m, s) => m.RicochetSoundWallStone = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0WallStone { get; set; }

        public string ImpactSound0WallStone
        {
            get => Model.ImpactSound0WallStone;
            set => SetAndValidateProperty(Model.ImpactSound0WallStone, value, Model, (m, s) => m.ImpactSound0WallStone = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1WallStone { get; set; }

        public string ImpactSound1WallStone
        {
            get => Model.ImpactSound1WallStone;
            set => SetAndValidateProperty(Model.ImpactSound1WallStone, value, Model, (m, s) => m.ImpactSound1WallStone = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2WallStone { get; set; }

        public string ImpactSound2WallStone
        {
            get => Model.ImpactSound2WallStone;
            set => SetAndValidateProperty(Model.ImpactSound2WallStone, value, Model, (m, s) => m.ImpactSound2WallStone = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3WallStone { get; set; }

        public string ImpactSound3WallStone
        {
            get => Model.ImpactSound3WallStone;
            set => SetAndValidateProperty(Model.ImpactSound3WallStone, value, Model, (m, s) => m.ImpactSound3WallStone = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4WallStone { get; set; }

        public string ImpactSound4WallStone
        {
            get => Model.ImpactSound4WallStone;
            set => SetAndValidateProperty(Model.ImpactSound4WallStone, value, Model, (m, s) => m.ImpactSound4WallStone = s);
        }

        [ObservableProperty]
        public partial bool HasRicochetSoundDragonScale { get; set; }

        public string RicochetSoundDragonScale
        {
            get => Model.RicochetSoundDragonScale;
            set => SetAndValidateProperty(Model.RicochetSoundDragonScale, value, Model, (m, s) => m.RicochetSoundDragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound0DragonScale { get; set; }

        public string ImpactSound0DragonScale
        {
            get => Model.ImpactSound0DragonScale;
            set => SetAndValidateProperty(Model.ImpactSound0DragonScale, value, Model, (m, s) => m.ImpactSound0DragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound1DragonScale { get; set; }

        public string ImpactSound1DragonScale
        {
            get => Model.ImpactSound1DragonScale;
            set => SetAndValidateProperty(Model.ImpactSound1DragonScale, value, Model, (m, s) => m.ImpactSound1DragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound2DragonScale { get; set; }

        public string ImpactSound2DragonScale
        {
            get => Model.ImpactSound2DragonScale;
            set => SetAndValidateProperty(Model.ImpactSound2DragonScale, value, Model, (m, s) => m.ImpactSound2DragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound3DragonScale { get; set; }

        public string ImpactSound3DragonScale
        {
            get => Model.ImpactSound3DragonScale;
            set => SetAndValidateProperty(Model.ImpactSound3DragonScale, value, Model, (m, s) => m.ImpactSound3DragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasImpactSound4DragonScale { get; set; }

        public string ImpactSound4DragonScale
        {
            get => Model.ImpactSound4DragonScale;
            set => SetAndValidateProperty(Model.ImpactSound4DragonScale, value, Model, (m, s) => m.ImpactSound4DragonScale = s);
        }

        [ObservableProperty]
        public partial bool HasTravelSound { get; set; }

        public string TravelSound
        {
            get => Model.TravelSound;
            set => SetAndValidateProperty(Model.TravelSound, value, Model, (m, s) => m.TravelSound = s);
        }

        public bool HasLifetime
        {
            get => Model.HasLifetime;
            set => SetAndValidateProperty(Model.HasLifetime, value, Model, (m, b) => m.HasLifetime = b);
        }

        [Float(MinValue = 0)]
        public string Lifetime
        {
            get => Model.Lifetime.ToString("F6");
            set => SetAndValidateProperty(Model.Lifetime.ToString(), value, Model, (m, s) => m.Lifetime = float.Parse(s));
        }

        public IEnumerable<string> Effects { get => AppSettings.Effects; }
        public IEnumerable<string> SoundEffects { get => AppSettings.SoundEffects; }

        public DamagePotentialViewModel DamagePotentialViewModel { get; }

        public BulletCustomInfoFactoryViewModel(BulletCustomInfoFactory model) : base(model)
        {
            DamagePotentialViewModel = new(model.DamagePotential);
        }

        public void RefreshAvailableEffects()
        {
            var hitEffect = HitEffect;
            var bulletEffect = BulletEffect;
            CollectionViewSource.GetDefaultView(Effects).Refresh();
            HitEffect = Effects.FirstOrDefault((s) => s.Equals(HitEffect, StringComparison.OrdinalIgnoreCase)) ?? Effects.FirstOrDefault();
            BulletEffect = Effects.FirstOrDefault((s) => s.Equals(BulletEffect, StringComparison.OrdinalIgnoreCase)) ?? Effects.FirstOrDefault();
        }

        public void RefreshAvailableSoundEffects()
        {
            var ricochetSoundHullWood = RicochetSoundHullWood;
            var impactSound0HullWood = ImpactSound0HullWood;
            var impactSound1HullWood = ImpactSound1HullWood;
            var impactSound2HullWood = ImpactSound2HullWood;
            var impactSound3HullWood = ImpactSound3HullWood;
            var impactSound4HullWood = ImpactSound4HullWood;
            var ricochetSoundHullReInforcedWood = RicochetSoundHullReInforcedWood;
            var impactSound0HullReInforcedWood = ImpactSound0HullReInforcedWood;
            var impactSound1HullReInforcedWood = ImpactSound1HullReInforcedWood;
            var impactSound2HullReInforcedWood = ImpactSound2HullReInforcedWood;
            var impactSound3HullReInforcedWood = ImpactSound3HullReInforcedWood;
            var impactSound4HullReInforcedWood = ImpactSound4HullReInforcedWood;
            var ricochetSoundHullIron = RicochetSoundHullIron;
            var impactSound0HullIron = ImpactSound0HullIron;
            var impactSound1HullIron = ImpactSound1HullIron;
            var impactSound2HullIron = ImpactSound2HullIron;
            var impactSound3HullIron = ImpactSound3HullIron;
            var impactSound4HullIron = ImpactSound4HullIron;
            var ricochetSoundSailCloth = RicochetSoundSailCloth;
            var impactSound0SailCloth = ImpactSound0SailCloth;
            var impactSound1SailCloth = ImpactSound1SailCloth;
            var impactSound2SailCloth = ImpactSound2SailCloth;
            var impactSound3SailCloth = ImpactSound3SailCloth;
            var impactSound4SailCloth = ImpactSound4SailCloth;
            var ricochetSoundWallStone = RicochetSoundWallStone;
            var impactSound0WallStone = ImpactSound0WallStone;
            var impactSound1WallStone = ImpactSound1WallStone;
            var impactSound2WallStone = ImpactSound2WallStone;
            var impactSound3WallStone = ImpactSound3WallStone;
            var impactSound4WallStone = ImpactSound4WallStone;
            var ricochetSoundDragonScale = RicochetSoundDragonScale;
            var impactSound0DragonScale = ImpactSound0DragonScale;
            var impactSound1DragonScale = ImpactSound1DragonScale;
            var impactSound2DragonScale = ImpactSound2DragonScale;
            var impactSound3DragonScale = ImpactSound3DragonScale;
            var impactSound4DragonScale = ImpactSound4DragonScale;
            var travelSound = TravelSound;
            CollectionViewSource.GetDefaultView(SoundEffects).Refresh();
            RicochetSoundHullWood = HasRicochetSoundHullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundHullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0HullWood = HasImpactSound0HullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0HullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1HullWood = HasImpactSound1HullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1HullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2HullWood = HasImpactSound2HullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2HullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3HullWood = HasImpactSound3HullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3HullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4HullWood = HasImpactSound4HullWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4HullWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            RicochetSoundHullReInforcedWood = HasRicochetSoundHullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundHullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0HullReInforcedWood = HasImpactSound0HullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0HullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1HullReInforcedWood = HasImpactSound1HullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1HullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2HullReInforcedWood = HasImpactSound2HullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2HullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3HullReInforcedWood = HasImpactSound3HullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3HullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4HullReInforcedWood = HasImpactSound4HullReInforcedWood ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4HullReInforcedWood, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            RicochetSoundHullIron = HasRicochetSoundHullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundHullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0HullIron = HasImpactSound0HullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0HullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1HullIron = HasImpactSound1HullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1HullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2HullIron = HasImpactSound2HullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2HullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3HullIron = HasImpactSound3HullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3HullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4HullIron = HasImpactSound4HullIron ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4HullIron, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            RicochetSoundSailCloth = HasRicochetSoundSailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundSailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0SailCloth = HasImpactSound0SailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0SailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1SailCloth = HasImpactSound1SailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1SailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2SailCloth = HasImpactSound2SailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2SailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3SailCloth = HasImpactSound3SailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3SailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4SailCloth = HasImpactSound4SailCloth ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4SailCloth, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            RicochetSoundWallStone = HasRicochetSoundWallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundWallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0WallStone = HasImpactSound0WallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0WallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1WallStone = HasImpactSound1WallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1WallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2WallStone = HasImpactSound2WallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2WallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3WallStone = HasImpactSound3WallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3WallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4WallStone = HasImpactSound4WallStone ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4WallStone, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            RicochetSoundDragonScale = HasRicochetSoundDragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(ricochetSoundDragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound0DragonScale = HasImpactSound0DragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound0DragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound1DragonScale = HasImpactSound1DragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound1DragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound2DragonScale = HasImpactSound2DragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound2DragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound3DragonScale = HasImpactSound3DragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound3DragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            ImpactSound4DragonScale = HasImpactSound4DragonScale ? SoundEffects.FirstOrDefault((s) => s.Equals(impactSound4DragonScale, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
            TravelSound = HasTravelSound ? SoundEffects.FirstOrDefault((s) => s.Equals(travelSound, StringComparison.OrdinalIgnoreCase)) ?? string.Empty : string.Empty;
        }

        partial void OnHasRicochetSoundHullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundHullWood))
                    RicochetSoundHullWood = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundHullWood = string.Empty;
        }

        partial void OnHasImpactSound0HullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0HullWood))
                    ImpactSound0HullWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0HullWood = string.Empty;
        }

        partial void OnHasImpactSound1HullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1HullWood))
                    ImpactSound1HullWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1HullWood = string.Empty;
        }

        partial void OnHasImpactSound2HullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2HullWood))
                    ImpactSound2HullWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2HullWood = string.Empty;
        }

        partial void OnHasImpactSound3HullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3HullWood))
                    ImpactSound3HullWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3HullWood = string.Empty;
        }

        partial void OnHasImpactSound4HullWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4HullWood))
                    ImpactSound4HullWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4HullWood = string.Empty;
        }

        partial void OnHasRicochetSoundHullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundHullReInforcedWood))
                    RicochetSoundHullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundHullReInforcedWood = string.Empty;
        }

        partial void OnHasImpactSound0HullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0HullReInforcedWood))
                    ImpactSound0HullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0HullReInforcedWood = string.Empty;
        }

        partial void OnHasImpactSound1HullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1HullReInforcedWood))
                    ImpactSound1HullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1HullReInforcedWood = string.Empty;
        }

        partial void OnHasImpactSound2HullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2HullReInforcedWood))
                    ImpactSound2HullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2HullReInforcedWood = string.Empty;
        }

        partial void OnHasImpactSound3HullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3HullReInforcedWood))
                    ImpactSound3HullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3HullReInforcedWood = string.Empty;
        }

        partial void OnHasImpactSound4HullReInforcedWoodChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4HullReInforcedWood))
                    ImpactSound4HullReInforcedWood = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4HullReInforcedWood = string.Empty;
        }

        partial void OnHasRicochetSoundHullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundHullIron))
                    RicochetSoundHullIron = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundHullIron = string.Empty;
        }

        partial void OnHasImpactSound0HullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0HullIron))
                    ImpactSound0HullIron = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0HullIron = string.Empty;
        }

        partial void OnHasImpactSound1HullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1HullIron))
                    ImpactSound1HullIron = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1HullIron = string.Empty;
        }

        partial void OnHasImpactSound2HullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2HullIron))
                    ImpactSound2HullIron = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2HullIron = string.Empty;
        }

        partial void OnHasImpactSound3HullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3HullIron))
                    ImpactSound3HullIron = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3HullIron = string.Empty;
        }

        partial void OnHasImpactSound4HullIronChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4HullIron))
                    ImpactSound4HullIron = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4HullIron = string.Empty;
        }

        partial void OnHasRicochetSoundSailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundSailCloth))
                    RicochetSoundSailCloth = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundSailCloth = string.Empty;
        }

        partial void OnHasImpactSound0SailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0SailCloth))
                    ImpactSound0SailCloth = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0SailCloth = string.Empty;
        }

        partial void OnHasImpactSound1SailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1SailCloth))
                    ImpactSound1SailCloth = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1SailCloth = string.Empty;
        }

        partial void OnHasImpactSound2SailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2SailCloth))
                    ImpactSound2SailCloth = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2SailCloth = string.Empty;
        }

        partial void OnHasImpactSound3SailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3SailCloth))
                    ImpactSound3SailCloth = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3SailCloth = string.Empty;
        }

        partial void OnHasImpactSound4SailClothChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4SailCloth))
                    ImpactSound4SailCloth = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4SailCloth = string.Empty;
        }

        partial void OnHasRicochetSoundWallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundWallStone))
                    RicochetSoundWallStone = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundWallStone = string.Empty;
        }

        partial void OnHasImpactSound0WallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0WallStone))
                    ImpactSound0WallStone = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0WallStone = string.Empty;
        }

        partial void OnHasImpactSound1WallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1WallStone))
                    ImpactSound1WallStone = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1WallStone = string.Empty;
        }

        partial void OnHasImpactSound2WallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2WallStone))
                    ImpactSound2WallStone = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2WallStone = string.Empty;
        }

        partial void OnHasImpactSound3WallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3WallStone))
                    ImpactSound3WallStone = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3WallStone = string.Empty;
        }

        partial void OnHasImpactSound4WallStoneChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4WallStone))
                    ImpactSound4WallStone = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4WallStone = string.Empty;
        }

        partial void OnHasRicochetSoundDragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(RicochetSoundDragonScale))
                    RicochetSoundDragonScale = SoundEffects.FirstOrDefault();
            }
            else
                RicochetSoundDragonScale = string.Empty;
        }

        partial void OnHasImpactSound0DragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound0DragonScale))
                    ImpactSound0DragonScale = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound0DragonScale = string.Empty;
        }

        partial void OnHasImpactSound1DragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound1DragonScale))
                    ImpactSound1DragonScale = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound1DragonScale = string.Empty;
        }

        partial void OnHasImpactSound2DragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound2DragonScale))
                    ImpactSound2DragonScale = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound2DragonScale = string.Empty;
        }

        partial void OnHasImpactSound3DragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound3DragonScale))
                    ImpactSound3DragonScale = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound3DragonScale = string.Empty;
        }

        partial void OnHasImpactSound4DragonScaleChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(ImpactSound4DragonScale))
                    ImpactSound4DragonScale = SoundEffects.FirstOrDefault();
            }
            else
                ImpactSound4DragonScale = string.Empty;
        }

        partial void OnHasTravelSoundChanged(bool value)
        {
            if (value)
            {
                if (string.IsNullOrWhiteSpace(TravelSound))
                    TravelSound = SoundEffects.FirstOrDefault();
            }
            else
                TravelSound = string.Empty;
        }
    }

    public class BulletCustomInfoFactoryViewModel<T> : BulletCustomInfoFactoryViewModel where T : BulletCustomInfoFactory
    {
        public new T Model { get; }
        public BulletCustomInfoFactoryViewModel(T model) : base(model)
        {
            Model = model;
        }
    }
}
