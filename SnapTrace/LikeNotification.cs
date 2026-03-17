using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnapTrace
{
    public class LikeNotification:BaseNotification
    {
        private int PostID;

        public LikeNotification(string pSender, string pTimestamp, int pPostID)
            : base(pSender, pTimestamp) // Calls parent constructor
        {
            this.PostID = pPostID;
        }

        public override string GetFormattedMessage()
        {
            return $"{Timestamp} — {Sender} liked your post #{PostID}"; 
        }

    }
}
