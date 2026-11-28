using System;
using System.Collections.Generic;
namespace RPG_Game
{
    public interface Attackable
    {
        void Attack(Character target);
    }
    public interface IHealable
    {
        void Heal(int amount);
    }
    public interface IUsable
    {
        void Use(Hero hero);
    }
    public interface IEquippable
    {
        void Equip();
        void Unequip();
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
    public class Weapon
    {
        public int Damage { get; set; }
        public Weapon(int damage)
        {
            Damage = damage;
        }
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
        protected Hero(string name, int health, int level, int mana) : base(name, health, level)
        {
            Mana = mana;
        }
        public void Heal(int amount)
        {
            Health += amount;
            Console.WriteLine(Name + " healed " + amount + " HP (now " + Health + ")");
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
        public Warrior(string name, int health, int level, int mana) : base(name, health, level, mana) { }
        public override void Attack(Character target)
        {
            if (target == null) return;
            Console.WriteLine(Name + " strikes " + target.Name + " with a sword!");
            target.TakeDamage(25 + WeaponDamage);
        }
    }
    public class Mage : Hero
    {
        public Mage(string name, int health, int level, int mana) : base(name, health, level, mana) { }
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
    public class Archer : Hero
    {
        public int Arrows { get; private set; }
        public Archer(string name, int health, int level, int mana) : base(name, health, level, mana)
        {
            Arrows = 5;
        }
        public override void Attack(Character target)
        {
            if (target == null) return;
            if (Arrows <= 0)
            {
                Console.WriteLine(Name + " has no arrows!");
                return;
            }
            Arrows--;
            Console.WriteLine(Name + " shoots an arrow at " + target.Name + "!");
            target.TakeDamage(20 + WeaponDamage);
        }
    }
    public abstract class Monster : Character
    {
        public int ExpReward { get; protected set; }
        public int GoldReward { get; protected set; }
        protected Monster(string name, int health, int level, int expReward, int goldReward) : base(name, health, level)
        {
            ExpReward = expReward;
            GoldReward = goldReward;
        }
        public abstract void Roar();
        public void GiveReward(Hero hero)
        {
            if (hero == null || Health > 0) return;
            hero.GainExp(ExpReward);
            hero.Gold += GoldReward;
            Console.WriteLine(hero.Name + " got " + ExpReward + " exp and " + GoldReward + " gold");
        }
    }

    // ===== Person 5: Goblin + Dragon =====
    public class Goblin : Monster
    {
        private const int AttackPower = 8;

        public Goblin(string name) : base(name, 40, 1, 20, 10) { }

        public bool IsWeak => Health < 15;

        public override void Attack(Character target)
        {
            if (target == null) return;
            Console.WriteLine(Name + " stabs " + target.Name + " with a rusty dagger!");
            target.TakeDamage(AttackPower);
        }

        public override void Roar()
        {
            Console.WriteLine(Name + ": Hehehe, give me your gold!");
        }
    }

    public class Dragon : Monster
    {
        private const int AttackPower = 25;
        private const int FireBreathPower = 40;

        public Dragon(string name) : base(name, 200, 10, 100, 80) { }

        public bool IsEnraged => Health < 50;

        public override void Attack(Character target)
        {
            if (target == null) return;
            Console.WriteLine(Name + " slashes " + target.Name + " with its claws!");
            target.TakeDamage(AttackPower);
        }

        public void FireBreath(Character target)
        {
            if (target == null) return;
            Console.WriteLine(Name + " breathes fire on " + target.Name + "!");
            target.TakeDamage(FireBreathPower);
        }

        public override void Roar()
        {
            Console.WriteLine(Name + ": ROOOAAAR!");
        }
    }

    public class Item : IUsable
    {
        private string _name;
        private int _value;

        public Item(string name, int value)
        {
            Name = name;
            Value = value;
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    _name = "Unknown";
                else
                    _name = value;
            }
        }

        public int Value
        {
            get { return _value; }
            set
            {
                if (value < 0)
                    _value = 0;
                else
                    _value = value;
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Item: " + Name + " | Value: " + Value);
        }

        public virtual void Use(Hero hero)
        {
            if (hero == null) return;

            Console.WriteLine(hero.Name + " used " + Name + ", but nothing happened.");
        }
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
            Console.WriteLine(Name + " is equipped");
        }

        public void Unequip()
        {
            Console.WriteLine(Name + " is unequipped");
        }

        public override void Use(Hero hero)
        {
            if (hero == null) return;

            hero.Heal(healAmount);
        }
    }

    public class Inventory
    {
        private List<Item> items = new List<Item>();
        public void AddItem(Item item)
        {
            if (item != null)
            {
                items.Add(item);
                Console.WriteLine(item.Name + " added to inventory.");
            }
        }
        public void RemoveItem(Item item)
        {
            if (items.Remove(item))
                Console.WriteLine(item.Name + " removed from inventory.");
            else
                Console.WriteLine("Item not found!");
        }
        public bool HasItem(Item item)
        {
            return items.Contains(item);
        }
        public void ShowInventory()
        {
            Console.WriteLine("\nInventory:");
            if (items.Count == 0)
                Console.WriteLine("Inventory is empty.");
            foreach (Item item in items)
                item.DisplayInfo();
        }
    }
    public class Shop
    {
        private List<Item> items = new List<Item>();
        public void AddItem(Item item)
        {
            if (item != null)
                items.Add(item);
        }
        public void ShowShop()
        {
            Console.WriteLine("\nShop:");
            if (items.Count == 0)
                Console.WriteLine("Shop is empty.");
            foreach (Item item in items)
                item.DisplayInfo();
        }
        public void BuyItem(Item item, Hero hero, Inventory inventory)
        {
            if (item == null || hero == null || inventory == null) return;
            if (!items.Contains(item))
            {
                Console.WriteLine("Item not available!");
                return;
            }
            if (hero.Gold < item.Value)
            {
                Console.WriteLine("Not enough gold!");
                return;
            }
            hero.Gold -= item.Value;
            inventory.AddItem(item);
            items.Remove(item);
            Console.WriteLine("Purchase successful!");
            Console.WriteLine("Remaining Gold: " + hero.Gold);
        }
        public void SellItem(Item item, Hero hero, Inventory inventory)
        {
            if (item == null || hero == null || inventory == null) return;
            if (!inventory.HasItem(item))
            {
                Console.WriteLine("Item not found!");
                return;
            }
            inventory.RemoveItem(item);
            hero.Gold += item.Value;
            items.Add(item);
            Console.WriteLine("Sale successful!");
            Console.WriteLine("Current Gold: " + hero.Gold);
        }
    }

    public class Battle
    {
        private Hero hero;
        private Monster monster;

        public Battle(Hero hero, Monster monster)
        {
            this.hero = hero;
            this.monster = monster;
        }

        public void StartBattle()
        {
            if (hero == null || monster == null)
            {
                Console.WriteLine("A hero and a monster are required to start a battle.");
                return;
            }

            if (hero.Health <= 0 || monster.Health <= 0)
            {
                Console.WriteLine("The hero and monster must be alive to start a battle.");
                return;
            }

            Console.WriteLine("\n--- Battle Started ---");
            Console.WriteLine(hero.Name + " vs " + monster.Name);

            while (hero.Health > 0 && monster.Health > 0)
            {
                hero.Attack(monster);

                if (monster.Health <= 0)
                    break;

                monster.Attack(hero);
            }

            if (hero.Health > 0)
            {
                Console.WriteLine(hero.Name + " won the battle!");
                monster.GiveReward(hero);
            }
            else
            {
                Console.WriteLine(hero.Name + " was defeated!");
            }

            Console.WriteLine("--- Battle Finished ---");
        }
    }

    public class Quest
    {
        public string Goal { get; set; }
        public int Reward { get; set; }
        public bool IsCompleted { get; private set; }

        public Quest(string goal, int reward)
        {
            Goal = string.IsNullOrWhiteSpace(goal) ? "Unknown goal" : goal;
            Reward = reward < 0 ? 0 : reward;
            IsCompleted = false;
        }

        public void DisplayQuest()
        {
            Console.WriteLine("Quest: " + Goal + " | Reward: " + Reward + " gold");
            Console.WriteLine("Status: " + (IsCompleted ? "Completed" : "In Progress"));
        }

        public void Complete(Hero hero)
        {
            if (hero == null || IsCompleted)
                return;

            IsCompleted = true;
            hero.Gold += Reward;

            Console.WriteLine("Quest completed: " + Goal);
            Console.WriteLine(hero.Name + " received " + Reward + " gold!");
            Console.WriteLine("Current Gold: " + hero.Gold);
        }

        
    }

    internal class Program
    {
        private class TestCharacter : Character
        {
            public TestCharacter(string name, int health, int level) : base(name, health, level) { }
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
            Character heroTest = new TestCharacter("Hero", 100, 1);
            Character monsterTest = new TestCharacter("Monster", 80, 1);
            heroTest.ShowInfo();
            monsterTest.ShowInfo();
            Attackable attacker = heroTest;
            attacker.Attack(monsterTest);
            monsterTest.ShowInfo();
            monsterTest.TakeDamage(500);
            monsterTest.ShowInfo();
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
            Console.WriteLine("\n--- Test 4 ---");
            Archer robin = new Archer("Robin", 100, 2, 20);
            Character wolf = new TestCharacter("Wolf", 50, 1);
            robin.Attack(wolf);
            wolf.Attack(robin);
            robin.Attack(wolf);
            robin.Attack(wolf);
            robin.ShowInfo();
            wolf.ShowInfo();
            Console.WriteLine("\n--- Test 5: Inventory and Shop ---");
            Warrior player = new Warrior("Alaa", 100, 3, 0);
            Inventory inventory = new Inventory();
            Shop shop = new Shop();
            Item sword = new Item("Iron Sword", 40);
            Potion potion = new Potion("Health Potion", 20, 30);
            shop.AddItem(sword);
            shop.AddItem(potion);
            Console.WriteLine("Starting Gold: " + player.Gold);
            shop.ShowShop();
            shop.BuyItem(sword, player, inventory);
            shop.BuyItem(potion, player, inventory);
            inventory.ShowInventory();
            potion.Use(player);
            shop.SellItem(sword, player, inventory);
            inventory.ShowInventory();
            shop.ShowShop();
            Console.WriteLine("Final Gold: " + player.Gold);

            Console.WriteLine("\n--- Test 6: Monsters ---");
            Goblin goblin = new Goblin("Goblin");
            Dragon dragon = new Dragon("Dragon");
            goblin.Roar();
            dragon.Roar();
            alaa.Attack(goblin);
            alaa.Attack(goblin);
            goblin.GiveReward(alaa);
            dragon.FireBreath(alaa);
            alaa.ShowInfo();
            Console.WriteLine("\n--- Test 7: Battle ---");
            Warrior battleHero = new Warrior("Arthur", 100, 3, 0);
            Goblin battleMonster = new Goblin("Goblin");
            battleHero.ShowInfo();
            battleMonster.ShowInfo();
            Battle battle = new Battle(battleHero, battleMonster);
            battle.StartBattle();
            battleHero.ShowInfo();
            battleMonster.ShowInfo();
            Console.WriteLine("\n--- Test 8: Quest ---");
            Quest quest = new Quest("Defeat the Goblin", 50);
            quest.DisplayQuest();
            if (battleMonster.Health <= 0) quest.Complete(battleHero);
            quest.DisplayQuest();
            Console.WriteLine("Hero's Final Gold: " + battleHero.Gold);
            Console.WriteLine("Hero's Final Exp: " + battleHero.Exp);

            Console.ReadKey();
        }
    }
}
