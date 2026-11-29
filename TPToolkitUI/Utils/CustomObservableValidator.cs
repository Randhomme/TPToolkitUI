using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace TPToolkitUI.Utils
{
    /// <summary>
    /// An observable validator that triggers exceptions instead of binding errors, using Validator.ValidateProperty and Validator.ValidateObject
    /// </summary>
    public class CustomObservableValidator : ObservableObject
    {
        protected void ValidateProperty<T>(T oldValue, T newValue, [CallerMemberName] string? propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
            {
                Validator.ValidateProperty(newValue, new(this) { MemberName = propertyName });
            }
        }

        public virtual void ValidateAllProperties()
        {
            CustomValidator.ValidateAllProperties(this);
        }

        protected void SetAndValidateProperty<T>(ref T field, T newValue, [CallerMemberName]string? propertyName = null)
        {
            ValidateProperty(field, newValue, propertyName);
            SetProperty(ref field, newValue, propertyName);
        }

        protected void SetAndValidateProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
        {
            ValidateProperty(oldValue, newValue, propertyName);
            SetProperty(oldValue, newValue, model, callback, propertyName);
        }
    }

    public static class CustomValidator
    {
        public static void ValidateAllProperties(object instance)
        {
            Validator.ValidateObject(instance, new(instance), true);
        }
    }
}
