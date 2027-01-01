namespace exoplanet_web_app.Services
{
    public class MainLayoutService {
        private string _title = "Exoplanet Query App";

        public string Title {
            get => _title;
            set {
                if (_title != value) {
                    _title = value;
                    NotifyStateChanged();
                }
            }
        }

        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
