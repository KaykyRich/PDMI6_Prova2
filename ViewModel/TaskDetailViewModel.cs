using MauiApp1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp1.ViewModel
{
    public class TaskDetailViewModel: BaseViewModel
    {
        private TaskItem _task;
        public TaskItem Task
        {
            get => _task;
            set => SetProperty(ref _task, value);
        }
        public ICommand EditCommand { get; }

        public TaskDetailViewModel(TaskItem task)
        {
            Task = task;
            EditCommand = new Command(OnEdit);
        }

        private async void OnEdit()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new View.EditTaskPage(Task));
        }
    }
}
