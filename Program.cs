using System;
using System.Collections.Generic;
using System.Linq;

namespace HW_Modul07
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ПАТТЕРН ДЛЯ ТЕСТИРОВАНИЯ:");
                Console.WriteLine("1. Command (Умный дом)");
                Console.WriteLine("2. Template Method (Приготовление напитков)");
                Console.WriteLine("3. Mediator (Чат)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestCommand();
                        break;
                    case "2":
                        TestTemplateMethod();
                        break;
                    case "3":
                        TestMediator();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestCommand()
        {
            Console.WriteLine("\n=== ТЕСТ COMMAND (УМНЫЙ ДОМ) ===");

            // Создание пульта (Invoker)
            RemoteControl remote = new RemoteControl();

            // Создание устройств (Receivers)
            Light livingRoomLight = new Light("Гостиная");
            Door mainDoor = new Door("Входная дверь");
            AirConditioner ac = new AirConditioner();
            Television mainTv = new Television(); 
            AudioSystem audio = new AudioSystem(); 

            // Управление светом
            Console.WriteLine("\n--- Управление светом ---");
            // ИСПОЛЬЗУЕМ НОВЫЕ ИМЕНА: LightOn, LightOff
            remote.ExecuteCommand(new LightOn(livingRoomLight));
            remote.ExecuteCommand(new LightOff(livingRoomLight));
            remote.PressUndo(); 

            // Управление дверью
            Console.WriteLine("\n--- Управление дверью ---");
            // ИСПОЛЬЗУЕМ НОВЫЕ ИМЕНА: DoorOpen, DoorClose
            remote.ExecuteCommand(new DoorOpen(mainDoor));
            remote.ExecuteCommand(new DoorClose(mainDoor));

            // Управление кондиционером
            Console.WriteLine("\n--- Управление кондиционером ---");
            // ИСПОЛЬЗУЕМ НОВЫЕ ИМЕНА: AirConditionerOn, AirConditionerEco, AirConditionerOff
            remote.ExecuteCommand(new AirConditionerOn(ac));
            remote.ExecuteCommand(new AirConditionerEco(ac)); 
            remote.ExecuteCommand(new AirConditionerOff(ac));

            // Управление ТВ
            Console.WriteLine("\n--- Управление ТВ ---");
            // ИСПОЛЬЗУЕМ НОВЫЕ ИМЕНА: TelevisionOn
            remote.ExecuteCommand(new TelevisionOn(mainTv));

            // --- ТЕСТИРОВАНИЕ МАКРО-КОМАНДЫ ---
            Console.WriteLine("\n--- ТЕСТ МАКРО-КОМАНДЫ (Режим 'Кино') ---");
            
            // Создаем массив команд для макроса: 
            // Свет выключить, ТВ включить, Аудио включить
            ICommand[] partyCommands = {
                new LightOff(livingRoomLight),
                new TelevisionOn(mainTv),
                new AudioSystemOn(audio)
            };
            // ИСПОЛЬЗУЕМ НОВОЕ ИМЯ: Macro
            Macro partyMacro = new Macro(partyCommands); 
            
            remote.ExecuteCommand(partyMacro);
            
            // --- ТЕСТ ОТМЕНЫ (УДОБНО!) ---
            Console.WriteLine("\n--- ТЕСТ ОТМЕНЫ МАКРО-КОМАНДЫ ---");
            remote.PressUndo(); 

            // Тест отмены (история на несколько команд)
            Console.WriteLine("\n--- Тест истории и отмены ---");
            Console.WriteLine("Отменяем включение ТВ...");
            remote.PressUndo(); 
            Console.WriteLine("Отменяем выключение кондиционера...");
            remote.PressUndo(); 
            
            // Тест ошибки отмены
            Console.WriteLine("\n--- Тест ошибки (отмена пустой истории) ---");
            RemoteControl emptyRemote = new RemoteControl();
            emptyRemote.PressUndo();

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        static void TestTemplateMethod()
        {
            // ... (Код TemplateMethod остается прежним)
            Console.WriteLine("\n=== ТЕСТ TEMPLATE METHOD (НАПИТКИ) ===");

            // Приготовление чая
            Console.WriteLine("\n--- Приготовление чая ---");
            Beverage tea = new Tea();
            tea.PrepareRecipe();

            // Приготовление кофе (с хуком)
            Console.WriteLine("\n--- Приготовление кофе (с выбором) ---");
            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();

            // Приготовление горячего шоколада (Расширение)
            Console.WriteLine("\n--- Приготовление горячего шоколада ---");
            Beverage hotChocolate = new HotChocolate();
            hotChocolate.PrepareRecipe();

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        static void TestMediator()
        {
            Console.WriteLine("\n=== ТЕСТ MEDIATOR (ЧАТ) ===");

            // Создание посредника
            ChatRoom chatRoom = new ChatRoom();

            // Создание участников
            User user1 = new User(chatRoom, "ДимаGD");
            User user2 = new User(chatRoom, "Т.Даниил");
            User user3 = new User(chatRoom, "Никита ТИМЛИД");

            // Регистрация
            Console.WriteLine("\n--- Регистрация ---");
            chatRoom.RegisterUser(user1);
            chatRoom.RegisterUser(user2);
            chatRoom.RegisterUser(user3);

            // Обмен общими сообщениями
            Console.WriteLine("\n--- Общие сообщения ---");
            user1.SendPublic("Привет всем!");
            user2.SendPublic("Привет, Дима!");

            // Личные сообщения (Расширение)
            Console.WriteLine("\n--- Личные сообщения ---");
            user1.SendPrivate("Как дела?", "Т.Даниил");
            user2.SendPrivate("Все хорошо, спасибо!", "ДимаGD");
            user3.SendPrivate("Секретное сообщение", "ДимаGD");

            // Тест ошибки (пользователь не найден)
            Console.WriteLine("\n--- Тест ошибки (получатель не найден) ---");
            user1.SendPrivate("Ты тут?", "Абдурахман ЛЕГЕНДА");

            // Уход из чата
            Console.WriteLine("\n--- Выход из чата ---");
            chatRoom.UnregisterUser(user3);
            user1.SendPublic("Никита ушел.");

            // Тест ошибки (отправка без регистрации)
            Console.WriteLine("\n--- Тест ошибки (отправка без регистрации) ---");
            User user4 = new User(chatRoom, "Леха ГЕНИИ");
            user4.SendPublic("А я тут новенький!");

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}