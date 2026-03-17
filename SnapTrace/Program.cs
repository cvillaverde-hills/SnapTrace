using SnapTrace;
using System;

class Program
{
    static void Main()
    {
        string Timestamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        var user1 = new User("Daniel");
        var user2 = new User("Jimmy");

        user1.ReceiveLike("Jimmy", Timestamp(), 101);
        user1.ReceiveFollow("Alice", Timestamp());
        user1.ReceiveSystemMessage("Your account has been updated.", Timestamp());
        user1.ShowProfile();
        user1.ReceiveLike("Bob", Timestamp(), 102);
        user1.ReceiveFollow("Carol", Timestamp());
        user1.ReceiveSystemMessage("Your password will expire soon.", Timestamp());

        user1.ShowAllNotifications();
    }
}
