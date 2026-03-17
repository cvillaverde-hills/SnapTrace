using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnapTrace
{
    public abstract class BaseNotification
    {
        public string Sender { get; protected set; }
        public string Timestamp { get; protected set; }

        public BaseNotification(string pSender, string pTimestamp)
        {
            Sender = pSender;
            Timestamp = pTimestamp;
        }

        // Abstract: No body. Subclasses MUST implement this. 
        public abstract string GetFormattedMessage();

        // Virtual: Has a body. Subclasses CAN implement this. 
        public virtual string GetSummary()
        {
            return $"From {Sender} at {Timestamp}";
        }
    }

}
