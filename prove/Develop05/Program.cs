using System;

class Program
{
    private GoalManager _goalManager = new GoalManager();
    static void Main(string[] args)
    {
        Program program = new Program();
        program.DisplayMenu();
    }

    public void DisplayMenu()
    {
        _goalManager.Start();
    }
}