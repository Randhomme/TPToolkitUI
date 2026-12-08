using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using TPToolkitLib.Strings;
using TPToolkitUI.CustomAttributes;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public partial class GameHeaderStringsViewModel : CustomObservableValidator
    {
        [Required(ErrorMessage = "GameHeaderFileName cannot be null.", AllowEmptyStrings = true)]
        [FileName(ErrorMessage = "GameHeaderFileName needs to be a valid file name.")]
        public string GameHeaderFileName
        {
            get;
            set => SetAndValidateProperty(ref field, value);
        }

        [ObservableProperty]
        public partial bool IsReadOnly { get; set; }

        public ObservableCollection<TranslationKeyValuePairViewModel> TranslationKeyValuePairs { get; }

        public GameHeaderStringsViewModel()
        {
            GameHeaderFileName = "NEWSECTION_GameStrings";
            TranslationKeyValuePairs = [];
        }

        public GameHeaderStringsViewModel(GameHeaderStrings model)
        {
            GameHeaderFileName = model.GameHeaderFileName;
            TranslationKeyValuePairs = new(model.Strings.Select((kvp) => new TranslationKeyValuePairViewModel(kvp.Key, kvp.Value)));
        }

        public GameHeaderStringsViewModel(string gameHeaderFileName, IEnumerable<TranslationKeyValuePairViewModel> translationKeyValuePairs)
        {
            GameHeaderFileName = gameHeaderFileName;
            TranslationKeyValuePairs = new(translationKeyValuePairs);
        }

        public GameHeaderStrings GetModel()
        {
            var model = new GameHeaderStrings() { GameHeaderFileName = GameHeaderFileName };
            for (int i = 0; i < TranslationKeyValuePairs.Count; i++)
            {
                var kvp = TranslationKeyValuePairs[i];
                model.Strings[kvp.ID] = kvp.Translation;
            }
            return model;
        }

        [RelayCommand]
        private void OnAddTranslationKeyValuePair()
        {
            var sectionName = GameHeaderFileName;
            if (sectionName.EndsWith("_GameStrings"))
                sectionName = sectionName.Substring(0, sectionName.Length - 12);
            TranslationKeyValuePairs.Add(new($"IDGS_{sectionName}_NEWKEY", null));
        }

        public override string ToString()
        {
            return GameHeaderFileName;
        }
    }
}
