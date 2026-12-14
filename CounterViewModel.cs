using System.ComponentModel;
using System.Windows.Input;

namespace CounterSO.ViewModels;

public class CounterViewModel : INotifyPropertyChanged
{
    private int _value;

    public int Value
    {
        get => _value;
        set
        {
            if (_value == value) return;
            _value = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
    }

    public ICommand IncrementCommand { get; }
    public ICommand DecrementCommand { get; }

    public CounterViewModel()
    {
        IncrementCommand = new Command(() => Value++);
        DecrementCommand = new Command(() => Value--);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}