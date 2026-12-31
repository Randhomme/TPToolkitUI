using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using TPToolkitLib.Strings;
using TPToolkitUI.CustomAttributes;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public partial class GameHeaderStringsViewModel : CustomObservableValidator, ICopyable<GameHeaderStringsViewModel>
    {
        private readonly ICopyPasteService copyPasteService;
        private bool isActive;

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
        public ObservableCollection<TranslationKeyValuePairViewModel> SelectedTranslationKeyValuePairs { get; } = [];

        public GameHeaderStringsViewModel(ICopyPasteService copyPasteService, string gameHeaderFileName)
        {
            this.copyPasteService = copyPasteService;
            GameHeaderFileName = gameHeaderFileName;
            TranslationKeyValuePairs = [];
        }

        public GameHeaderStringsViewModel(ICopyPasteService copyPasteService, string gameHeaderFileName, IEnumerable<TranslationKeyValuePairViewModel> translationKeyValuePairs)
        {
            this.copyPasteService = copyPasteService;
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

        [RelayCommand]
        private void OnCopySelectedTranslationKeyValuePairs()
        {
            copyPasteService.Copy(SelectedTranslationKeyValuePairs);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedTranslationKeyValuePairs))]
        private void OnPasteSelectedTranslationKeyValuePairs()
        {
            var pastedTkvps = copyPasteService.Paste<TranslationKeyValuePairViewModel>().ToArray();
            if (pastedTkvps.Length == 0)
                return;

            SelectedTranslationKeyValuePairs.Clear();
            foreach (var tkvp in pastedTkvps)
            {
                TranslationKeyValuePairs.Add(tkvp);
                SelectedTranslationKeyValuePairs.Add(tkvp);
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

        private bool CanPasteSelectedTranslationKeyValuePairs() => !IsReadOnly && copyPasteService.CanPaste<TranslationKeyValuePairViewModel>();

        private void CopyPasteService_ClipboardChanged(object? sender, EventArgs e)
        {
            PasteSelectedTranslationKeyValuePairsCommand.NotifyCanExecuteChanged();
        }

        partial void OnIsReadOnlyChanged(bool value)
        {
            PasteSelectedTranslationKeyValuePairsCommand.NotifyCanExecuteChanged();
        }

        public GameHeaderStringsViewModel Copy()
        {
            return new(copyPasteService, GameHeaderFileName, TranslationKeyValuePairs.Select((tkvp) => tkvp.Copy()));
        }

        public override string ToString()
        {
            return GameHeaderFileName;
        }
    }
}
