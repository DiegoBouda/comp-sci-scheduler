using ReactiveUI;
using Scheduler.Data;
using System.Reactive;
using Scheduler.Models;
using System.Reactive.Linq;
using System;
using Splat;

namespace Scheduler.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _content;
        private SchedulerContext _context;
        private Boolean _visibleNavigation;
        private User? CurrentUser{ get; set; }

        public ViewModelBase Content
        {
            get => _content;
            private set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public Boolean VisibleNavigation
        {
            get => _visibleNavigation;
            private set => this.RaiseAndSetIfChanged(ref _visibleNavigation, value);
        }


        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }

        public MainWindowViewModel()
        {
            _context = new SchedulerContext(); 

            RegisterCommand = ReactiveCommand.Create(ShowRegister);
            ShowLogin(); 
        }

        private void ShowRegister()
        {
            Console.WriteLine("register");
            RegisterViewModel registerViewModel = new RegisterViewModel(_context);
            Content = registerViewModel;
        }

        private void ShowLogin()
        {
            Console.WriteLine("login");
            LoginViewModel loginViewModel = new LoginViewModel(_context);
            loginViewModel.LoginCommand.Subscribe(user =>
            {
                if (user != null)
                {
                    PrepareMainPage(user);
                }
            });
            Content = loginViewModel;
        }

        private void PrepareMainPage(User user)
        {
            CurrentUser = user;
        }
}
