using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.Strings
{
    public partial class TranslationKeyValuePairViewModel(string id, string? translation) : CustomObservableValidator, ICopyable<TranslationKeyValuePairViewModel>
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "The ID is required, and cannot be an empty string.")]
        public string ID
        {
            get;
            set => SetAndValidateProperty(ref field, value);
        } = id;

        [ObservableProperty]
        public partial string? Translation { get; set; } = translation;

        public TranslationKeyValuePairViewModel Copy()
        {
            return new(ID, Translation);
        }
    }
}
