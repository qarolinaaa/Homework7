using System;


public abstract class Beverage
{
    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments())
            AddCondiments();
    }

    void BoilWater() => Console.WriteLine(" Кипятим воду");
    void PourInCup() => Console.WriteLine(" Наливаем в чашку");

    protected abstract void Brew();
    protected abstract void AddCondiments();

    protected virtual bool CustomerWantsCondiments()
    {
        Console.Write("Добавить добавки (y/n)? ");
        string? answer = Console.ReadLine();
        return answer?.ToLower() == "y";
    }
}


public class Tea : Beverage
{
    protected override void Brew() => Console.WriteLine(" Завариваем чай");
    protected override void AddCondiments() => Console.WriteLine("Добавляем лимон ");
}

public class Coffee : Beverage
{
    protected override void Brew() => Console.WriteLine(" Завариваем кофе");
    protected override void AddCondiments() => Console.WriteLine("Добавляем молоко и сахар ");
}


class TemplateMethodPattern
{
    public static void Run()
    {
        Console.WriteLine("=== Приготовление чая ===");
        Beverage tea = new Tea();
        tea.PrepareRecipe();

        Console.WriteLine("\n=== Приготовление кофе ===");
        Beverage coffee = new Coffee();
        coffee.PrepareRecipe();
    }
}
