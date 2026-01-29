using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TestUIWPF
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _inputText;
        private string _resultText;
        private bool _isEnabledFlag;
        private int _progress;

        public string InputText
        {
            get => _inputText;
            set { _inputText = value; OnPropertyChanged(); }
        }

        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public bool IsEnabledFlag
        {
            get => _isEnabledFlag;
            set { _isEnabledFlag = value; OnPropertyChanged(); }
        }

        public int Progress
        {
            get => _progress;
            set { _progress = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Logs { get; } = new();

        public ICommand TestCommand { get; }
        public ICommand StartProgressCommand { get; }

        public MainViewModel()
        {
            TestCommand = new RelayCommand(TestUi);
            StartProgressCommand = new RelayCommand(async () => await RunProgress());
        }

        private void TestUi()
        {
            ResultText = string.IsNullOrWhiteSpace(InputText)
                ? "Поле пустое"
                : $"Введено: {InputText}";

            Logs.Add($"[{DateTime.Now:T}] UI протестирован");
        }

        private async Task RunProgress()
        {
            Progress = 0;
            Logs.Add("Запуск прогресса");

            for (int i = 0; i <= 100; i += 10)
            {
                Progress = i;
                await Task.Delay(200);
            }

            Logs.Add("Прогресс завершён");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
