using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FreelancePlatform.BLL.ViewModels
{
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = "")
        {
            return SetField(ref field, value, name);
        }
    }
}
