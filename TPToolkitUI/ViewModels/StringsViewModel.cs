using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using TPToolkitLib.Strings;
using TPToolkitLib.Tools;
using TPToolkitUI.Services;
using TPToolkitUI.ViewModels.Strings;

namespace TPToolkitUI.ViewModels
{
    public partial class StringsViewModel : ObservableObject
    {
        private readonly ICopyPasteService copyPasteService;
        private readonly IDialogService dialogService;
        private readonly AppSettings settings;
        private IList<GameHeaderStrings>? gameHeaderStringsToBeAdded;
        private Dictionary<string, string>? stringsToBeMerged;
        private readonly HashSet<GameHeaderStringsViewModel> trackedGameHeaderStrings = [];

        public ObservableCollection<GameHeaderStringsViewModel> VanillaGameHeaderStrings { get; } = [];
        public ObservableCollection<GameHeaderStringsViewModel> CustomGameHeaderStrings { get; } = [];
        public ObservableCollection<GameHeaderStringsViewModel> SelectedVanillaGameHeaderStrings { get; } = [];
        public ObservableCollection<GameHeaderStringsViewModel> SelectedCustomGameHeaderStrings { get; } = [];

        public StringsViewModel(ICopyPasteService copyPasteService, IDialogService dialogService, AppSettings settings)
        {
            this.copyPasteService = copyPasteService;
            this.copyPasteService.ClipboardChanged += CopyPasteService_ClipboardChanged;
            this.dialogService = dialogService;
            this.settings = settings;
            VanillaGameHeaderStrings.CollectionChanged += GameHeaderStrings_CollectionChanged;
            CustomGameHeaderStrings.CollectionChanged += GameHeaderStrings_CollectionChanged;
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
        private void OnMergeTranslationTxtFile()
        {
            var translationTxtFilePath = dialogService.BrowseFileImport("Select a translation file", "Text file (.txt)|*.txt", ".txt", settings.LastTranslationImportDirectory);
            if (!string.IsNullOrWhiteSpace(translationTxtFilePath))
            {
                settings.LastTranslationImportDirectory = Path.GetDirectoryName(translationTxtFilePath);
                dialogService.StartAsyncWorkWithProgress((p, l) => MergeTranslationTxtFile(translationTxtFilePath, p, l), true, true);
                UpdateObservableCollectionsOnMergeTranslation();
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
            CustomGameHeaderStrings.Add(new(copyPasteService, $"NEWSECTION{CustomGameHeaderStrings.Count + 1}_GameStrings"));
        }

        [RelayCommand]
        private void OnCopySelectedVanillaGameHeaderStrings()
        {
            copyPasteService.Copy(SelectedVanillaGameHeaderStrings);
        }

        [RelayCommand]
        private void OnCopySelectedCustomGameHeaderStrings()
        {
            copyPasteService.Copy(SelectedCustomGameHeaderStrings);
        }

        [RelayCommand(CanExecute = nameof(CanPasteSelectedCustomGameHeaderStrings))]
        private void OnPasteSelectedCustomGameHeaderStrings()
        {
            var pastedGhs = copyPasteService.Paste<GameHeaderStringsViewModel>().ToArray();
            if (pastedGhs.Length == 0)
                return;

            SelectedCustomGameHeaderStrings.Clear();
            foreach (var gh in pastedGhs)
            {
                CustomGameHeaderStrings.Add(gh);
                SelectedCustomGameHeaderStrings.Add(gh);
            }
        }

        private bool CanPasteSelectedCustomGameHeaderStrings() => copyPasteService.CanPaste<GameHeaderStringsViewModel>();

        private void CopyPasteService_ClipboardChanged(object? sender, EventArgs e)
        {
            PasteSelectedCustomGameHeaderStringsCommand.NotifyCanExecuteChanged();
        }

        private void GameHeaderStrings_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (GameHeaderStringsViewModel item in e.NewItems)
                    {
                        if (trackedGameHeaderStrings.Add(item))
                            item.Activate();
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (GameHeaderStringsViewModel item in e.OldItems)
                    {
                        item.Deactivate();
                        trackedGameHeaderStrings.Remove(item);
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    foreach (GameHeaderStringsViewModel item in e.OldItems)
                    {
                        item.Deactivate();
                        trackedGameHeaderStrings.Remove(item);
                    }
                    foreach (GameHeaderStringsViewModel item in e.NewItems)
                    {
                        if (trackedGameHeaderStrings.Add(item))
                            item.Activate();
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    foreach (var item in trackedGameHeaderStrings)
                        item.Deactivate();
                    trackedGameHeaderStrings.Clear();
                    break;
            }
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

        private void MergeTranslationTxtFile(string translationTxtFilePath, IProgress<string> progress, IProgress<string> logs)
        {
            progress.Report("Merging translation ...");
            try
            {
                stringsToBeMerged = StringsTool.LoadBaseStrings(translationTxtFilePath);
                UpdateObservableCollectionsOnMergeTranslation(); // it's thread safe because it doesn't modify the collection, only the elements inside
                progress.Report("Translation successfully merged !");
            }
            catch (Exception ex)
            {
                logs.Report(ex.Message);
                progress.Report("Fail to merge translation");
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
            if (gameHeaderStringsToBeAdded != null)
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
                        VanillaGameHeaderStrings.Add(new(copyPasteService, ghs.GameHeaderFileName, vanillaStrings) { IsReadOnly = true });
                    if (customStrings.Count > 0)
                        CustomGameHeaderStrings.Add(new(copyPasteService, ghs.GameHeaderFileName, customStrings));
                }
                gameHeaderStringsToBeAdded.Clear();
            }
        }

        private void UpdateObservableCollectionsOnMergeTranslation()
        {
            if (stringsToBeMerged != null)
            {
                for (int i = 0; i < VanillaGameHeaderStrings.Count; i++)
                {
                    var ghs = VanillaGameHeaderStrings[i];
                    for (int j = 0; j < ghs.TranslationKeyValuePairs.Count; j++)
                    {
                        var kvp = ghs.TranslationKeyValuePairs[j];
                        if (stringsToBeMerged.TryGetValue(kvp.ID, out var newTranslation))
                            kvp.Translation = newTranslation;
                    }
                }
            }
        }

        private void ClearGameHeaderStrings()
        {
            VanillaGameHeaderStrings.Clear();
            CustomGameHeaderStrings.Clear();
        }
    }
}
