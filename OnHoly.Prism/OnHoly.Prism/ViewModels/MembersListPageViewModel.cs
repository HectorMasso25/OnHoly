using Newtonsoft.Json;
using OnHoly.Common.Helpers;
using OnHoly.Common.Responses;
using OnHoly.Common.Services;
using OnHoly.Prism.Helpers;
using Prism.Commands;
using Prism.Navigation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Xamarin.Essentials;


namespace OnHoly.Prism.ViewModels
{
    public class MembersListPageViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IApiService _apiService;
        private UserResponse _user;
        private ObservableCollection<UserResponse> _members;
        private bool _isRunning;
        private string _search;
        private List<UserResponse> _myMembers;
        private DelegateCommand _searchCommand;

        public MembersListPageViewModel(INavigationService navigationService, IApiService apiService)
            : base(navigationService)
        {
            _navigationService = navigationService;
            _apiService = apiService;
            TokenResponse token = JsonConvert.DeserializeObject<TokenResponse>(Settings.Token);
            User = token.User;
            Title = Languages.Members;
            LoadMembersAsync();
        }

        public UserResponse User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        public DelegateCommand SearchCommand => _searchCommand ?? (_searchCommand = new DelegateCommand(ShowMembers));

        public string Search
        {
            get => _search; set
            {
                SetProperty(ref _search, value);
                ShowMembers();
            }
        }
        public bool IsRunning
        {
            get => _isRunning;
            set => SetProperty(ref _isRunning, value);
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
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ConnectionError, Languages.Accept);
                return;
            }
            IsRunning = true;
            string url = App.Current.Resources["UrlAPI"].ToString();
            Response response = await _apiService.GetListAsync<UserResponse>(url, "/api", "/Account/UsersList");
            IsRunning = false;
            if (!response.IsSuccess)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, response.Message, Languages.Accept);
                return;
            }

            _myMembers = (List<UserResponse>)response.Result;
            ShowMembers();

        }
        private void ShowMembers()
        {
            if (string.IsNullOrEmpty(Search))
            {
                Members = new ObservableCollection<UserResponse>(_myMembers.Where(u=>u.Church.Id.ToString() == User.Church.Id.ToString()));
            }
            else
            {
                Members = new ObservableCollection<UserResponse>(_myMembers.Where(u => u.FirstName.ToLower().Contains(Search.ToLower())));
            }
        }
    }
}
