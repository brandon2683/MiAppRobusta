using MiAppRobusta.ViewModels;

namespace MiAppRobusta
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _vm;

        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = vm;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _vm.Desuscribir();
        }
    }
}
