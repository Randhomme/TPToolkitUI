using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public partial class TranslationKeyValuePairViewModel(string key, string? value) : CustomObservableValidator
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "The Key is required, and cannot be an empty string.")]
        public string Key
        {
            get;
            set => SetAndValidateProperty(ref field, value);
        } = key;

        [ObservableProperty]
        public partial string? Value { get; set; } = value;
    }
}
