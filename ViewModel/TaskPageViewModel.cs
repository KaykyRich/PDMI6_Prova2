using MauiApp1.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MauiApp1.View;
using CommunityToolkit.Mvvm.Messaging;

namespace MauiApp1.ViewModel
{
    public class TaskPageViewModel: BaseViewModel
    {
        private TaskItem _selectedTask;

        public ObservableCollection<TaskItem> Tasks { get; }

        public TaskItem SelectedTask
        {
            get => _selectedTask;
            set => SetProperty(ref _selectedTask, value);
        }

        public ICommand TaskTappedCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddTaskCommand { get; }
        public TaskPageViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>
            {
                new TaskItem { Title = "Tarefa 1", Description = "Descrição da Tarefa 1" },
                new TaskItem { Title = "Tarefa 2", Description = "Descrição da Tarefa 2" }
            };

            TaskTappedCommand = new Command<TaskItem>(OnTaskSelected);
            DeleteCommand = new Command<TaskItem>(DeleteTask);
            AddTaskCommand = new Command(OnAddTask);


            WeakReferenceMessenger.Default.Register<TaskUpdatedMessage>(this, (r, message) => 
            {
                var task = Tasks.FirstOrDefault(t => t.Title == message.Task.Title);
                if (task != null)
                {
                    task.Description = message.Task.Description;
                    OnPropertyChanged(nameof(Tasks));
                }
            });
        }

        private async void DeleteTask(TaskItem task)
        {
            System.Diagnostics.Debug.WriteLine("Entrou aqui");
            if (task == null)
            {
                System.Diagnostics.Debug.WriteLine("DeleteTask: taskis null");
                return;
            }

            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirmação", "Deseja realmente excluir esta tarefa? ", "SIM", "NÂO");
            if (confirm)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteTask: confirmed deletion of {task.Title}");
                Tasks.Remove(task);
            }
            else System.Diagnostics.Debug.WriteLine($"DeleteTask: cancelled deletion of {task.Title}");
        }

        private async void OnTaskSelected(TaskItem task)
        {
            if (task == null)
                return;

            // Navegar para a página de detalhes da tarefa
            await Application.Current.MainPage.Navigation.PushAsync(new TaskDetailPage(task));
        }

        private async void OnAddTask()
        {
            await Application.Current.MainPage.Navigation.PushModalAsync(new AddTaskPage());
        }
    }
}
