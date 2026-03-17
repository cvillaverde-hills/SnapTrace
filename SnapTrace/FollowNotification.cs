using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnapTrace
{
    public class FollowNotification:BaseNotification 
    {
        private string NewFollower;

        public FollowNotification(string pSender, string pTimestamp) : base(pSender, pTimestamp)
        {
            NewFollower = pSender;
        }

        public override string GetFormattedMessage()
        {
            return $"{Timestamp} — {NewFollower} started following you.";
        }
    }
}
