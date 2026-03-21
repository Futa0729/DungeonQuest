using FinalBattler.Character.Upgrades;
using FinalBattler.Interfaces;

namespace FinalBattler.Character
{
    public class Hero : Creations, IHero
    {
        public int Health { get; set; }
        public int Power { get; set; }
        public int Luck { get; set; }
        public int Mana { get; set; }
        public int ExperienceRemaining { get; set; }
        public CombatClass CombatClass { get; set; }
        public List<Item> Items { get; set; }
        public List<Skill> Skills { get; set; }
        public List<Spell> Spells { get; set; }
        public List<Equipment> Equipment { get; set; }

        public Hero()
        {
            Name = "Unknown";
            Level = 0;
            Health = 1;
            Power = 1;
            Luck = 1;
            Mana = 1;
            ExperienceRemaining = 0;
            CombatClass = CombatClass.None;
            Items = new List<Item>();
            Skills = new List<Skill>();
            Spells = new List<Spell>();
            Equipment = new List<Equipment>();

            CalculateTotals();
        }
        
        public void LevelUp()
        {
            Random rand = new Random();

            switch (CombatClass)
            {
                case CombatClass.Wizard:
                    Health += rand.Next(1,16);
                    Power += rand.Next(3,6);
                    Luck += rand.Next(1,4);
                    break;

                case CombatClass.Warrior:
                    Health += rand.Next(10,21);
                    Power += rand.Next(1,4);
                    Luck += rand.Next(1,4);
                    break;
                    
                case CombatClass.Rogue:
                    Health += rand.Next(1,16);
                    Power += rand.Next(1,4);
                    Luck += rand.Next(3,6);
                    break;
            }
            Level++;
            CalculateTotals();
        }

        public void CalculateTotals()
        {
            TotalHealth = Health;
            TotalPower = Power;
            TotalLuck = Luck;

            foreach (Equipment eq in Equipment)
            {
                switch (eq.StatBoostType)
                {
                    case StatBoostType.Health:
                        TotalHealth += eq.BoostValue;
                        break;
                    case StatBoostType.Power:
                        TotalPower += eq.BoostValue;
                        break;
                    case StatBoostType.Luck:
                        TotalLuck += eq.BoostValue;
                        break;
                }
            }
        }

        public void DisplayStats(bool showTotalStats = false)
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Level: {Level}");

            if (!showTotalStats)
            {
                Console.WriteLine($"Health: {Health}");
                Console.WriteLine($"Power: {Power}");
                Console.WriteLine($"Luck: {Luck}");
            }
            else
            {
                Console.WriteLine($"Health: {TotalHealth}");
                Console.WriteLine($"Power: {TotalPower}");
                Console.WriteLine($"Luck: {TotalLuck}");
            }

            Console.WriteLine();
        }
    }
}
