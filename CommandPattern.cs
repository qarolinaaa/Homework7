using System;
using System.Collections.Generic;


public interface ICommand
{
    void Execute();
    void Undo();
}


public class Light
{
    public void On() => Console.WriteLine(" Свет включен");
    public void Off() => Console.WriteLine(" Свет выключен");
}

public class Door
{
    public void Open() => Console.WriteLine(" Дверь открыта");
    public void Close() => Console.WriteLine(" Дверь закрыта");
}

public class Thermostat
{
    private int temperature = 22;
    public void Increase() { temperature++; Console.WriteLine($" Температура увеличена до {temperature}°C"); }
    public void Decrease() { temperature--; Console.WriteLine($" Температура уменьшена до {temperature}°C"); }
}


public class LightOnCommand : ICommand
{
    private Light light;
    public LightOnCommand(Light light) => this.light = light;
    public void Execute() => light.On();
    public void Undo() => light.Off();
}

public class DoorOpenCommand : ICommand
{
    private Door door;
    public DoorOpenCommand(Door door) => this.door = door;
    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

public class IncreaseTempCommand : ICommand
{
    private Thermostat thermostat;
    public IncreaseTempCommand(Thermostat thermostat) => this.thermostat = thermostat;
    public void Execute() => thermostat.Increase();
    public void Undo() => thermostat.Decrease();
}


public class RemoteControl
{
    private Stack<ICommand> history = new();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void UndoLastCommand()
    {
        if (history.Count > 0)
        {
            var last = history.Pop();
            Console.WriteLine("↩️ Отмена последней команды:");
            last.Undo();
        }
        else
        {
            Console.WriteLine("⚠️ Нет команд для отмены!");
        }
    }
}


class CommandPattern
{
    public static void Run()
    {
        var light = new Light();
        var door = new Door();
        var thermostat = new Thermostat();
        var remote = new RemoteControl();

        remote.ExecuteCommand(new LightOnCommand(light));
        remote.ExecuteCommand(new DoorOpenCommand(door));
        remote.ExecuteCommand(new IncreaseTempCommand(thermostat));

        remote.UndoLastCommand();
        remote.UndoLastCommand();
    }
}
