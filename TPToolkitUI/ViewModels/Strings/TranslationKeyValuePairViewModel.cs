using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public partial class TranslationKeyValuePairViewModel(string key, string? value) : CustomObservableValidator
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "The ID is required, and cannot be an empty string.")]
        public string ID
        {
            get;
            set => SetAndValidateProperty(ref field, value);
        } = key;

        [ObservableProperty]
        public partial string? Translation { get; set; } = value;
    }
}
