using System;

class GameTimer
{
    private int seconds;
    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }

        seconds--;

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

class Program
{
    static void ShowTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        GameTimer timer = new GameTimer(3);
        timer.TimeUp += ShowTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}
