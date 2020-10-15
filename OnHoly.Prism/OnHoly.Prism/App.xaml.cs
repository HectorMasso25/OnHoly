using Prism;
using Prism.Ioc;
using OnHoly.Prism.ViewModels;
using OnHoly.Prism.Views;
using Xamarin.Essentials.Interfaces;
using Xamarin.Essentials.Implementation;
using Xamarin.Forms;
using OnHoly.Common.Services;
using Syncfusion.Licensing;

namespace OnHoly.Prism
{
    public partial class App
    {
        public App(IPlatformInitializer initializer)
            : base(initializer)
        {
        }

        protected override async void OnInitialized()
        {
            SyncfusionLicenseProvider.RegisterLicense("MzM1Njg3QDMxMzgyZTMzMmUzMGFTUHY1eUpocnRiQnR3QmIyU292QzRuNHk4N3ZBMjh4TWNqWUZ2SGhIeG89");
            InitializeComponent();

            await NavigationService.NavigateAsync("NavigationPage/MembersListPage");
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IAppInfo, AppInfoImplementation>();
            containerRegistry.Register<IApiService, ApiService>();
            containerRegistry.RegisterForNavigation<NavigationPage>();
            containerRegistry.RegisterForNavigation<MainPage, MainPageViewModel>();
            containerRegistry.RegisterForNavigation<MembersListPage, MembersListPageViewModel>();
        }
    }
}
