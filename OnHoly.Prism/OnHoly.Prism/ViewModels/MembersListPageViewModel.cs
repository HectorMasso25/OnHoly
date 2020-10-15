using OnHoly.Common.Responses;
using OnHoly.Common.Services;
using Prism.Navigation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Essentials;


namespace OnHoly.Prism.ViewModels
{
    public class MembersListPageViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService; 
        private readonly IApiService _apiService; 
        private ObservableCollection<UserResponse> _members; 
        public MembersListPageViewModel(INavigationService navigationService, IApiService apiService) 
            : base(navigationService)
        {
                    _navigationService = navigationService;
                   _apiService = apiService; 
                    Title = "Members"; 
                    LoadMembersAsync();
        }
        public ObservableCollection<UserResponse> Members 
        { 
            get => _members; 
            set => SetProperty(ref _members, value); 
        }
        private async void LoadMembersAsync() 
        { 
            if (Connectivity.NetworkAccess != NetworkAccess.Internet) 
            { 
                await App.Current.MainPage.DisplayAlert("Error", "Check the internet connection.", "Accept"); 
                return; 
            } 
            string url = App.Current.Resources["UrlAPI"].ToString(); 
            Response response = await _apiService.GetListAsync<UserResponse>(url, "/api", "/Account/UsersList");
            
            if (!response.IsSuccess) 
            { 
                await App.Current.MainPage.DisplayAlert("Error", response.Message, "Accept"); 
                return; 
            } 
            
            List<UserResponse> myMembers = (List<UserResponse>)response.Result; 
            Members = new ObservableCollection<UserResponse>(myMembers); 
        }
    }
}
