using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace WeeklyTaskManager.Model
{
    public enum WeekDay
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    public class  TaskModel : INotifyPropertyChanged
    {
        private bool _isFinished;

        public int Id { get; set; }
        public string Desc { get; set; } = string.Empty;
        public WeekDay Day { get; set; }

        public bool IsFinished
        {
            get => _isFinished;
            set
            {
                if (_isFinished != value)
                {
                    _isFinished = value;
                    OnPropertyChanged();
                }
            }
        }

        public TaskModel(int id, string desc, WeekDay day)
        {
            Id = id;
            Desc = desc;
            Day = day;
            _isFinished = false;
        }

        public override string ToString() => Desc;

        public static async Task SaveToJsonAsync(IEnumerable<TaskModel> tasks, string filePath)
        {
            var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
            await File.WriteAllTextAsync(filePath, json);
        }

        public static async Task<List<TaskModel>> LoadFromJsonAsync(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<TaskModel>();

            var json = await File.ReadAllTextAsync(filePath);
            var tasks = JsonConvert.DeserializeObject<List<TaskModel>>(json);
            return tasks ?? new List<TaskModel>();
        }



        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) 
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
