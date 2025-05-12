using System;
using System.Reactive.Linq;
using ReactiveUI;
using Scheduler.Data;
using Scheduler.Models;
using Scheduler.Services;

using System.Reactive;

namespace Scheduler.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _content;
        private SchedulerContext _context;
        private EventService _eventService;
        private UserService _userService;
        public Staff? CurrentUser { get; private set; }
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
            set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> ProfileCommand { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> ManageRoomsCommand { get; }
        public ReactiveCommand<Unit, Unit> SearchCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateEventCommand { get; }

        public MainWindowViewModel()
        {
            _context = new SchedulerContext();
            _eventService = new EventService();
            RegisterCommand = ReactiveCommand.Create(ShowRegister);
            LoginCommand = ReactiveCommand.Create(ShowLogin);
            LogoutCommand = ReactiveCommand.Create(Logout);
            ManageRoomsCommand = ReactiveCommand.Create(ShowRoom);
            SearchCommand = ReactiveCommand.Create(ShowSearch);
            CreateEventCommand = ReactiveCommand.Create(ShowCreateEvent);
            ShowLogin();
        }

        private void ShowCreateEvent()
        {
            if (CurrentUser == null)
            {
                ShowLogin();
                return;
            }
            var createEventVM = new CreateEventViewModel(_eventService, _context, CurrentUser);
            Content = createEventVM;
        }

        private void ShowSearch()
        {
            var searchVM = new SearchViewModel(_eventService, _context, this);
            Content = searchVM;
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
                    if (user is Staff staff)
                    {
                        PrepareMainPage(staff);
                    }
                    else
                    {
                        // Handle client login if needed
                        loginVm.LoginResult = "Please login as staff to access this feature.";
                    }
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

        private void PrepareMainPage(Staff user)
        {
            CurrentUser = user;
            VisibleNavigation = true;
            ShowProfile();
        }
    }
}