namespace SnapTrace
{
    class NotificationFeed
    {
        public const int MaxCapacity = 5;

        private BaseNotification[] feedArray = new BaseNotification[MaxCapacity];
        private int front;
        private int rear;
        public int CurrentSize { get; private set; }

        public NotificationFeed()
        {
            front = 0;
            rear = 0;
            CurrentSize = 0;
        }

        public bool Enqueue(BaseNotification n)
        {
            if (CurrentSize == MaxCapacity)
            {
                Dequeue();
            }
            feedArray[rear] = n;
            rear = (rear + 1) % MaxCapacity;
            CurrentSize = CurrentSize + 1;
            return true;
        }

        public BaseNotification Dequeue()
        {
            if (CurrentSize == 0)
            {
                return null;
            }

            BaseNotification temp = feedArray[front];
            feedArray[front] = null;
            front = (front + 1) % MaxCapacity;
            CurrentSize = CurrentSize - 1;
            return temp;
        }

        public void ShowAll()
        {
            if (CurrentSize == 0)
            {
                Console.WriteLine("Feed empty");
                return;
            }

            int index = front;
            for (int i = 0; i < CurrentSize; i++)
            {
                Console.WriteLine(feedArray[index].GetFormattedMessage());
                index = (index + 1) % MaxCapacity;
            }
        }
    }
}
