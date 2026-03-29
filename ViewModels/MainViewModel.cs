using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TaskManager_WPF.Models;
using TaskManager_WPF.Commands;
using System.IO;
using System.Text.Json;

namespace TaskManager_WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string newTask = "";

        private string filePath = "tasks.json"; 

        public ObservableCollection<TaskItem> Tasks { get; set; }

        public string NewTask
        {
            get => newTask;
            set
            {
                newTask = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public MainViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>();

            LoadFromFile();

            AddCommand = new RelayCommand(AddTask);
            DeleteCommand = new RelayCommand(DeleteTask);
        }

        private void AddTask(object? obj)
        {
            if (!string.IsNullOrWhiteSpace(NewTask))
            {
                Tasks.Add(new TaskItem { Title = NewTask });
                NewTask = "";
                SaveToFile();
            }
        }

        private void DeleteTask(object? obj)
        {
            if (obj is TaskItem task)
            {
                Tasks.Remove(task);
                SaveToFile();
            }
        }

        private void SaveToFile()
        {
            var json = JsonSerializer.Serialize(Tasks);
            File.WriteAllText(filePath, json);
        }

        private void LoadFromFile()
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var tasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json);

                if (tasks != null)
                    Tasks = tasks;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}