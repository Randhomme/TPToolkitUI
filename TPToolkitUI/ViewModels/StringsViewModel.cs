using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;
using TPToolkitLib.Strings;
using TPToolkitLib.Tools;
using TPToolkitUI.Services;
using TPToolkitUI.ViewModels.Strings;

namespace TPToolkitUI.ViewModels
{
    public partial class StringsViewModel : ObservableObject
    {
        private readonly IDialogService dialogService;
        private readonly AppSettings settings;
        private IList<GameHeaderStrings> gameHeaderStringsToBeAdded = [];

        public ObservableCollection<GameHeaderStringsViewModel> VanillaGameHeaderStrings { get; } = [];
        public ObservableCollection<GameHeaderStringsViewModel> CustomGameHeaderStrings { get; } = [];

        public StringsViewModel(IDialogService dialogService, AppSettings settings)
        {
            this.dialogService = dialogService;
            this.settings = settings;
        }

        [RelayCommand]
        private void OnImportGameStrings()
        {
            var translationTxtFilePath = dialogService.BrowseFileImport("Select a translation file", "Text file (.txt)|*.txt", ".txt", settings.LastTranslationImportDirectory);
            if (!string.IsNullOrWhiteSpace(translationTxtFilePath))
            {
                settings.LastTranslationImportDirectory = Path.GetDirectoryName(translationTxtFilePath);
                var gameHeadersDirectory = dialogService.BrowseDirectoryImport("Select the directory containing game header files", settings.LastGameHeadersImportDirectory);
                if (!string.IsNullOrWhiteSpace(gameHeadersDirectory))
                {
                    settings.LastGameHeadersImportDirectory = gameHeadersDirectory;
                    ClearGameHeaderStrings();
                    dialogService.StartAsyncWorkWithProgress((p, l) => ImportGameStrings(translationTxtFilePath, gameHeadersDirectory, p, l), true, true);
                    UpdateObservableCollectionsOnImport();
                }
            }
        }

        [RelayCommand]
        private void OnExportTranslationTxtFile()
        {
            var translationTxtFilePath = dialogService.BrowseFileExport("Save your translation file", "Text file (.txt)|*.txt", ".txt", settings.LastTranslationExportDirectory);
            if (!string.IsNullOrWhiteSpace(translationTxtFilePath))
            {
                settings.LastTranslationExportDirectory = Path.GetDirectoryName(translationTxtFilePath);
                dialogService.StartAsyncWorkWithProgress((p, l) => ExportTranslationTxtFile(translationTxtFilePath, p, l), true, true);
            }
        }

        [RelayCommand]
        private void OnExportGameHeaderFiles()
        {
            var gameHeadersDirectory = dialogService.BrowseDirectoryExport("Select the directory to save your game header files", settings.LastGameHeadersExportDirectory);
            if (!string.IsNullOrWhiteSpace(gameHeadersDirectory))
            {
                settings.LastGameHeadersExportDirectory = gameHeadersDirectory;
                dialogService.StartAsyncWorkWithProgress((p, l) => ExportGameHeaderFiles(gameHeadersDirectory, p, l), true, true);
            }
        }

        [RelayCommand]
        private void OnAddGameHeaderStrings()
        {
            CustomGameHeaderStrings.Add(new());
        }

        private void ImportGameStrings(string translationTxtFilePath, string gameHeadersDirectory, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Importing game strings ...");
            try
            {
                var dictionnary = StringsTool.LoadBaseStrings(translationTxtFilePath);
                gameHeaderStringsToBeAdded = StringsTool.LoadGameHeaderFiles(gameHeadersDirectory, dictionnary);
                progress.Report("Game strings successfully imported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to import game strings");
            }
        }

        private void ExportTranslationTxtFile(string translationTxtFilePath, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Exporting translation file ...");
            try
            {
                var gameHeaderStrings = VanillaGameHeaderStrings.Select((g) => g.GetModel()).Concat(CustomGameHeaderStrings.Select((g) => g.GetModel()));
                StringsTool.ExportTranslationTxtFile(gameHeaderStrings, translationTxtFilePath);
                progress.Report("Translation file successfully exported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to export translation file");
            }
        }

        private void ExportGameHeaderFiles(string gameHeaderFilesDirectory, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Exporting game header files ...");
            try
            {
                var gameHeaderStrings = VanillaGameHeaderStrings.Select((g) => g.GetModel()).Concat(CustomGameHeaderStrings.Select((g) => g.GetModel()));
                StringsTool.ExportGameHeaderFiles(gameHeaderStrings, gameHeaderFilesDirectory);
                progress.Report("Game header files successfully exported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to export game header files");
            }
        }

        private void UpdateObservableCollectionsOnImport()
        {
            for (int i = 0; i < gameHeaderStringsToBeAdded.Count; i++)
            {
                var ghs = gameHeaderStringsToBeAdded[i];
                IList<TranslationKeyValuePairViewModel> vanillaStrings = [];
                IList<TranslationKeyValuePairViewModel> customStrings = [];
                foreach (var kvp in ghs.Strings)
                {
                    if (StringsTool.IsVanillaKey(kvp.Key))
                        vanillaStrings.Add(new(kvp.Key, kvp.Value));
                    else
                        customStrings.Add(new(kvp.Key, kvp.Value));
                }
                if (vanillaStrings.Count > 0)
                    VanillaGameHeaderStrings.Add(new(ghs.GameHeaderFileName, vanillaStrings) { IsReadOnly = true });
                if (customStrings.Count > 0)
                    CustomGameHeaderStrings.Add(new(ghs.GameHeaderFileName, customStrings));
            }
        }

        private void ClearGameHeaderStrings()
        {
            VanillaGameHeaderStrings.Clear();
            CustomGameHeaderStrings.Clear();
        }
    }
}
