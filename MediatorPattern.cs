using System;
using System.Collections.Generic;


public interface IMediator
{
    void SendMessage(string message, User user);
    void RegisterUser(User user);
}


public class ChatRoom : IMediator
{
    private List<User> users = new();

    public void RegisterUser(User user)
    {
        users.Add(user);
        Console.WriteLine($"📢 {user.Name} присоединился к чату");
    }

    public void SendMessage(string message, User sender)
    {
        foreach (var user in users)
        {
            if (user != sender)
                Console.WriteLine($"💬 {sender.Name} → {user.Name}: {message}");
        }
    }
}


public class User
{
    private IMediator mediator;
    public string Name { get; }

    public User(IMediator mediator, string name)
    {
        this.mediator = mediator;
        Name = name;
    }

    public void Send(string message)
    {
        Console.WriteLine($" {Name} отправляет: {message}");
        mediator.SendMessage(message, this);
    }
}


class MediatorPattern
{
    public static void Run()
    {
        IMediator chat = new ChatRoom();

        var user1 = new User(chat, "Каролина");
        var user2 = new User(chat, "Аружан");
        var user3 = new User(chat, "Жаннур");

        chat.RegisterUser(user1);
        chat.RegisterUser(user2);
        chat.RegisterUser(user3);

        user1.Send("Всем привет!");
        user2.Send("Привет, Каролина!");
        user3.Send("Как дела?");
    }
}
