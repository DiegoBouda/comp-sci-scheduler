using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Scheduler.ViewModels
{
    public class CreateEventViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private readonly User _currentUser;
        private string _title;
        private DateTime _startTime = DateTime.Now;
        private DateTime _endTime = DateTime.Now.AddHours(1);
        private Room _selectedRoom;
        private EventCategory _selectedCategory = Models.EventCategory.Other;
        private Department _selectedDepartment = Models.Department.General;
        private string _saveResult;
        private string _startDateText;
        private string _startTimeText;
        private string _endDateText;
        private string _endTimeText;

        public CreateEventViewModel(EventService eventService, SchedulerContext context, User currentUser)
        {
            _eventService = eventService;
            _context = context;
            _currentUser = currentUser;

            // Initialize commands
            CreateCommand = ReactiveCommand.CreateFromTask(CreateEvent);
            CancelCommand = ReactiveCommand.Create(() => { /* Handle navigation back */ });

            // Load available rooms
            LoadRooms();

            // Initialize time text
            StartDateText = _startTime.ToString("MM/dd/yyyy");
            StartTimeText = _startTime.ToString("hh:mm tt");
            EndDateText = _endTime.ToString("MM/dd/yyyy");
            EndTimeText = _endTime.ToString("hh:mm tt");
        }

        public string Title
        {
            get => _title;
            set => this.RaiseAndSetIfChanged(ref _title, value);
        }

        public string StartDateText
        {
            get => _startDateText;
            set
            {
                this.RaiseAndSetIfChanged(ref _startDateText, value);
                UpdateStartTime();
            }
        }

        public string StartTimeText
        {
            get => _startTimeText;
            set
            {
                this.RaiseAndSetIfChanged(ref _startTimeText, value);
                UpdateStartTime();
            }
        }

        public string EndDateText
        {
            get => _endDateText;
            set
            {
                this.RaiseAndSetIfChanged(ref _endDateText, value);
                UpdateEndTime();
            }
        }

        public string EndTimeText
        {
            get => _endTimeText;
            set
            {
                this.RaiseAndSetIfChanged(ref _endTimeText, value);
                UpdateEndTime();
            }
        }

        private void UpdateStartTime()
        {
            if (DateTime.TryParse($"{StartDateText} {StartTimeText}", out DateTime result))
            {
                _startTime = result;
                this.RaisePropertyChanged(nameof(StartTime));
            }
        }

        private void UpdateEndTime()
        {
            if (DateTime.TryParse($"{EndDateText} {EndTimeText}", out DateTime result))
            {
                _endTime = result;
                this.RaisePropertyChanged(nameof(EndTime));
            }
        }

        public DateTime StartTime
        {
            get => _startTime;
            set
            {
                if (value != _startTime)
                {
                    _startTime = value;
                    StartDateText = value.ToString("MM/dd/yyyy");
                    StartTimeText = value.ToString("hh:mm tt");
                    this.RaisePropertyChanged(nameof(StartTime));
                }
            }
        }

        public DateTime EndTime
        {
            get => _endTime;
            set
            {
                if (value != _endTime)
                {
                    _endTime = value;
                    EndDateText = value.ToString("MM/dd/yyyy");
                    EndTimeText = value.ToString("hh:mm tt");
                    this.RaisePropertyChanged(nameof(EndTime));
                }
            }
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedRoom, value);
                this.RaisePropertyChanged(nameof(SelectedRoom));
            }
        }

        public EventCategory SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedCategory, value);
                this.RaisePropertyChanged(nameof(SelectedCategory));
            }
        }

        public Department SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedDepartment, value);
                this.RaisePropertyChanged(nameof(SelectedDepartment));
            }
        }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        public ObservableCollection<Room> AvailableRooms { get; } = new();
        public IEnumerable<EventCategory> Categories => Enum.GetValues<EventCategory>();
        public IEnumerable<Department> Departments => Enum.GetValues<Department>();

        public ReactiveCommand<Unit, Unit> CreateCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task LoadRooms()
        {
            try
            {
                var rooms = await _context.Rooms.ToListAsync();
                AvailableRooms.Clear();
                foreach (var room in rooms)
                {
                    AvailableRooms.Add(room);
                }
                if (AvailableRooms.Any())
                {
                    SelectedRoom = AvailableRooms.First();
                }
            }
            catch (Exception ex)
            {
                SaveResult = $"Error loading rooms: {ex.Message}";
            }
        }

        private async Task CreateEvent()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Title))
                {
                    SaveResult = "Please enter a title for the event";
                    return;
                }

                if (SelectedRoom == null)
                {
                    SaveResult = "Please select a room";
                    return;
                }

                if (!DateTime.TryParse($"{StartDateText} {StartTimeText}", out DateTime startTime) || 
                    !DateTime.TryParse($"{EndDateText} {EndTimeText}", out DateTime endTime))
                {
                    SaveResult = "Please enter valid date and time";
                    return;
                }

                if (startTime >= endTime)
                {
                    SaveResult = "End time must be after start time";
                    return;
                }

                // Create the event using EventService
                var evt = new Event
                {
                    Title = Title,
                    StartTime = startTime,
                    EndTime = endTime,
                    Room = SelectedRoom,
                    RoomId = SelectedRoom.RoomId,
                    Category = SelectedCategory,
                    Department = SelectedDepartment,
                    Organizer = _currentUser as Staff,
                    OrganizerId = _currentUser.UserId
                };

                _context.Events.Add(evt);
                await _context.SaveChangesAsync();

                SaveResult = "Event created successfully";
                // You might want to navigate back or to the event list here
            }
            catch (Exception ex)
            {
                var errorMessage = $"Failed to create event: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner error: {ex.InnerException.Message}";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += $"\nDetails: {ex.InnerException.InnerException.Message}";
                    }
                }
                SaveResult = errorMessage;
            }
        }
    }
} 