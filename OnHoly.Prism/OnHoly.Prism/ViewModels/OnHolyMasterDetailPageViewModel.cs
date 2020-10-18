using Newtonsoft.Json;
using OnHoly.Common.Helpers;
using OnHoly.Common.Models;
using OnHoly.Common.Responses;
using OnHoly.Prism.Helpers;
using OnHoly.Prism.ItemViewModel;
using OnHoly.Prism.Views;
using Prism.Navigation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace OnHoly.Prism.ViewModels
{
    public class OnHolyMasterDetailPageViewModel : ViewModelBase
    {
        private static OnHolyMasterDetailPageViewModel _instance;
        private readonly INavigationService _navigationService;
        private UserResponse _user;
        private string _usertype;
        public OnHolyMasterDetailPageViewModel(INavigationService navigationService)
            : base(navigationService)
        {
            _usertype = "";
            _instance = this;
            _navigationService = navigationService;
            LoadUser();
            LoadMenus();
           
        }
        public ObservableCollection<MenuItemViewModel> Menus { get; set; }
        public UserResponse User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
        public static OnHolyMasterDetailPageViewModel GetInstance() 
        { 
            return _instance; 
        }
        public void LoadUser()
        {
            if (Settings.IsLogin)
            {
                TokenResponse token = JsonConvert.DeserializeObject<TokenResponse>(Settings.Token);

                User = token.User;
                _usertype = User.UserType.ToString();
            }
        }
        private void LoadMenus()

        {
            List<Menu> menus = new List<Menu>
            {
             

                
               
               
            };
            if (Settings.IsLogin)
            {
                menus.Add(new Menu
                {
                    Icon = "ic_person",
                    PageName = $"{nameof(ModifyUserPage)}",
                    Title = Languages.ModifyUser,
                    IsLoginRequired = true
                });
                if (_usertype == "Teacher")
                {
                    menus.Add
                    (
                        new Menu
                        {
                            Icon = "ic_action_person_add.png",
                            PageName = $"{nameof(RegisterPage)}",
                            Title = Languages.Register,
                            IsLoginRequired = true

                        }
                    );
                }
                if (_usertype != "Admin")
                {
                    menus.Add
                    (
                        new Menu
                        {
                            Icon = "ic_action_playlist_add_check",
                            PageName = $"{nameof(MeetingsPage)}",
                            Title = Languages.Meetings,
                            IsLoginRequired = true

                        }
                    );
                    menus.Add
                    (
                       
                        new Menu
                        {
                            Icon = "ic_action_format_list_bulleted",
                            PageName = $"{nameof(MembersListPage)}",
                            Title = Languages.Members
                        }
                    );

                }
            }
            menus.Add(
                 new Menu
                 {
                     Icon = "ic_exit_to_app",
                     PageName = $"{nameof(LoginPage)}",
                     Title = Settings.IsLogin ? Languages.Logout : Languages.Login
                 });
            Menus = new ObservableCollection<MenuItemViewModel>(menus.Select(m => new MenuItemViewModel(_navigationService)
            {
                Icon = m.Icon,
                PageName = m.PageName,
                Title = m.Title,
                IsLoginRequired = m.IsLoginRequired
            }).ToList());
        }

    }
}
