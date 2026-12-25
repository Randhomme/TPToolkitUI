using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;
using TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories
{
    public abstract partial class MeshSubAttributeViewModel(MeshSubAttribute model) : CustomObservableValidator, ICopyable<MeshSubAttributeViewModel>
    {
        public MeshSubAttribute Model { get; private set; } = model;

        public string DescriptorName
        {
            get => Model.DescriptorName;
            set => SetAndValidateProperty(Model.DescriptorName, value, Model, (m, s) => m.DescriptorName = s);
        }

        public override string ToString()
        {
            return Model.GetType().Name;
        }

        public static MeshSubAttributeViewModel GetNewMeshSubAttributeViewModel(ICopyPasteService copyPasteService, MeshSubAttribute model, MsbScene meshScene)
        {
            return model switch
            {
                BoardingEffectPoint boardingEffectPoint => new BoardingEffectPointViewModel(boardingEffectPoint),
                CloakingEffectPoint cloakingEffectPoint => new CloakingEffectPointViewModel(cloakingEffectPoint),
                DamageSection damageSection => new DamageSectionViewModel(copyPasteService, damageSection, meshScene)
                {
                    HasDebrisMeshScene = damageSection.DebrisMsbScene != null,
                },
                DockPoint dockPoint => new DockPointViewModel(dockPoint, meshScene.MsbAnimations)
                {
                    HasAnimation = dockPoint.Animation != null,
                },
                EnginePortPlacement enginePortPlacement => new EnginePortPlacementViewModel(enginePortPlacement),
                FlagAttachmentPoint flagAttachmentPoint => new FlagAttachmentPointViewModel(flagAttachmentPoint),
                FullyCloakedEffectPoint fullyCloakedEffectPoint => new FullyCloakedEffectPointViewModel(fullyCloakedEffectPoint),
                GunMuzzlePlacement gunMuzzlePlacement => new GunMuzzlePlacementViewModel(gunMuzzlePlacement),
                GunPlacement gunPlacement => new GunPlacementViewModel(gunPlacement),
                GunVerticalPivotPlacement gunVerticalPivotPlacement => new GunVerticalPivotPlacementViewModel(gunVerticalPivotPlacement),
                MeshHitPoints meshHitPoints => new MeshHitPointsViewModel(meshHitPoints),
                PlayEffect playEffect => new PlayEffectViewModel(playEffect),
                TorpedoHomingPoint torpedoHomingPoint => new TorpedoHomingPointViewModel(torpedoHomingPoint),
                ToweePoint toweePoint => new ToweePointViewModel(toweePoint),
                TowerPoint towerPoint => new TowerPointViewModel(towerPoint),
                VolcanoSmoke volcanoSmoke => new VolcanoSmokeViewModel(volcanoSmoke),
                WakePlacement wakePlacement => new WakePlacementViewModel(wakePlacement),
                _ => new BoardingEffectPointViewModel(new()),
            };
        }

        public abstract MeshSubAttributeViewModel Copy();
    }

    public abstract class MeshSubAttributePropertiesBaseViewModel<T>(T model) : MeshSubAttributeViewModel(model) where T : MeshSubAttribute
    {
        public new T Model { get; } = model;
    }
}
