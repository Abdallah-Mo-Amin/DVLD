using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    static class clsDataAccessSettings
    {
        //public static string connectionString = "Server=.;Database=DVLD;User ID =sa;Password=sa123456";
        public static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        public static void LogTheErrorInTheEvevtViewer(string Message, EventLogEntryType eventLogEntryType)
        {
            string sourseName = "DVLD";

            if (!EventLog.SourceExists(sourseName))
            {
                EventLog.CreateEventSource(sourseName, "Application");
            }

            EventLog.WriteEntry(sourseName, Message, eventLogEntryType);
        }

    }
}
