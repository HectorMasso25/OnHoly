
using Newtonsoft.Json;
using OnHoly.Common.Helpers;
using OnHoly.Common.Requests;
using OnHoly.Common.Responses;
using OnHoly.Common.Services;
using OnHoly.Prism.Helpers;
using OnHoly.Prism.Views;
using Plugin.Media;
using Plugin.Media.Abstractions;
using Prism.Commands;
using Prism.Navigation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace OnHoly.Prism.ViewModels
{
    public class ModifyUserPageViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IApiService _apiService;
        private readonly IFilesHelper _filesHelper;
        private ImageSource _image;
        private UserResponse _user;
        private ChurchResponse _church;
        private ObservableCollection<ChurchResponse> _churches;
        private DistrictResponse _district;
        private ObservableCollection<DistrictResponse> _districts;
        private CampResponse _camp;
        private ObservableCollection<CampResponse> _camps;
        private ProfessionResponse _profession;
        private ObservableCollection<ProfessionResponse> _professions;
        private bool _isRunning;
        private bool _isEnabled;
        private MediaFile _file;
        private DelegateCommand _changeImageCommand;
        private DelegateCommand _saveCommand;
        private DelegateCommand _changePasswordCommand;
        public ModifyUserPageViewModel(
            IFilesHelper filesHelper,
            INavigationService navigationService,
            IApiService apiService)
            : base(navigationService)
        {
            _filesHelper = filesHelper;
            _navigationService = navigationService;
            _apiService = apiService;
            Title = Languages.ModifyUser;
            IsEnabled = true;
            TokenResponse token = JsonConvert.DeserializeObject<TokenResponse>(Settings.Token);
            User = token.User;
            Image = User.ImageFullPath;
            LoadCampsAsync();
            LoadProfessions();
        }
        public DelegateCommand ChangeImageCommand => _changeImageCommand
            ?? (_changeImageCommand = new DelegateCommand(ChangeImageAsync));

        public DelegateCommand SaveCommand => _saveCommand
            ?? (_saveCommand = new DelegateCommand(SaveAsync));

        public DelegateCommand ChangePasswordCommand => _changePasswordCommand
            ?? (_changePasswordCommand = new DelegateCommand(ChangePasswordAsync));


        public ImageSource Image
        {
            get => _image;
            set => SetProperty(ref _image, value);
        }
        public UserResponse User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }


        public CampResponse Camp
        {
            get => _camp;
            set
            {
                Districts = value != null ? new ObservableCollection<DistrictResponse>(value.Districts) : null;
                Churches = new ObservableCollection<ChurchResponse>();
                District = null;
                Church = null;
                SetProperty(ref _camp, value);
            }
        }

        public ObservableCollection<CampResponse> Camps
        {
            get => _camps;
            set => SetProperty(ref _camps, value);
        }
        public DistrictResponse District
        {
            get => _district;
            set
            {
                Churches = value != null ? new ObservableCollection<ChurchResponse>(value.Churches) : null;
                Church = null; SetProperty(ref _district, value);
            }
        }
        public ObservableCollection<DistrictResponse> Districts
        {
            get => _districts;
            set => SetProperty(ref _districts, value);
        }
        public ChurchResponse Church
        {
            get => _church;
            set => SetProperty(ref _church, value);
        }
        public ObservableCollection<ChurchResponse> Churches
        {
            get => _churches;
            set => SetProperty(ref _churches, value);
        }
        public ProfessionResponse Profession
        {
            get => _profession;
            set => SetProperty(ref _profession, value);
        }

        public ObservableCollection<ProfessionResponse> Professions
        {
            get => _professions;
            set => SetProperty(ref _professions, value);
        }
        public bool IsRunning
        {
            get => _isRunning;
            set => SetProperty(ref _isRunning, value);
        }
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }
        private async void LoadCampsAsync()
        {

            IsRunning = true;
            IsEnabled = false;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                IsRunning = false;
                IsEnabled = true;
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ConnectionError, Languages.Accept);
                return;
            }

            string url = App.Current.Resources["UrlAPI"].ToString();
            Response response = await _apiService.GetListAsync<CampResponse>(url, "/api", "/Camps");
            IsRunning = false;
            IsEnabled = true;

            if (!response.IsSuccess)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, response.Message, Languages.Accept);
                return;
            }

            List<CampResponse> list = (List<CampResponse>)response.Result;
            Camps = new ObservableCollection<CampResponse>(list.OrderBy(c => c.Name));
            LoadCurrentCampDistrictChurch();
        }

        private void LoadCurrentCampDistrictChurch()
        {
            Camp = Camps.FirstOrDefault(c => c.Districts.FirstOrDefault
            (d => d.Churches.FirstOrDefault
            (ci => ci.Id == User.Church.Id) != null) != null);

            District = Camp.Districts.FirstOrDefault(d => d.Churches.FirstOrDefault
            (c => c.Id == User.Church.Id) != null);

            Church = District.Churches.FirstOrDefault(c => c.Id == User.Church.Id);
        }

        private async void LoadProfessions()
        {
            IsRunning = true;
            IsEnabled = false;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                IsRunning = false;
                IsEnabled = true;
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ConnectionError, Languages.Accept);
                return;
            }

            string url = App.Current.Resources["UrlAPI"].ToString();
            Response response = await _apiService.GetListAsync<ProfessionResponse>(url, "/api", "/Professions");
            IsRunning = false;
            IsEnabled = true;

            if (!response.IsSuccess)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, response.Message, Languages.Accept);
                return;
            }

            List<ProfessionResponse> list = (List<ProfessionResponse>)response.Result;
            Professions = new ObservableCollection<ProfessionResponse>(list.OrderBy(c => c.Name));
            LoadCurrentProfession();
        }
        private void LoadCurrentProfession()
        {
           

            Profession = Professions.FirstOrDefault(c => c.Id == User.Profession.Id);
        }

        private async void ChangeImageAsync()
        {
            await CrossMedia.Current.Initialize();
            string source = await Application.Current.MainPage.DisplayActionSheet(Languages.PictureSource, Languages.Cancel, null, Languages.FromGallery, Languages.FromCamera);

            if (source == Languages.Cancel)
            {
                _file = null;
                return;
            }

            if (source == Languages.FromCamera)
            {
                if (!CrossMedia.Current.IsCameraAvailable)
                {
                    await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.NoCameraSupported, Languages.Accept);
                    return;
                }
                _file = await CrossMedia.Current.TakePhotoAsync(new StoreCameraMediaOptions
                {
                    Directory = "Sample",
                    Name = "test.jpg",
                    PhotoSize = PhotoSize.Small,
                });
            }
            else
            {
                if (!CrossMedia.Current.IsPickPhotoSupported)
                {
                    await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.NoGallerySupported, Languages.Accept);
                    return;
                }
                _file = await CrossMedia.Current.PickPhotoAsync();
            }

            if (_file != null)
            {
                Image = ImageSource.FromStream(() =>
                {
                    System.IO.Stream stream = _file.GetStream();
                    return stream;
                });
            }
        }
        private async void SaveAsync()
        {
            bool isValid = await ValidateDataAsync();

            if (!isValid)
            {
                return;
            }
            IsRunning = true;
            IsEnabled = false;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                IsRunning = false;
                IsEnabled = true;
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ConnectionError, Languages.Accept);
                return;
            }

            byte[] imageArray = null;

            if (_file != null)
            {
                imageArray = _filesHelper.ReadFully(_file.GetStream());
            }

            UserRequest request = new UserRequest

            {

                Address = User.Address,
                ChurchId = Church.Id,
                ProfessionId = Profession.Id,
                Document = User.Document,
                Email = User.Email,
                FirstName = User.FirstName,
                ImageArray = imageArray,
                LastName = User.LastName,
                Password = "123456", // Doen't matter, it's only to pass the data annotation         
                Phone = User.PhoneNumber
            };

            TokenResponse token = JsonConvert.DeserializeObject<TokenResponse>(Settings.Token);
            string url = App.Current.Resources["UrlAPI"].ToString();
            Response response = await _apiService.ModifyUserAsync(url, "/api", "/Account", request, token.Token);
            IsRunning = false;
            IsEnabled = true;

            if (!response.IsSuccess)
            {
                if (response.Message == "Error001")
                {
                    await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.Error001, Languages.Accept);
                }
                else if (response.Message == "Error004")
                {
                    await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.Error004, Languages.Accept);
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(Languages.Error, response.Message, Languages.Accept);
                }
                return;
            }

            UserResponse updatedUser = (UserResponse)response.Result;
            token.User = updatedUser;
            Settings.Token = JsonConvert.SerializeObject(token);
            OnHolyMasterDetailPageViewModel.GetInstance().LoadUser();
            await App.Current.MainPage.DisplayAlert(Languages.Ok, Languages.ChangeUserMessage, Languages.Accept);
        }

        private async Task<bool> ValidateDataAsync()
        {
            if (string.IsNullOrEmpty(User.Document))
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.DocumentError, Languages.Accept);
                return false;
            }

            if (string.IsNullOrEmpty(User.FirstName))
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.FirstNameError, Languages.Accept);
                return false;
            }

            if (string.IsNullOrEmpty(User.LastName))
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.LastNameError, Languages.Accept);
                return false;
            }

            if (string.IsNullOrEmpty(User.Address))
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.AddressError, Languages.Accept);
                return false;
            }

            if (string.IsNullOrEmpty(User.PhoneNumber))
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.PhoneError, Languages.Accept);
                return false;
            }

            if (Camp == null)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.CampError, Languages.Accept);
                return false;
            }

            if (District == null)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.DistrictError, Languages.Accept);
                return false;
            }

            if (Church == null)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ChurchError, Languages.Accept);
                return false;
            }
            if (Profession == null)
            {
                await App.Current.MainPage.DisplayAlert(Languages.Error, Languages.ProfessionError, Languages.Accept);
                return false;
            }
            return true;
        }
        private async void ChangePasswordAsync()
        {
            await _navigationService.NavigateAsync(nameof(ChangePasswordPage));
        }


    }
}

