using System;
using System.Collections.Generic;
namespace MediatorChat
{
    interface IMediator
    {
        void Register(User u);
        void Unregister(User u);
        void SendToAll(string from, string message);
        void SendPrivate(string from, string to, string message);
    }
    class ChatMediator : IMediator
    {
        private readonly Dictionary<string, User> users = new();
        public void Register(User u)
        {
            if (u == null) return;
            if (users.ContainsKey(u.Name)) { Console.WriteLine($"Пользователь с именем '{u.Name}' уже зарегистрирован."); return; }
            users[u.Name] = u;
            u.SetMediator(this);
            BroadcastSystemMessage($"{u.Name} присоединился к чату.");
        }
        public void Unregister(User u)
        {
            if (u == null) return;
            if (users.Remove(u.Name))
            {
                BroadcastSystemMessage($"{u.Name} покинул чат.");
                u.SetMediator(null);
            }
            else Console.WriteLine($"Пользователь '{u.Name}' не найден.");
        }
        public void SendToAll(string from, string message)
        {
            if (!users.ContainsKey(from)) { Console.WriteLine($"Отправитель '{from}' не в чате."); return; }
            foreach (var kv in users)
                if (kv.Key != from) kv.Value.Receive(from, message);
        }
        public void SendPrivate(string from, string to, string message)
        {
            if (!users.ContainsKey(from)) { Console.WriteLine($"Отправитель '{from}' не в чате."); return; }
            if (!users.ContainsKey(to)) { Console.WriteLine($"Получатель '{to}' не найден."); return; }
            users[to].Receive(from, message);
        }
        private void BroadcastSystemMessage(string msg)
        {
            foreach (var kv in users) kv.Value.Receive("Система", msg);
        }
    }
    class User
    {
        public string Name { get; }
        private IMediator mediator;
        public User(string name) => Name = name;
        public void SetMediator(IMediator m) => mediator = m;
        public void SendToAll(string message)
        {
            if (mediator == null) { Console.WriteLine($"[{Name}] Вы не подключены к чату."); return; }
            mediator.SendToAll(Name, message);
        }
        public void SendPrivate(string to, string message)
        {
            if (mediator == null) { Console.WriteLine($"[{Name}] Вы не подключены к чату."); return; }
            mediator.SendPrivate(Name, to, message);
        }
        public void Receive(string from, string message) => Console.WriteLine($"[{Name}] {from}: {message}");
    }
    class Program
    {
        static void Main()
        {
            var mediator = new ChatMediator();
            var alice = new User("Алиса");
            var bob = new User("Боб");
            var charlie = new User("Чарли");
            mediator.Register(alice);
            mediator.Register(bob);
            alice.SendToAll("Всем привет!");
            bob.SendPrivate("Алиса", "Привет, Алиса!");
            mediator.Register(charlie);
            charlie.SendToAll("Рад присоединиться!");
            Console.WriteLine("\nПробуем отправить личное сообщение несуществующему:");
            alice.SendPrivate("НеКто", "Тест");
            Console.WriteLine("\nВыход Боба из чата:");
            mediator.Unregister(bob);
            Console.WriteLine("\nБоб пытается отправить сообщение после выхода:");
            bob.SendToAll("Я всё ещё здесь?");
        }
    }
}