using System.Diagnostics;
using System.Reflection;
using System.Windows;
using TPToolkitUI.Dialogs;

namespace TPToolkitUI
{
    /// <summary>
    /// Interaction logic for AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : DialogWindow
    {
        public AboutWindow(Window owner) : base(owner)
        {
            InitializeComponent();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            VersionTextBlock.Text = $"{version.Major}.{version.Minor}.{version.Build}";
        }

        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });
            e.Handled = true;
        }
    }
}
