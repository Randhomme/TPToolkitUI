using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Data;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.MeshScene.Enums;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;
using TPToolkitUI.CustomAttributes;
using TPToolkitUI.Services;
namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories
{
    public partial class RenderEntityFactoryViewModel : RenderEntityDefinitionViewModel<RenderEntityFactory>
    {
        private readonly IDialogService dialogService;

        public bool Distant
        {
            get => Model.Distant;
            set => SetAndValidateProperty(Model.Distant, value, Model, (m, b) => m.Distant = b);
        }

        public bool Visible
        {
            get => Model.Visible;
            set => SetAndValidateProperty(Model.Visible, value, Model, (m, b) => m.Visible = b);
        }

        public MsbScene MeshScene
        {
            get => Model.MeshScene;
            set
            {
                SetAndValidateProperty(Model.MeshScene, value, Model, (m, ms) => m.MeshScene = ms);
                if (value != null)
                {
                    for (int i = 0; i < MeshAttributes.Count; i++)
                    {
                        MeshAttributes[i].RefreshMeshScene(value);
                    }
                }
            }
        }

        public ObservableCollection<MeshAttributeViewModel> MeshAttributes { get; }

        [Float]
        public string RotationSpeed
        {
            get => Model.RotationSpeed.ToString("F6");
            set => SetAndValidateProperty(Model.RotationSpeed.ToString(), value, Model, (m, s) => m.RotationSpeed = float.Parse(s));
        }

        public IEnumerable<MsbScene> MeshScenes { get => AppSettings.MeshScenes; }

        public RenderEntityFactoryViewModel(IDialogService dialogService, RenderEntityFactory model) : base(model)
        {
            this.dialogService = dialogService;
            MeshAttributes = new(model.MeshAttributes.Select((meshAttribute) => new MeshAttributeViewModel(meshAttribute, MeshScene)));
            MeshAttributes.CollectionChanged += MeshAttributes_CollectionChanged;
        }

        public void RefreshCollections()
        {
            for (int i = 0; i < MeshAttributes.Count; i++)
            {
                MeshAttributes[i].RefreshCollections();
            }
        }

        public void RefreshAvailableEffects()
        {
            for (int i = 0; i < MeshAttributes.Count; i++)
            {
                MeshAttributes[i].RefreshAvailableEffects();
            }
        }

        public void RefreshAvailableMeshScenes()
        {
            var meshScene = MeshScene;
            CollectionViewSource.GetDefaultView(MeshScenes).Refresh();
            MeshScene = MeshScenes.FirstOrDefault((msbScene)=>msbScene.Name.Equals(meshScene.Name, StringComparison.OrdinalIgnoreCase)) ?? MsbScene.None;
            for (int i = 0; i < MeshAttributes.Count; i++)
            {
                MeshAttributes[i].RefreshAvailableMeshScenes();
            }
        }

        public void RefreshAvailableWorldObjects()
        {
            for (int i = 0; i < MeshAttributes.Count; i++)
            {
                MeshAttributes[i].RefreshAvailableWorldObjects();
            }
        }

        [RelayCommand]
        private void OnAddMeshAttribute()
        {
            MeshAttributes.Add(new(new(string.Empty), MeshScene));
        }

        [RelayCommand]
        private void OnGenerateMeshAttributesFromMeshScene()
        {
            if (dialogService.DisplayWarningWithConfirm("Continue ?", "The current mesh attributes will be cleared.\nContinue ?"))
            {
                MeshAttributes.Clear();
                for (int i = 0; i < MeshScene.MsbNodes.Count; i++)
                {
                    var node = MeshScene.MsbNodes[i];
                    if (node.MsbAttributes.Count > 0)
                    {
                        var meshAttribute = new MeshAttribute(node.Name) { Mesh = node };
                        for (int j = 0; j < node.MsbAttributes.Count; j++)
                        {
                            var msbAttribute = node.MsbAttributes[j];
                            meshAttribute.MeshSubAttributes.Add(GetMeshSubAttributeFromMsbAttribute(msbAttribute));
                        }
                        MeshAttributes.Add(new(meshAttribute, MeshScene));
                    }
                }
                for (int i = 0; i < MeshScene.MsbMeshes.Count; i++)
                {
                    var mesh = MeshScene.MsbMeshes[i];
                    if (mesh.MsbAttributes.Count > 0)
                    {
                        var meshAttribute = new MeshAttribute(mesh.Name) { Mesh = mesh };
                        for (int j = 0; j < mesh.MsbAttributes.Count; j++)
                        {
                            var msbAttribute = mesh.MsbAttributes[j];
                            meshAttribute.MeshSubAttributes.Add(GetMeshSubAttributeFromMsbAttribute(msbAttribute));
                        }
                        MeshAttributes.Add(new(meshAttribute, MeshScene));
                    }
                }
            }
        }

        private MeshSubAttribute GetMeshSubAttributeFromMsbAttribute(MsbAttribute msbAttribute)
        {
            MeshSubAttribute meshSubAttribute = msbAttribute.AttributeName switch
            {
                AttributeName.BoardingEffectPoint => new BoardingEffectPoint(),
                AttributeName.CloakingEffectPoint => new CloakingEffectPoint(),
                AttributeName.DamageSection => new DamageSection(),
                AttributeName.DockPoint => new DockPoint(),
                AttributeName.EnginePortPlacement => new EnginePortPlacement(),
                AttributeName.FlagAttachmentPoint => new FlagAttachmentPoint(),
                AttributeName.FullyCloakedEffectPoint => new FullyCloakedEffectPoint(),
                AttributeName.GunMuzzlePlacement => new GunMuzzlePlacement(),
                AttributeName.GunPlacement => new GunPlacement(),
                AttributeName.GunVerticalPivotPlacement => new GunVerticalPivotPlacement(),
                AttributeName.MeshHitPoints => new MeshHitPoints(),
                AttributeName.PlayEffect => new PlayEffect(),
                AttributeName.TorpedoHomingPoint => new TorpedoHomingPoint(),
                AttributeName.ToweePoint => new ToweePoint(),
                AttributeName.TowerPoint => new TowerPoint(),
                AttributeName.VolcanoSmoke => new VolcanoSmoke(),
                AttributeName.WakePlacement => new WakePlacement(),
                _ => new BoardingEffectPoint(),
            };
            meshSubAttribute.DescriptorName = msbAttribute.DescriptorName;
            return meshSubAttribute;
        }

        private void MeshAttributes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var newItem = (MeshAttributeViewModel)e.NewItems[i];
                        Model.MeshAttributes.Insert(e.NewStartingIndex + i, newItem.Model);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    for (int i = 0; i < e.OldItems.Count; i++)
                        Model.MeshAttributes.RemoveAt(e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (MeshAttributeViewModel)e.NewItems[i];
                        Model.MeshAttributes[e.NewStartingIndex + i] = item.Model;
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    var item1 = Model.MeshAttributes[e.OldStartingIndex];

                    Model.MeshAttributes.RemoveAt(e.OldStartingIndex);
                    Model.MeshAttributes.Insert(e.NewStartingIndex, item1);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    Model.MeshAttributes.Clear();
                    break;
            }
        }
    }
}
