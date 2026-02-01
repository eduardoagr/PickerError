namespace PickerError {
    public partial class MainPage : ContentPage {
        int count = 0;

        public MainPage() {
            InitializeComponent();
        }

        private void OnApplyThemeClicked(object sender, EventArgs e) {
            if(ThemePicker.SelectedItem?.ToString() == "Dark")
                Application.Current.UserAppTheme = AppTheme.Dark;
            else
                Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}
