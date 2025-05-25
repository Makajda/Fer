using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ferd.Common;
public class BindableBase : INotifyPropertyChanging, INotifyPropertyChanged {
    public event System.ComponentModel.PropertyChangingEventHandler? PropertyChanging;
    public event PropertyChangedEventHandler? PropertyChanged;
    public void RaisePropertyChanged([CallerMemberName] string propertyName = "") => OnPropertyChanged(propertyName);
    protected void OnPropertyChanging(string propertyName) {
        PropertyChanging?.Invoke(this, new System.ComponentModel.PropertyChangingEventArgs(propertyName));
    }
    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool Setp<T>(ref T field, T value, Action? changed = null, [CallerMemberName] string propertyName = "") {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        OnPropertyChanging(propertyName);
        field = value;
        OnPropertyChanged(propertyName);
        changed?.Invoke();
        return true;
    }

    protected bool Setp<T>(Action<T> field, T oldValue, T newValue, [CallerMemberName] string propertyName = "") {
        if (EqualityComparer<T>.Default.Equals(oldValue, newValue)) return false;
        OnPropertyChanging(propertyName);
        field(newValue);
        OnPropertyChanged(propertyName);
        return true;
    }
}
