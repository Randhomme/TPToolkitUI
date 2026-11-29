using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Data;
using TPToolkitLib.WorldObject;
using TPToolkitLib.WorldObject.Definitions.CustomInfoFactories;
using TPToolkitUI.CustomAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.CustomInfoFactories
{
    public partial class AsteroidCustomInfoFactoryViewModel : CustomInfoDefinitionViewModel<AsteroidCustomInfoFactory>
    {

        [Int]
        public string MaxHitPoints
        {
            get => Model.MaxHitPoints.ToString();
            set => SetAndValidateProperty(Model.MaxHitPoints.ToString(), value, Model, (m, s) => Model.MaxHitPoints = int.Parse(s));
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath0 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath0
        {
            get => Model.WorldObjectToCreateUponDeath0;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath0, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath0 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath1 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath1
        {
            get => Model.WorldObjectToCreateUponDeath1;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath1, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath1 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath2 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath2
        {
            get => Model.WorldObjectToCreateUponDeath2;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath2, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath2 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath3 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath3
        {
            get => Model.WorldObjectToCreateUponDeath3;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath3, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath3 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath4 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath4
        {
            get => Model.WorldObjectToCreateUponDeath4;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath4, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath4 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath5 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath5
        {
            get => Model.WorldObjectToCreateUponDeath5;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath5, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath5 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath6 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath6
        {
            get => Model.WorldObjectToCreateUponDeath6;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath6, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath6 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath7 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath7
        {
            get => Model.WorldObjectToCreateUponDeath7;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath7, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath7 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath8 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath8
        {
            get => Model.WorldObjectToCreateUponDeath8;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath8, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath8 = wot);
        }

        [ObservableProperty]
        public partial bool HasWorldObjectToCreateUponDeath9 { get; set; }

        public WorldObjectType? WorldObjectToCreateUponDeath9
        {
            get => Model.WorldObjectToCreateUponDeath9;
            set => SetAndValidateProperty(Model.WorldObjectToCreateUponDeath9, value, Model, (m, wot) => m.WorldObjectToCreateUponDeath9 = wot);
        }

        public string ExplosionEffect
        {
            get => Model.ExplosionEffect;
            set => SetAndValidateProperty(Model.ExplosionEffect, value, Model, (m, s) => m.ExplosionEffect = s);
        }

        public bool ReportSpotting
        {
            get => Model.ReportSpotting;
            set => SetAndValidateProperty(Model.ReportSpotting, value, Model, (m, b) => m.ReportSpotting = b);
        }

        public IEnumerable<WorldObjectType> Asteroids { get; private set; } = AppSettings.Asteroids;
        public IEnumerable<string> Effects { get => AppSettings.Effects; }

        public AsteroidCustomInfoFactoryViewModel(AsteroidCustomInfoFactory model) : base(model)
        {
        }

        public void RefreshAvailableWorldObjects()
        {
            RefreshAvailableAsteroids();
        }

        private void RefreshAvailableAsteroids()
        {
            var worldObjectToCreateUponDeath0 = WorldObjectToCreateUponDeath0;
            var worldObjectToCreateUponDeath1 = WorldObjectToCreateUponDeath1;
            var worldObjectToCreateUponDeath2 = WorldObjectToCreateUponDeath2;
            var worldObjectToCreateUponDeath3 = WorldObjectToCreateUponDeath3;
            var worldObjectToCreateUponDeath4 = WorldObjectToCreateUponDeath4;
            var worldObjectToCreateUponDeath5 = WorldObjectToCreateUponDeath5;
            var worldObjectToCreateUponDeath6 = WorldObjectToCreateUponDeath6;
            var worldObjectToCreateUponDeath7 = WorldObjectToCreateUponDeath7;
            var worldObjectToCreateUponDeath8 = WorldObjectToCreateUponDeath8;
            var worldObjectToCreateUponDeath9 = WorldObjectToCreateUponDeath9;
            CollectionViewSource.GetDefaultView(Asteroids).Refresh();
            WorldObjectToCreateUponDeath0 = HasWorldObjectToCreateUponDeath0 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath0?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath1 = HasWorldObjectToCreateUponDeath1 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath1?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath2 = HasWorldObjectToCreateUponDeath2 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath2?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath3 = HasWorldObjectToCreateUponDeath3 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath3?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath4 = HasWorldObjectToCreateUponDeath4 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath4?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath5 = HasWorldObjectToCreateUponDeath5 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath5?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath6 = HasWorldObjectToCreateUponDeath6 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath6?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath7 = HasWorldObjectToCreateUponDeath7 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath7?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath8 = HasWorldObjectToCreateUponDeath8 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath8?.Type, StringComparison.OrdinalIgnoreCase)) : null;
            WorldObjectToCreateUponDeath9 = HasWorldObjectToCreateUponDeath8 ? Asteroids.FirstOrDefault((wot) => wot.Type.Equals(worldObjectToCreateUponDeath9?.Type, StringComparison.OrdinalIgnoreCase)) : null;
        }

        public void RefreshAvailableEffects()
        {
            var explosionEffect = ExplosionEffect;
            CollectionViewSource.GetDefaultView(Effects).Refresh();
            ExplosionEffect = Effects.FirstOrDefault((s) => s.Equals(explosionEffect, StringComparison.OrdinalIgnoreCase)) ?? Effects.FirstOrDefault();
        }

        partial void OnHasWorldObjectToCreateUponDeath0Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath0 == null)
                    WorldObjectToCreateUponDeath0 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath0 = null;
        }

        partial void OnHasWorldObjectToCreateUponDeath1Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath1 == null)
                    WorldObjectToCreateUponDeath1 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath1 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath2Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath2 == null)
                    WorldObjectToCreateUponDeath2 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath2 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath3Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath3 == null)
                    WorldObjectToCreateUponDeath3 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath3 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath4Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath4 == null)
                    WorldObjectToCreateUponDeath4 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath4 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath5Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath5 == null)
                    WorldObjectToCreateUponDeath5 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath5 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath6Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath6 == null)
                    WorldObjectToCreateUponDeath6 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath6 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath7Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath7 == null)
                    WorldObjectToCreateUponDeath7 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath7 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath8Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath8 == null)
                    WorldObjectToCreateUponDeath8 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath8 = null;
        }
        partial void OnHasWorldObjectToCreateUponDeath9Changed(bool value)
        {
            if (value)
            {
                if (WorldObjectToCreateUponDeath9 == null)
                    WorldObjectToCreateUponDeath9 = Asteroids.FirstOrDefault();
            }
            else
                WorldObjectToCreateUponDeath9 = null;
        }
    }
}
