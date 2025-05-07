using ReactiveUI;
using Scheduler.Data;
using System.Reactive;
using Scheduler.Models;
using System.Reactive.Linq;

namespace Scheduler.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _content;
        private SchedulerContext _context;

        public ViewModelBase Content
        {
            get => _content;
            private set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public ReactiveCommand<Unit, Unit> ShowRegisterCommand { get; }

        public MainWindowViewModel()
        {
            _context = new SchedulerContext(); 

            ShowRegisterCommand = ReactiveCommand.Create(ShowRegister);
            ShowRegister(); 
        }

        private void ShowRegister()
        {
            var registerVM = new RegisterViewModel(_context);
            Content = registerVM;
        }
}
