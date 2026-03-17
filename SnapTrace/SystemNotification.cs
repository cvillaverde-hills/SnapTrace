using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnapTrace
{
    class SystemNotification : BaseNotification
    {
        private string SystemMessage;
        public SystemNotification(string pMsg, string pTime) : base("SYSTEM", pTime) 
        {
            SystemMessage = pMsg;
        }

        public override string GetFormattedMessage()
        {
            return $"{Timestamp} — SYSTEM: {SystemMessage}";
        }

        public override string GetSummary()
        {
            return $"SYS at {Timestamp}";
        }
        
    }

}
