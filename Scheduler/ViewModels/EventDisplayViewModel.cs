using System.Collections.Generic;
using System.Collections.ObjectModel;
using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Reactive.Linq;

namespace Scheduler.ViewModels
{
    public class EventDisplayViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private Event _event;
        private bool _isEditing;
        private string _title;
        private DateTime _startTime;
        private DateTime _endTime;
        private Room _room;
        private EventCategory _category;
        private Department? _department;
        private int _maxCapacity;
        private int _currentRegistrations;
        private ObservableCollection<Reminder> _reminders;
        private ObservableCollection<CheckIn> _checkIns;
        private Staff _organizer;
        private string _saveResult;

        public EventDisplayViewModel(Event e, EventService eventService, SchedulerContext context)
        {
            _eventService = eventService;
            _context = context;
            Event = e;
            _title = e.Title;
            _startTime = e.StartTime;
            _endTime = e.EndTime;
            _room = e.Room;
            _category = e.Category;
            _department = e.Department;
            _maxCapacity = e.MaxCapacity;
            _currentRegistrations = e.CurrentRegistrations;
            _reminders = new ObservableCollection<Reminder>(e.Reminders);
            _checkIns = new ObservableCollection<CheckIn>(e.CheckIns);
            _organizer = e.Organizer;

            // Commands
            EditCommand = ReactiveCommand.Create(() => { IsEditing = true; });
            SaveCommand = ReactiveCommand.CreateFromTask(SaveEvent);
            CancelCommand = ReactiveCommand.Create(() => { IsEditing = false; });
            DeleteCommand = ReactiveCommand.CreateFromTask(DeleteEvent);
        }

        public Event Event
        {
            get => _event;
            private set => this.RaiseAndSetIfChanged(ref _event, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => this.RaiseAndSetIfChanged(ref _isEditing, value);
        }

        public string Title
        {
            get => _title;
            set => this.RaiseAndSetIfChanged(ref _title, value);
        }

        public DateTime StartTime
        {
            get => _startTime;
            set => this.RaiseAndSetIfChanged(ref _startTime, value);
        }

        public DateTime EndTime
        {
            get => _endTime;
            set => this.RaiseAndSetIfChanged(ref _endTime, value);
        }

        public Room Room
        {
            get => _room;
            set => this.RaiseAndSetIfChanged(ref _room, value);
        }

        public EventCategory Category
        {
            get => _category;
            set => this.RaiseAndSetIfChanged(ref _category, value);
        }

        public Department? Department
        {
            get => _department;
            set => this.RaiseAndSetIfChanged(ref _department, value);
        }

        public int MaxCapacity
        {
            get => _maxCapacity;
            set => this.RaiseAndSetIfChanged(ref _maxCapacity, value);
        }

        public int CurrentRegistrations
        {
            get => _currentRegistrations;
            set => this.RaiseAndSetIfChanged(ref _currentRegistrations, value);
        }

        public ObservableCollection<Reminder> Reminders
        {
            get => _reminders;
            set => this.RaiseAndSetIfChanged(ref _reminders, value);
        }

        public ObservableCollection<CheckIn> CheckIns
        {
            get => _checkIns;
            set => this.RaiseAndSetIfChanged(ref _checkIns, value);
        }

        public Staff Organizer
        {
            get => _organizer;
            set => this.RaiseAndSetIfChanged(ref _organizer, value);
        }

        public ReactiveCommand<Unit, Unit> EditCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        private async Task SaveEvent()
        {
            try
            {
                Event.Title = Title;
                Event.StartTime = StartTime;
                Event.EndTime = EndTime;
                Event.Room = Room;
                Event.Category = Category;
                Event.Department = Department;
                Event.MaxCapacity = MaxCapacity;
                Event.CurrentRegistrations = CurrentRegistrations;
                Event.Reminders = new List<Reminder>(Reminders);
                Event.CheckIns = new List<CheckIn>(CheckIns);
                Event.Organizer = Organizer;

                if (Event.EventId == 0)
                {
                    // New event
                    EventService.CreateEvent(
                        Event.Title,
                        Event.StartTime,
                        Event.EndTime,
                        Event.Room,
                        Event.Category,
                        Event.Department ?? Models.Department.General, // Default to General if null
                        _context
                    );
                    SaveResult = "Event created successfully";
                }
                else
                {
                    // Update existing event
                    EventService.UpdateEvent(
                        Event,
                        Event.Title,
                        Event.StartTime,
                        Event.EndTime,
                        Event.Room,
                        Event.Category,
                        Event.Department,
                        _context
                    );
                    SaveResult = "Event updated successfully";
                }
                IsEditing = false;
            }
            catch (Exception ex)
            {
                SaveResult = $"Failed to save event: {ex.Message}";
            }
        }

        private async Task DeleteEvent()
        {
            try
            {
                EventService.DeleteEvent(Event.EventId, _context);
                SaveResult = "Event deleted successfully";
                // You might want to navigate away or close the view here
            }
            catch (Exception ex)
            {
                SaveResult = $"Failed to delete event: {ex.Message}";
            }
        }
    }
}