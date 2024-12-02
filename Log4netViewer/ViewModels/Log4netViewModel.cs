using log4net;
using Log4netViewer.Commons;
using System.Windows.Input;


namespace Log4netViewer.ViewModels
{
    public class Log4netVieweModel : BindableBase
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Log4netVieweModel));
        public LoggingEventAppender Appender
        {
            get
            {
                return LogManager.GetRepository().GetAppenders().FirstOrDefault(a => a is LoggingEventAppender) as LoggingEventAppender;
            }
        }

        private ICommand logFatalCommand;
        public ICommand LogFatalCommand
        {
            get { return this.logFatalCommand ?? (this.logFatalCommand = new RelayCommand(this.DoLogFatal)); }
        }
        private void DoLogFatal()
        {
            log.Fatal("Log Fatal !!!", new Exception("Fatal"));
        }

        private ICommand logErrorCommand;
        public ICommand LogErrorCommand
        {
            get { return this.logErrorCommand ?? (this.logErrorCommand = new RelayCommand(this.LogError)); }
        }
        private void LogError()
        {
            log.Error("Log Error !!!", new Exception("Error"));
        }

        private ICommand logWarnCommand;
        public ICommand LogWarnCommand
        {
            get { return this.logWarnCommand ?? (this.logWarnCommand = new RelayCommand(this.LogWarn)); }
        }
        private void LogWarn()
        {
            log.Warn("Log Warn !!!");
        }

        private ICommand logInfoCommand;
        public ICommand LogInfoCommand
        {
            get { return this.logInfoCommand ?? (this.logInfoCommand = new RelayCommand(this.LogInfo)); }
        }
        private void LogInfo()
        {
            log.Info("Log Info !!!");
        }
    }
}
