using System;
using System.Collections.Generic;
using System.Linq;

namespace HW_Modul07
{
    public class ChatRoom : IMediator
    {
        private List<User> users = new List<User>();

        public void RegisterUser(User user)
        {
            if (!users.Contains(user))
            {
                users.Add(user);
                Console.WriteLine($"Система: {user.Name} присоединился к чату.");
                NotifyOthers(user, $"{user.Name} вошел в чат.");
            }
        }

        public void UnregisterUser(User user)
        {
            if (users.Contains(user))
            {
                users.Remove(user);
                Console.WriteLine($"Система: {user.Name} покинул чат.");
                NotifyOthers(user, $"{user.Name} покинул чат.");
            }
        }

        public void SendPublicMessage(string message, User sender)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine($"Ошибка: {sender.Name} не зарегистрирован в чате.");
                return;
            }

            foreach (var user in users)
            {
                if (user != sender)
                {
                    user.ReceivePublicMessage(message, sender.Name);
                }
            }
        }

        public void SendPrivateMessage(string message, User sender, string receiverName)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine($"Ошибка: {sender.Name} не зарегистрирован в чате.");
                return;
            }

            User receiver = users.FirstOrDefault(u => u.Name == receiverName);

            if (receiver != null)
            {
                receiver.ReceivePrivateMessage(message, sender.Name);
            }
            else
            {
                sender.ReceiveNotification($"Пользователь {receiverName} не найден.");
            }
        }
        private void NotifyOthers(User sender, string message)
        {
            foreach (var user in users)
            {
                if (user != sender)
                {
                    user.ReceiveNotification(message);
                }
            }
        }
    }
}