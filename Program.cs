using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выбери паттерн для демонстрации:");
        Console.WriteLine("1 - Command");
        Console.WriteLine("2 - Template Method");
        Console.WriteLine("3 - Mediator");
        Console.Write("\nВвод: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1": CommandPattern.Run(); break;
            case "2": TemplateMethodPattern.Run(); break;
            case "3": MediatorPattern.Run(); break;
            default: Console.WriteLine(" Неверный выбор."); break;
        }
    }
}

