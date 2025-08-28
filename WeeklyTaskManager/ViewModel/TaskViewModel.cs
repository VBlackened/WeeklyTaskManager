using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using WeeklyTaskManager.Model;
using System.IO;

namespace WeeklyTaskManager.ViewModel
{
    public class TaskViewModel : INotifyPropertyChanged
    {
        private WeekDay _selectedDay;
        private string _newTaskDesc = string.Empty;
        private int _nextId = 1;
        private const string FilePath = "tasks.json";

        public ObservableCollection<TaskModel> Tasks { get; } = new();
        public ObservableCollection<TaskModel> FilteredTasks { get; } = new();
        public ObservableCollection<WeekDay> Days { get; } =
            new ObservableCollection<WeekDay>(Enum.GetValues(typeof(WeekDay)).Cast<WeekDay>());

        public WeekDay SelectedDay
        {
            get => _selectedDay;
            set
            {
                if (_selectedDay != value)
                {
                    _selectedDay = value;
                    OnPropertyChanged();
                    UpdateFilteredTasks();
                }
            }
        }

        public string NewTaskDesc
        {
            get => _newTaskDesc;
            set
            {
                if (_newTaskDesc != value)
                {
                    _newTaskDesc = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand ToggleCompletedCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }

        public TaskViewModel()
        {
            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            ToggleCompletedCommand = new RelayCommand<TaskModel>(ToggleCompleted);
            LoadCommand = new RelayCommand(async () => await LoadTasksAsync());
            SaveCommand = new RelayCommand(async () => await SaveTasksAsync());

            SelectedDay = WeekDay.Monday;
        }

        private bool CanAddTask() => !string.IsNullOrWhiteSpace(NewTaskDesc);

        private void AddTask()
        {
            var task = new TaskModel(_nextId++, NewTaskDesc, SelectedDay);
            Tasks.Add(task);
            UpdateFilteredTasks();
            NewTaskDesc = string.Empty;
        }

        private void ToggleCompleted(TaskModel task)
        {
            if (task != null)
            {
                task.IsFinished = !task.IsFinished;
            }
        }

        private void UpdateFilteredTasks()
        {
            FilteredTasks.Clear();
            foreach (var task in Tasks)
            {
                if (task.Day == SelectedDay)
                    FilteredTasks.Add(task);
            }
        }

        public async Task SaveTasksAsync() => await TaskModel.SaveToJsonAsync(Tasks, FilePath);

        public async Task LoadTasksAsync()
        {
            Tasks.Clear();
            var loaded = await TaskModel.LoadFromJsonAsync(FilePath);
            foreach (var task in loaded)
            {
                Tasks.Add(task);
                if (task.Id >= _nextId)
                    _nextId = task.Id + 1;
            }
            UpdateFilteredTasks();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
