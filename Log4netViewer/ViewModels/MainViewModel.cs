using Log4netViewer.Commons;

namespace Log4netViewer.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private Log4netVieweModel log4netVieweModel;
        public Log4netVieweModel Log4netVieweModel
        {
            get { return log4netVieweModel; }
            set { this.SetProperty(ref log4netVieweModel, value); }
        }
        public MainViewModel()
        {
            this.log4netVieweModel = new Log4netVieweModel();
        }
    }
}