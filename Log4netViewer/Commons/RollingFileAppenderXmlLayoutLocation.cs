using log4net.Layout;
using log4net.Appender;

namespace Log4netViewer.Commons
{
    public class RollingFileAppenderXmlLayoutLocation : RollingFileAppender
    {
        public RollingFileAppenderXmlLayoutLocation() : base()
        {
            Layout = new XmlLayout(true);
        }
    }
}
