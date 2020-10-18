using OnHoly.Common.Services;
using OnHoly.Prism.Helpers;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnHoly.Prism.ViewModels
{
    public class MeetingsPageViewModel : ViewModelBase
    {
        public MeetingsPageViewModel(INavigationService navigationService, IApiService apiService) 
            : base(navigationService)
        {
            Title = Languages.Meetings;
        }
    }
}
