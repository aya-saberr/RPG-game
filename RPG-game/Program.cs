using System;
using System.Xml.Linq;

namespace RPG_Game
{
    public interface Attackable
    {
        void Attack(Character target);
    }

    public abstract class Character : Attackable
    {
        public string Name { get; protected set; }
        public int Health { get; protected set; }
        public int Level { get; protected set; }

        protected Character(string name, int health, int level)
        {
            Name = name;
            Health = health;
            Level = level;
        }

        public abstract void Attack(Character target);

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Name: " + Name + " | Health: " + Health + " | Level: " + Level);
        }
    }

    // Weapon مؤقت (رقم 8)
    public class Weapon
    {
        public int Damage { get; set; }
        public Weapon(int damage) { Damage = damage; }
    }

    public interface IHealable
    {
        void Heal(int amount);
    }

    public abstract class Hero : Character, IHealable
    {
        private const int StartingGold = 100;
        private const int MinimumDamage = 1;

        public Weapon EquippedWeapon { get; private set; }
        public int Defense { get; private set; }
        public int Exp { get; private set; }
        public int Gold { get; set; } = StartingGold;
        public int Mana { get; protected set; }

        protected int WeaponDamage => EquippedWeapon?.Damage ?? 0;

        protected Hero(string name, int health, int level, int mana)
            : base(name, health, level)
        {
            Mana = mana;
        }

        public void Heal(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name} healed {amount} HP (now {Health})");
        }

        public override void TakeDamage(int damage)
        {
            int reducedDamage = damage - Defense;

            if (reducedDamage < MinimumDamage)
                reducedDamage = MinimumDamage;

            base.TakeDamage(reducedDamage);
        }

        public void Equip(Weapon weapon) => EquippedWeapon = weapon;

        public void AddDefense(int amount) => Defense += amount;

        public void GainExp(int amount) => Exp += amount;
    }

    public class Warrior : Hero
    {
        public Warrior(string name, int health, int level, int mana)
            : base(name, health, level, mana) { }

        public override void Attack(Character target)
        {
            if (target == null) return;
            Console.WriteLine(Name + " strikes " + target.Name + " with a sword!");
            target.TakeDamage(25 + WeaponDamage);
        }
    }

    public class Mage : Hero
    {
        public Mage(string name, int health, int level, int mana)
            : base(name, health, level, mana) { }

        public override void Attack(Character target)
        {
            if (target == null) return;
            if (Mana < 10)
            {
                Console.WriteLine(Name + " has no mana!");
                return;
            }
            Mana -= 10;
            Console.WriteLine(Name + " casts a fireball on " + target.Name + "!");
            target.TakeDamage(35 + WeaponDamage);
        }
    }

    public interface IEquippable
    {
        void Equip();
        void Unequip();
    }
    public class Potion : Item, IEquippable
    {
        private int healAmount;

        public Potion(string name, int value, int healAmount) : base(name, value)
        {
            this.healAmount = healAmount;
        }
        public void Equip()
        {
            Console.WriteLine(Name + " is equipped ");
        }
        public void Unequip()
        {
            Console.WriteLine(Name + " is unequipped ");
        }
        public override void Use(Hero hero)
        {
            if (hero == null) return;
            hero.Heal(healAmount);
        }

    }

    internal class Program
    {
        private class TestCharacter : Character
        {
            public TestCharacter(string name, int health, int level)
                : base(name, health, level) { }

            public override void Attack(Character target)
            {
                if (target == null) return;
                Console.WriteLine(Name + " attacks " + target.Name);
                target.TakeDamage(10);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("--- Test 1 ---");
            Character hero = new TestCharacter("Hero", 100, 1);
            Character monster = new TestCharacter("Monster", 80, 1);
            hero.ShowInfo();
            monster.ShowInfo();
            Attackable attacker = hero;
            attacker.Attack(monster);
            monster.ShowInfo();
            monster.TakeDamage(500);
            monster.ShowInfo();

            Console.WriteLine("\n--- Test 2 ---");
            Warrior knight = new Warrior("Knight", 100, 1, 0);
            knight.TakeDamage(30);
            knight.Heal(20);
            knight.GainExp(50);
            Console.WriteLine("Exp: " + knight.Exp);

            Console.WriteLine("\n--- Test 3 ---");
            Warrior alaa = new Warrior("Alaa", 150, 3, 0);
            Mage farah = new Mage("Farah", 90, 2, 30);

            alaa.Attack(farah);
            farah.Attack(alaa);

            alaa.ShowInfo();
            farah.ShowInfo();

            Console.ReadKey();

            Console.WriteLine("\n--- Test 7 ---");
            Warrior hero = new Warrior("Alaa", 100, 3, 0);
            Potion potion = new Potion("Health Potion", 20, 30);

            hero.TakeDamage(50);
            hero.ShowInfo();

            potion.DisplayInfo();
            potion.Equip();
            potion.Use(hero);
            potion.Unequip();

            hero.ShowInfo();
        }
    }
}