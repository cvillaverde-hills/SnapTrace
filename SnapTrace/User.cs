using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnapTrace
{
    class User
    {
        // --- Attributes --- 
        public string Username { get; private set; }
        public UserStatus Status { get; private set; }

        private NotificationFeed Feed;

        // --- Constructor --- 
        public User(string pUsername)
        {
            Username = pUsername;
            Status = UserStatus.Active;
            Feed = new NotificationFeed();
        }

        // Change the user's status 
        public void SetStatus(UserStatus newStatus)
        {
            Status = newStatus;
        }

        public void ReceiveLike(string sender, string timestamp, int postID)
        {
            LikeNotification likeNotification = new LikeNotification(sender, timestamp, postID);
            bool success = Feed.Enqueue(likeNotification);
            if (!success)
            {
                Console.WriteLine("Error: Cannot add new like notification.");
            }
            else
            {
                Console.WriteLine("New Like Notification.");
            }
        }

        public void ReceiveFollow(string followerName, string timestamp)
        {
            FollowNotification followNotification = new FollowNotification(followerName, timestamp);
            bool success = Feed.Enqueue(followNotification);
            if (!success)
            {
                Console.WriteLine("Error: Cannot add new like notification.");
            }
            else
            {
                Console.WriteLine("New Follow Notification.");
            }
        }

        public void ReceiveSystemMessage(string message, string timestamp)
        {
            SystemNotification systemNotification = new SystemNotification(message, timestamp);
            bool success = Feed.Enqueue(systemNotification);
            if (!success)
            {
                Console.WriteLine("Error: Cannot add new system notification.");
            }
            else
            {
                Console.WriteLine("New System Notification.");
            }
        }
        // Remove the oldest notification 
        public void ClearOldestNotification()
        {
            Console.WriteLine($"Removed Notification: {Feed.Dequeue().GetFormattedMessage()}");
        }

        // Display the user's information 
        public void ShowProfile()
        {
            Console.WriteLine("Username: " + Username);
            Console.WriteLine("Status: " + Status);
            Console.WriteLine("Number of notifications: " + Feed.CurrentSize);
        }

        // Display all notifications 
        public void ShowAllNotifications()
        {
            Feed.ShowAll();
        }
    }
}
