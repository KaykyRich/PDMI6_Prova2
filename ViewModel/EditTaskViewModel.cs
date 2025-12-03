using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Messaging;
using MauiApp1.Model;
namespace MauiApp1.ViewModel
{
    public class EditTaskViewModel: BaseViewModel
    {
        private TaskItem _task;
        public ObservableCollection<Priority> Priorities { get; }
        public TaskItem Task
        {
            get => _task;
            set => SetProperty(ref _task, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EditTaskViewModel(TaskItem task)
        {
            Task = task;
            Priorities = new ObservableCollection<Priority>
            {
                Priority.Baixa,
                Priority.Média,
                Priority.Alta
            };
            SaveCommand = new Command(OnSave);
            CancelCommand = new Command(OnCancel);
        }

        private async void OnSave()
        {
            // Lógica para salvar a tarefa
            WeakReferenceMessenger.Default.Send(new TaskUpdatedMessage(Task));
            await Application.Current.MainPage.DisplayAlert("Salvar", "Tarefa salva com sucesso!", "OK");
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        private async void OnCancel()
        {
            // Lógica para cancelar a edição
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }

    public class TaskUpdatedMessage
    {
        public TaskItem Task { get; }
        public TaskUpdatedMessage(TaskItem task)
        {
            Task = task;
        }
    }
}
