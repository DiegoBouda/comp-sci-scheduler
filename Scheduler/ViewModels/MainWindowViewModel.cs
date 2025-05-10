using System;
using System.Reactive.Linq;
using ReactiveUI;
using Scheduler.Data;
using Scheduler.Models;

using System.Reactive;

namespace Scheduler.ViewModels
{
    class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _content;
        private SchedulerContext _context;

        private User? CurrentUser{ get; set; }
        private Boolean _visibleNavigation;

        public bool IsLoggedOut => !VisibleNavigation;


        public Boolean VisibleNavigation
        {
            get => _visibleNavigation;
            private set
            {
                this.RaiseAndSetIfChanged(ref _visibleNavigation, value);
                this.RaisePropertyChanged(nameof(IsLoggedOut));
            }
        }
        public ViewModelBase Content
        {
            get => _content;
            private set => this.RaiseAndSetIfChanged(ref _content, value);
        }



        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> ProfileCommand { get; }

        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        
        public ReactiveCommand<Unit, Unit> ManageRoomsCommand { get; }


        public MainWindowViewModel()
        {
            _context = new SchedulerContext();
            RegisterCommand = ReactiveCommand.Create(ShowRegister);
            LoginCommand = ReactiveCommand.Create(ShowLogin);
            LogoutCommand = ReactiveCommand.Create(Logout);
            ManageRoomsCommand = ReactiveCommand.Create(ShowRoom);
            ShowLogin();
        }
        private void ShowRoom()
        {
            var roomVM = new RoomListViewModel(_context, CurrentUser);
            Content = roomVM;
        }
        private void ShowRegister()
        {
            var registerVM = new RegisterViewModel(_context);
            Content = registerVM;
        }
        private void ShowLogin()
        {
            var loginVm = new LoginViewModel(_context);
            loginVm.LoginCommand.Subscribe(user =>
            {
                if (user != null)
                {
                    PrepareMainPage(user);
                }
            });

            Content = loginVm;
            
        }

        private void Logout()
        {
            CurrentUser = null;
            VisibleNavigation = false;
            ShowLogin();
        }

        private void ShowProfile()
        {
            var profileVM = new ProfileViewModel(CurrentUser, _context);
            Content = profileVM;
        }


        private void PrepareMainPage(User user)
        {
            CurrentUser = user;
            VisibleNavigation = true;
            ShowProfile();
        }






        
    }
}