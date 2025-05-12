using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia.Controls;

namespace Scheduler.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private readonly MainWindowViewModel _mainWindow;
        private string _searchResult = string.Empty;

        public ObservableCollection<Event> Events { get; } = new();
        public ReactiveCommand<Event, Unit> EditEventCommand { get; }

        public string SearchResult
        {
            get => _searchResult;
            set => this.RaiseAndSetIfChanged(ref _searchResult, value);
        }

        public SearchViewModel(EventService eventService, SchedulerContext context, MainWindowViewModel mainWindow)
        {
            _eventService = eventService;
            _context = context;
            _mainWindow = mainWindow;
            EditEventCommand = ReactiveCommand.Create<Event>(EditEvent);
            LoadAllEvents().ConfigureAwait(false);
        }

        private void EditEvent(Event evt)
        {
            if (evt != null && _mainWindow.CurrentUser is Staff staff)
            {
                var editViewModel = new EditEventViewModel(_eventService, _context, staff, evt, _mainWindow);
                _mainWindow.Content = editViewModel;
            }
        }

        private async Task LoadAllEvents()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.Room)
                    .OrderByDescending(e => e.StartTime)
                    .ToListAsync();

                Events.Clear();
                foreach (var evt in events)
                {
                    Events.Add(evt);
                }

                SearchResult = $"Found {events.Count} events";
            }
            catch (Exception ex)
            {
                SearchResult = $"Error loading events: {ex.Message}";
            }
        }
    }
}
