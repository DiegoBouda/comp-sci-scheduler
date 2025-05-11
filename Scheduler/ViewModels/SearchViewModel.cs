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

namespace Scheduler.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private string _searchText;
        private ObservableCollection<Event> _events;
        private Event _selectedEvent;

        public SearchViewModel(EventService eventService, SchedulerContext context)
        {
            _eventService = eventService;
            _context = context;
            _events = new ObservableCollection<Event>();

            // Initialize commands
            SearchCommand = ReactiveCommand.CreateFromTask(SearchEvents);
            ViewAllCommand = ReactiveCommand.CreateFromTask(LoadAllEvents);
            ViewEventCommand = ReactiveCommand.Create<Event>(ViewEvent);

            // Load all events when the view model is created
            LoadAllEvents().ConfigureAwait(false);

            // Setup search text changes to trigger search
            this.WhenAnyValue(x => x.SearchText)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Throttle(TimeSpan.FromMilliseconds(300))
                .Subscribe(_ => SearchCommand.Execute().Subscribe());
        }

        public string SearchText
        {
            get => _searchText;
            set => this.RaiseAndSetIfChanged(ref _searchText, value);
        }

        public ObservableCollection<Event> Events
        {
            get => _events;
            set => this.RaiseAndSetIfChanged(ref _events, value);
        }

        public Event SelectedEvent
        {
            get => _selectedEvent;
            set => this.RaiseAndSetIfChanged(ref _selectedEvent, value);
        }

        public ReactiveCommand<Unit, Unit> SearchCommand { get; }
        public ReactiveCommand<Unit, Unit> ViewAllCommand { get; }
        public ReactiveCommand<Event, Unit> ViewEventCommand { get; }

        private async Task SearchEvents()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    await LoadAllEvents();
                    return;
                }

                var events = await _context.Events
                    .Include(e => e.Room)
                    .Where(e => e.Title.Contains(SearchText))
                    .ToListAsync();

                Events.Clear();
                foreach (var evt in events)
                {
                    Events.Add(evt);
                }
            }
            catch (Exception ex)
            {
                // Handle error (you might want to show a message to the user)
                Console.WriteLine($"Error searching events: {ex.Message}");
            }
        }

        private async Task LoadAllEvents()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.Room)
                    .ToListAsync();

                Events.Clear();
                foreach (var evt in events)
                {
                    Events.Add(evt);
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error loading events: {ex.Message}");
            }
        }

        private void ViewEvent(Event evt)
        {
            if (evt != null)
            {
                // You might want to navigate to the event display view here
                // This would typically be handled by your navigation service
                Console.WriteLine($"Viewing event: {evt.Title}");
            }
        }
    }
}
