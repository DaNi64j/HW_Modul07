using System;

namespace HW_Modul07
{
    public class User
    {
        private IMediator mediator;
        public string Name { get; private set; }

        public User(IMediator mediator, string name)
        {
            this.mediator = mediator;
            this.Name = name;
        }
        public void SendPublic(string message)
        {
            Console.WriteLine($"[{Name}] отправляет всем: {message}");
            mediator.SendPublicMessage(message, this);
        }
        public void SendPrivate(string message, string receiverName)
        {
            Console.WriteLine($"[{Name}] отправляет {receiverName}: {message}");
            mediator.SendPrivateMessage(message, this, receiverName);
        }
        public void ReceivePublicMessage(string message, string senderName)
        {
            Console.WriteLine($"[{Name}] получил от {senderName}: {message}");
        }
        public void ReceivePrivateMessage(string message, string senderName)
        {
            Console.WriteLine($"[{Name}] получил личное от {senderName}: {message}");
        }
        public void ReceiveNotification(string message)
        {
            Console.WriteLine($"[{Name}] (Уведомление): {message}");
        }
    }
}