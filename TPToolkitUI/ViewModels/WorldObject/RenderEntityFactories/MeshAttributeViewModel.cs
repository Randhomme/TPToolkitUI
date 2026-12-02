using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses;
using TPToolkitUI.Utils;
using TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories
{
    public partial class MeshAttributeViewModel : CustomObservableValidator
    {
        private bool updateSelectedMeshSubAttributeOnTypeChanged = true;
        private MsbScene meshScene;
        public MeshAttribute Model { get; }

        [ObservableProperty]
        public partial MeshSubAttributeViewModel? SelectedMeshSubAttribute { get; set; }
        [ObservableProperty]
        public partial int SelectedMeshSubAttributeIndex { get; set; } = -1;
        [ObservableProperty]
        public partial Enums.MeshSubAttribute SelectedMeshSubAttributeType { get; set; }

        public MsbElement? Mesh
        {
            get => Model.Mesh;
            set => SetAndValidateProperty(Model.Mesh, value, Model, (m, mesh) => m.Mesh = mesh);
        }

        public ObservableCollection<MeshSubAttributeViewModel> MeshSubAttributes { get; }

        public IEnumerable<MsbElement> AvailableMsbElements { get => meshScene.MsbNodes.Concat<MsbElement>(meshScene.MsbMeshes); }

        public MeshAttributeViewModel(MeshAttribute model, MsbScene meshScene)
        {
            this.meshScene = meshScene;
            Model = model;
            Mesh ??= AvailableMsbElements.FirstOrDefault();
            MeshSubAttributes = new(Model.MeshSubAttributes.Select((msa) => MeshSubAttributeViewModel.GetNewMeshSubAttributeViewModel(msa, meshScene)));
            MeshSubAttributes.CollectionChanged += MeshSubAttributes_CollectionChanged;
        }

        public void RefreshMeshScene(MsbScene newMeshScene)
        {
            RefreshAvailableMsbElements(newMeshScene);
            RefreshMeshSubAttributesMeshScene(newMeshScene);
        }

        public void RefreshCollections()
        {
            for (int i = 0; i < MeshSubAttributes.Count; i++)
            {
                switch (MeshSubAttributes[i])
                {
                    case DamageSectionViewModel damageSectionViewModel:
                        damageSectionViewModel.RefreshAvailableEffects();
                        damageSectionViewModel.RefreshAvailableMeshScenes();
                        break;
                    case EnginePortPlacementViewModel enginePortPlacementViewModel:
                        enginePortPlacementViewModel.RefreshAvailableEffects();
                        break;
                    case GunPlacementViewModel gunPlacementViewModel:
                        gunPlacementViewModel.RefreshAvailableWorldObjects();
                        break;
                    case PlayEffectViewModel playEffectViewModel:
                        playEffectViewModel.RefreshAvailableEffects();
                        break;
                    case WakePlacementViewModel wakePlacementViewModel:
                        wakePlacementViewModel.RefreshAvailableEffects();
                        break;
                }
            }
        }

        public void RefreshAvailableEffects()
        {
            for (int i = 0; i < MeshSubAttributes.Count; i++)
            {
                switch (MeshSubAttributes[i])
                {
                    case DamageSectionViewModel damageSectionViewModel:
                        damageSectionViewModel.RefreshAvailableEffects();
                        break;
                    case EnginePortPlacementViewModel enginePortPlacementViewModel:
                        enginePortPlacementViewModel.RefreshAvailableEffects();
                        break;
                    case PlayEffectViewModel playEffectViewModel:
                        playEffectViewModel.RefreshAvailableEffects();
                        break;
                    case WakePlacementViewModel wakePlacementViewModel:
                        wakePlacementViewModel.RefreshAvailableEffects();
                        break;
                }
            }
        }

        public void RefreshAvailableMeshScenes()
        {
            for (int i = 0; i < MeshSubAttributes.Count; i++)
            {
                switch (MeshSubAttributes[i])
                {
                    case DamageSectionViewModel damageSectionViewModel:
                        damageSectionViewModel.RefreshAvailableMeshScenes();
                        break;
                }
            }
        }

        public void RefreshAvailableWorldObjects()
        {
            for (int i = 0; i < MeshSubAttributes.Count; i++)
            {
                switch (MeshSubAttributes[i])
                {
                    case GunPlacementViewModel gunPlacementViewModel:
                        gunPlacementViewModel.RefreshAvailableWorldObjects();
                        break;
                }
            }
        }

        [RelayCommand]
        private void OnAddMeshSubAttribute()
        {
            MeshSubAttributes.Add(new BoardingEffectPointViewModel(new()));
        }

        private void MeshSubAttributes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MeshSubAttributeViewModel)e.NewItems[i];
                        Model.MeshSubAttributes.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                        Model.MeshSubAttributes.RemoveAt(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (MeshSubAttributeViewModel)e.NewItems[i];
                        Model.MeshSubAttributes[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = Model.MeshSubAttributes[e.OldStartingIndex];

                    Model.MeshSubAttributes.RemoveAt(e.OldStartingIndex);
                    Model.MeshSubAttributes.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    Model.MeshSubAttributes.Clear();
                    break;
            }
        }

        private void RefreshAvailableMsbElements(MsbScene newMeshScene)
        {
            this.meshScene = newMeshScene;
            var mesh = Model.Mesh;
            OnPropertyChanged(nameof(AvailableMsbElements));
            var newMesh = AvailableMsbElements.FirstOrDefault((m) => m.Name.Equals(mesh?.Name));
            Mesh = newMesh ?? AvailableMsbElements.FirstOrDefault(); // Try to get an element with the same name
        }
        
        
        private void RefreshMeshSubAttributesMeshScene(MsbScene newMeshScene)
        {
            for (int i = 0; i < MeshSubAttributes.Count; i++)
            {
                var meshSubAttribute = MeshSubAttributes[i];
                // Refresh adjacent list for damage section attributes
                if (meshSubAttribute is DamageSectionViewModel damageSectionViewModel)
                    damageSectionViewModel.RefreshAvailableAdjacentElements(newMeshScene, true);
                // Refresh animation list for dock point attributes
                else if (meshSubAttribute is DockPointViewModel dockPointViewModel)
                    dockPointViewModel.RefreshAvailableAnimations(newMeshScene.MsbAnimations);
            }
        }

        partial void OnSelectedMeshSubAttributeChanged(MeshSubAttributeViewModel? value)
        {
            updateSelectedMeshSubAttributeOnTypeChanged = false;
            SelectedMeshSubAttributeType = value switch
            {
                BoardingEffectPointViewModel => Enums.MeshSubAttribute.BoardingEffectPoint,
                CloakingEffectPointViewModel => Enums.MeshSubAttribute.CloakingEffectPoint,
                DamageSectionViewModel => Enums.MeshSubAttribute.DamageSection,
                DockPointViewModel => Enums.MeshSubAttribute.DockPoint,
                EnginePortPlacementViewModel => Enums.MeshSubAttribute.EnginePortPlacement,
                FlagAttachmentPointViewModel => Enums.MeshSubAttribute.FlagAttachmentPoint,
                FullyCloakedEffectPointViewModel => Enums.MeshSubAttribute.FullyCloakedEffectPoint,
                GunMuzzlePlacementViewModel => Enums.MeshSubAttribute.GunMuzzlePlacement,
                GunPlacementViewModel => Enums.MeshSubAttribute.GunPlacement,
                GunVerticalPivotPlacementViewModel => Enums.MeshSubAttribute.GunVerticalPivotPlacement,
                MeshHitPointsViewModel => Enums.MeshSubAttribute.MeshHitPoints,
                PlayEffectViewModel => Enums.MeshSubAttribute.PlayEffect,
                TorpedoHomingPointViewModel => Enums.MeshSubAttribute.TorpedoHomingPoint,
                ToweePointViewModel => Enums.MeshSubAttribute.ToweePoint,
                TowerPointViewModel => Enums.MeshSubAttribute.TowerPoint,
                VolcanoSmokeViewModel => Enums.MeshSubAttribute.VolcanoSmoke,
                WakePlacementViewModel => Enums.MeshSubAttribute.WakePlacement,
                _ => Enums.MeshSubAttribute.BoardingEffectPoint,
            };
            updateSelectedMeshSubAttributeOnTypeChanged = true;
        }

        partial void OnSelectedMeshSubAttributeTypeChanged(Enums.MeshSubAttribute value)
        {
            if (updateSelectedMeshSubAttributeOnTypeChanged && SelectedMeshSubAttributeIndex > -1 && SelectedMeshSubAttributeIndex < MeshSubAttributes.Count)
            {
                var previousSelectedMeshSubAttributeIndex = SelectedMeshSubAttributeIndex;
                MeshSubAttributes[SelectedMeshSubAttributeIndex] = value switch
                {
                    Enums.MeshSubAttribute.BoardingEffectPoint => new BoardingEffectPointViewModel(new()),
                    Enums.MeshSubAttribute.CloakingEffectPoint => new CloakingEffectPointViewModel(new()),
                    Enums.MeshSubAttribute.DamageSection => new DamageSectionViewModel(new(), meshScene),
                    Enums.MeshSubAttribute.DockPoint => new DockPointViewModel(new(), meshScene.MsbAnimations),
                    Enums.MeshSubAttribute.EnginePortPlacement => new EnginePortPlacementViewModel(new()),
                    Enums.MeshSubAttribute.FlagAttachmentPoint => new FlagAttachmentPointViewModel(new()),
                    Enums.MeshSubAttribute.FullyCloakedEffectPoint => new FullyCloakedEffectPointViewModel(new()),
                    Enums.MeshSubAttribute.GunMuzzlePlacement => new GunMuzzlePlacementViewModel(new()),
                    Enums.MeshSubAttribute.GunPlacement => new GunPlacementViewModel(new()),
                    Enums.MeshSubAttribute.GunVerticalPivotPlacement => new GunVerticalPivotPlacementViewModel(new()),
                    Enums.MeshSubAttribute.MeshHitPoints => new MeshHitPointsViewModel(new()),
                    Enums.MeshSubAttribute.PlayEffect => new PlayEffectViewModel(new()),
                    Enums.MeshSubAttribute.TorpedoHomingPoint => new TorpedoHomingPointViewModel(new()),
                    Enums.MeshSubAttribute.ToweePoint => new ToweePointViewModel(new()),
                    Enums.MeshSubAttribute.TowerPoint => new TowerPointViewModel(new()),
                    Enums.MeshSubAttribute.VolcanoSmoke => new VolcanoSmokeViewModel(new()),
                    Enums.MeshSubAttribute.WakePlacement => new WakePlacementViewModel(new()),
                    _ => new BoardingEffectPointViewModel(new()),
                };
                SelectedMeshSubAttributeIndex = previousSelectedMeshSubAttributeIndex;
            }
        }

        public override string ToString()
        {
            return Model.MeshName;
        }
    }
}
