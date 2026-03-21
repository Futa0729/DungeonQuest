using FinalBattler.Character;

public class Program
{
    static void Main()
    {
        Hero hero = new Hero();

        hero.Name = "Futa";
        hero.CombatClass = CombatClass.Wizard;

        Console.WriteLine("=== Hero Status ===");
        hero.DisplayStats();

        hero.LevelUp();
        Console.WriteLine("--- After Level Up ---");
        hero.DisplayStats();
    }
}

