namespace TPToolkitUI.Services.Implementations
{
    public class CopyPasteService : ICopyPasteService
    {
        private object? clipboard;

        public void Copy<T>(IEnumerable<T> values) where T : ICopyable<T>
        {
            if (values is null)
                throw new ArgumentNullException(nameof(values));
            clipboard = values.Select(value => value.Copy()).ToArray();
        }

        public IEnumerable<T> Paste<T>() where T : ICopyable<T>
        {
            return clipboard is T[] values ? [.. values] : Array.Empty<T>();
        }
    }
}
