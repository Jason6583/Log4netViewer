using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Log4netViewer.Commons
{
    public abstract class BindableBase : INotifyPropertyChanged
    {
        protected BindableBase()
        {

        }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
            if (propertyChangedEventHandler != null)
            {
                propertyChangedEventHandler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            bool flag;
            if (!object.Equals(storage, value))
            {
                storage = value;
                this.OnPropertyChanged(propertyName);
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
