using System.Collections.ObjectModel;
using TPToolkitLib.Strings;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public class GameHeaderStringsViewModel : CustomObservableValidator
    {
        public GameHeaderStrings Model { get; }

        public string GameHeaderFileName
        {
            get => Model.GameHeaderFileName;
            set => SetAndValidateProperty(Model.GameHeaderFileName, value, Model, (m, s) => m.GameHeaderFileName = s);
        }

        public ObservableCollection<TranslationKeyValuePairViewModel> TranslationKeyValuePairs { get; }

        public GameHeaderStringsViewModel(GameHeaderStrings model)
        {
            Model = model;
            TranslationKeyValuePairs = new(model.Strings.Select((kvp) => new TranslationKeyValuePairViewModel(kvp.Key, kvp.Value)));
        }

        public override string ToString()
        {
            return GameHeaderFileName;
        }
    }
}
