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

        public ObservableCollection<GameHeaderStringsViewModel> GameHeaderStrings { get; } = [];

        public StringsViewModel(IDialogService dialogService, AppSettings settings)
        {
            this.dialogService = dialogService;
            this.settings = settings;
        }

        [RelayCommand]
        private void OnImportGameStrings()
        {
            var translationTxtFile = dialogService.BrowseFileImport("Select a translation file", "Text file (.txt)|*.txt", ".txt", settings.LastTranslationImportDirectory);
            if (!string.IsNullOrWhiteSpace(translationTxtFile))
            {
                settings.LastTranslationImportDirectory = Path.GetDirectoryName(translationTxtFile);
                var gameHeadersDirectory = dialogService.BrowseDirectoryExport("Select the directory containing game header files", settings.LastGameHeadersImportDirectory);
                if (!string.IsNullOrWhiteSpace(gameHeadersDirectory))
                {
                    settings.LastGameHeadersImportDirectory = gameHeadersDirectory;
                    ClearGameHeaderStrings();
                    dialogService.StartAsyncWorkWithProgress((p, l) => ImportGameStrings(translationTxtFile, gameHeadersDirectory, p, l), true, true);
                    UpdateObservableCollectionsOnImport();
                }
            }
        }

        [RelayCommand]
        private void OnExportTranslationTxtFile()
        {

        }

        [RelayCommand]
        private void OnExportGameHeaderFiles()
        {

        }

        private void ImportGameStrings(string translationTxtFile, string gameHeadersDirectory, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Importing game strings ...");
            try
            {
                var dictionnary = StringsTool.LoadBaseStrings(translationTxtFile);
                gameHeaderStringsToBeAdded = StringsTool.LoadGameHeaderFiles(gameHeadersDirectory, dictionnary);
                progress.Report("Game strings successfully imported !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to import game strings");
            }
        }

        private void UpdateObservableCollectionsOnImport()
        {
            for (int i = 0; i < gameHeaderStringsToBeAdded.Count; i++)
            {
                GameHeaderStrings.Add(new(gameHeaderStringsToBeAdded[i]));
            }
        }

        private void ClearGameHeaderStrings()
        {
            GameHeaderStrings.Clear();
        }
    }
}
