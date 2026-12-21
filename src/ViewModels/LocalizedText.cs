using CommunityToolkit.Mvvm.ComponentModel;

namespace SourceGit.ViewModels
{
    public class LocalizedText : ObservableObject
    {
        public LocalizedText(string key) => _key = key;

        public string Text => App.Text(_key);

        public void Refresh() => OnPropertyChanged(nameof(Text));

        private readonly string _key;
    }
}
