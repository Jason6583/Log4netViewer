using log4net.Core;
using log4net.Appender;
using Log4netViewer.Models;
using Log4netViewer.Services;
using System.Collections.ObjectModel;

namespace Log4netViewer.Commons
{
    public class LoggingEventAppender : AppenderSkeleton
    {
        public ObservableCollection<LoggingEventLight> Events { get; private set; } = new ObservableCollection<LoggingEventLight>();
        protected override void Append(LoggingEvent log4netLoggingEvent)
        {
            var loggingEvent = new LoggingEventLight(log4netLoggingEvent);
            Events.Add(loggingEvent);
        }
        public void LoadLogFile(string filePath)
        {
            foreach (var loggingEvent in Util.ReadLogFromFile(filePath))
            {
                Events.Add(loggingEvent);
            }
        }
    }
}
