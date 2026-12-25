namespace TPToolkitUI.Services.Implementations
{
    public class CopyPasteService : ICopyPasteService
    {
        private object? clipboard;

        public event EventHandler? ClipboardChanged;

        public void Copy<T>(IEnumerable<T> values) where T : ICopyable<T>
        {
            if (values is null)
                throw new ArgumentNullException(nameof(values));
            clipboard = values.Select(value => value.Copy()).ToArray();
            ClipboardChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanPaste<T>() where T : ICopyable<T>
        {
            return clipboard is T[] values && values.Length > 0;
        }

        public IEnumerable<T> Paste<T>() where T : ICopyable<T>
        {
            return clipboard is T[] values ? [.. values] : Array.Empty<T>();
        }
    }
}
