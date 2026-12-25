namespace TPToolkitUI.Services
{
    public interface ICopyable<T>
    {
        T Copy();
    }

    public interface ICopyPasteService
    {
        event EventHandler? ClipboardChanged;

        public void Copy<T>(IEnumerable<T> values) where T : ICopyable<T>;
        public bool CanPaste<T>() where T : ICopyable<T>;
        public IEnumerable<T> Paste<T>() where T : ICopyable<T>;
    }
}
