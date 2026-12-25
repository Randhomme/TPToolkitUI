using System.Windows.Data;
using TPToolkitLib.WorldObject.Definitions.RenderEntityFactories.RenderEntityFactoryClasses.MeshAttributes;

namespace TPToolkitUI.ViewModels.WorldObject.RenderEntityFactories.MeshSubAttributes
{
    public class EnginePortPlacementViewModel(EnginePortPlacement model) : MeshSubAttributePropertiesBaseViewModel<EnginePortPlacement>(model)
    {
        public string EffectName
        {
            get => Model.EffectName;
            set => SetAndValidateProperty(Model.EffectName, value, Model, (m, s) => m.EffectName = s);
        }

        public IEnumerable<string> Effects { get => AppSettings.Effects; }

        public void RefreshAvailableEffects()
        {
            var effectName = EffectName;
            CollectionViewSource.GetDefaultView(Effects).Refresh();
            EffectName = Effects.FirstOrDefault((s) => s.Equals(effectName, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
        }

        public override MeshSubAttributeViewModel Copy()
        {
            var model = new EnginePortPlacement()
            {
                DescriptorName = Model.DescriptorName,
                EffectName = Model.EffectName,
            };
            return new EnginePortPlacementViewModel(model);
        }
    }
}
