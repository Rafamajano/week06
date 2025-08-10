using System;

// 🎯 Bonus Feature: Player levels up every 1000 points.
// Explained in GoalManager.cs under DisplayPlayerInfo.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}