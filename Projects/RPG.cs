using System;
using System.Collections.Generic;

enum Difficulty
{
    Sandbox, Easy, Normal, Hard
}

enum ItemCategory
{
    Knives, Swords, Staffs, Firearms,
    Helmets, Chestplates, Pants, Gloves, Boots, Potions
}

abstract class Item
{
    private readonly string name;

    public string Name
    {
        get
        {
            return name;
        }
    }

    private readonly string description;

    public string Description
    {
        get
        {
            return description;
        }
    }

    private readonly int price;

    public int Price
    {
        get
        {
            return price;
        }
    }

    private readonly ItemCategory category;

    public ItemCategory Category
    {
        get
        {
            return category;
        }
    }

    protected Item(string name, string description, int price, ItemCategory category)
    {
        this.name = name;
        this.description = description;
        this.price = price;
        this.category = category;
    }

    public int GetSellPrice()
    {
        return Price / 4;
    }

    public abstract string GetStats();
}

class Weapon : Item
{
    private readonly int damage;

    public int Damage
    {
        get
        {
            return damage;
        }
    }

    private readonly int strength;

    public int Strength
    {
        get
        {
            return strength;
        }
    }

    private readonly int defense;

    public int Defense
    {
        get
        {
            return defense;
        }
    }

    private readonly int agility;

    public int Agility
    {
        get
        {
            return agility;
        }
    }

    private readonly int shotsPerBattle;

    public int ShotsPerBattle
    {
        get
        {
            return shotsPerBattle;
        }
    }

    public Weapon(string name, string description, int price, ItemCategory category,
                  int damage, int strength = 0, int defense = 0, int agility = 0,
                  int shotsPerBattle = 0)
        : base(name, description, price, category)
    {
        this.damage = damage;
        this.strength = strength;
        this.defense = defense;
        this.agility = agility;
        this.shotsPerBattle = shotsPerBattle;
    }

    public override string GetStats()
    {
        string stats;
        if (Category == ItemCategory.Firearms)
        {
            stats = $"Урон {Damage}";
        }
        else
        {
            stats = $"Урон +{Damage}";
        }
        if (Strength > 0)
        {
            stats += $", сила +{Strength}";
        }
        if (Defense > 0)
        {
            stats += $", защита +{Defense}";
        }
        if (Agility > 0)
        {
            stats += $", ловкость +{Agility}";
        }
        if (ShotsPerBattle > 0)
        {
            stats += $", выстрелов за бой {ShotsPerBattle}";
        }
        return stats;
    }
}

class Armor : Item
{
    private readonly int defense;

    public int Defense
    {
        get
        {
            return defense;
        }
    }

    private readonly int agility;

    public int Agility
    {
        get
        {
            return agility;
        }
    }

    private readonly int strength;

    public int Strength
    {
        get
        {
            return strength;
        }
    }

    public Armor(string name, string description, int price, ItemCategory category,
                 int defense, int agility = 0, int strength = 0)
        : base(name, description, price, category)
    {
        this.defense = defense;
        this.agility = agility;
        this.strength = strength;
    }

    public override string GetStats()
    {
        string stats = $"Защита +{Defense}";
        if (Agility > 0)
        {
            stats += $", ловкость +{Agility}";
        }
        if (Strength > 0)
        {
            stats += $", сила +{Strength}";
        }
        return stats;
    }
}

class Potion : Item
{
    private readonly int healing;

    public int Healing
    {
        get
        {
            return healing;
        }
    }

    public Potion(string name, string description, int price, int healing)
        : base(name, description, price, ItemCategory.Potions)
    {
        this.healing = healing;
    }

    public override string GetStats()
    {
        return $"Здоровье +{Healing}";
    }
}

abstract class Character
{
    private readonly string name;

    public string Name
    {
        get
        {
            return name;
        }
    }

    private int health;

    public int Health
    {
        get
        {
            return health;
        }

        protected set
        {
            health = value;
        }
    }

    private readonly int maxHealth;

    public int MaxHealth
    {
        get
        {
            return maxHealth;
        }
    }

    private int strength;

    public int Strength
    {
        get
        {
            return strength;
        }

        protected set
        {
            strength = value;
        }
    }

    private int agility;

    public int Agility
    {
        get
        {
            return agility;
        }

        protected set
        {
            agility = value;
        }
    }

    private int damage;

    public int Damage
    {
        get
        {
            return damage;
        }

        protected set
        {
            damage = value;
        }
    }

    private int defense;

    public int Defense
    {
        get
        {
            return defense;
        }

        protected set
        {
            defense = value;
        }
    }

    private int maxDefense;

    public int MaxDefense
    {
        get
        {
            return maxDefense;
        }

        protected set
        {
            maxDefense = value;
        }
    }

    protected Character(string name, int health, int strength, int agility, int damage)
    {
        this.name = name;
        Health = health;
        this.maxHealth = health;
        Strength = strength;
        Agility = agility;
        Damage = damage;
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void TakeDamage(int damage)
    {
        int blocked = Math.Min(Defense, damage);
        Defense -= blocked;
        Health = Math.Max(0, Health - (damage - blocked));
    }

    public void RestoreDefense()
    {
        Defense = MaxDefense;
    }
}

class Player : Character
{
    private const int BaseStrength = 5;
    private const int BaseAgility = 5;
    public const int BaseDamage = 10;

    private int money;

    public int Money
    {
        get
        {
            return money;
        }

        set
        {
            money = value;
        }
    }

    private int level;

    public int Level
    {
        get
        {
            return level;
        }

        private set
        {
            level = value;
        }
    }

    private readonly List<Item> inventory = new List<Item>();

    public List<Item> Inventory
    {
        get
        {
            return inventory;
        }
    }

    private Weapon? equippedWeapon;

    public Weapon? EquippedWeapon
    {
        get
        {
            return equippedWeapon;
        }

        private set
        {
            equippedWeapon = value;
        }
    }

    private readonly List<Armor> equippedArmor = new List<Armor>();

    public List<Armor> EquippedArmor
    {
        get
        {
            return equippedArmor;
        }
    }

    public Player(string name, int money)
        : base(name, 100, BaseStrength, BaseAgility, BaseDamage)
    {
        Money = money;
    }

    public void GainLevel()
    {
        Level++;
    }

    public bool EquipWeapon(Weapon weapon)
    {
        if (!Inventory.Remove(weapon))
        {
            return false;
        }

        if (EquippedWeapon != null)
        {
            Inventory.Add(EquippedWeapon);
        }
        EquippedWeapon = weapon;
        UpdateStats();
        return true;
    }

    public bool EquipArmor(Armor armor)
    {
        if (!Inventory.Remove(armor))
        {
            return false;
        }

        for (int i = 0; i < EquippedArmor.Count; i++)
        {
            if (EquippedArmor[i].Category == armor.Category)
            {
                Inventory.Add(EquippedArmor[i]);
                EquippedArmor.RemoveAt(i);
                break;
            }
        }

        EquippedArmor.Add(armor);
        UpdateStats();
        return true;
    }

    public void UnequipWeapon()
    {
        if (EquippedWeapon == null)
        {
            return;
        }

        Inventory.Add(EquippedWeapon);
        EquippedWeapon = null;
        UpdateStats();
    }

    public void UnequipArmor(Armor armor)
    {
        if (!EquippedArmor.Remove(armor))
        {
            return;
        }

        Inventory.Add(armor);
        UpdateStats();
    }

    public bool UsePotion(Potion potion)
    {
        if (Health == MaxHealth)
        {
            return false;
        }

        if (!Inventory.Remove(potion))
        {
            return false;
        }

        Health = Math.Min(MaxHealth, Health + potion.Healing);
        return true;
    }

    private void UpdateStats()
    {
        Strength = BaseStrength;
        Agility = BaseAgility;
        Damage = BaseDamage;
        MaxDefense = 0;

        Weapon? weapon = EquippedWeapon;
        if (weapon != null)
        {
            Strength += weapon.Strength;
            Agility += weapon.Agility;
            MaxDefense += weapon.Defense;
            if (weapon.Category == ItemCategory.Firearms)
            {
                Damage = weapon.Damage;
            }
            else
            {
                Damage = BaseDamage + weapon.Damage;
            }
        }

        foreach (Armor armor in EquippedArmor)
        {
            Strength += armor.Strength;
            Agility += armor.Agility;
            MaxDefense += armor.Defense;
        }

        Defense = Math.Min(Defense, MaxDefense);
    }
}

class Enemy : Character
{
    private readonly string description;

    public string Description
    {
        get
        {
            return description;
        }
    }

    private readonly int reward;

    public int Reward
    {
        get
        {
            return reward;
        }
    }

    private readonly int chance;

    public int Chance
    {
        get
        {
            return chance;
        }
    }

    public Enemy(string name, string description, int health, int strength, int agility,
                 int damage, int reward, int chance)
        : base(name, health, strength, agility, damage)
    {
        this.description = description;
        this.reward = reward;
        this.chance = chance;
    }
}

class Shop
{
    private readonly List<Item> items;

    public Shop()
    {
        items = Catalog.CreateItems();
    }

    public List<Item> GetItems(ItemCategory category)
    {
        List<Item> available = new List<Item>();
        foreach (Item item in items)
        {
            if (item.Category == category)
            {
                available.Add(item);
            }
        }
        return available;
    }

    public bool BuyItem(Player player, Item item)
    {
        if (!items.Contains(item))
        {
            return false;
        }

        if (player.Money < item.Price)
        {
            return false;
        }

        if (item is Potion)
        {
            Potion potion = (Potion)item;
            player.Inventory.Add(new Potion(potion.Name, potion.Description, potion.Price, potion.Healing));
        }
        else
        {
            items.Remove(item);
            player.Inventory.Add(item);
        }

        player.Money -= item.Price;
        return true;
    }

    public bool SellItem(Player player, Item item)
    {
        if (!player.Inventory.Remove(item))
        {
            return false;
        }

        player.Money += item.GetSellPrice();
        return true;
    }
}

class Battle
{
    private readonly Player player;
    private readonly Difficulty difficulty;
    private readonly List<Enemy> enemies;
    private readonly Random random = new Random();

    private int shotsLeft;

    public int ShotsLeft
    {
        get
        {
            return shotsLeft;
        }

        private set
        {
            shotsLeft = value;
        }
    }

    public Battle(Player player, Difficulty difficulty)
    {
        this.player = player;
        this.difficulty = difficulty;
        enemies = Catalog.CreateEnemies();
    }

    public Enemy StartBattle()
    {
        player.RestoreDefense();
        Weapon? weapon = player.EquippedWeapon;
        ShotsLeft = 0;
        if (weapon != null)
        {
            ShotsLeft = weapon.ShotsPerBattle;
        }

        int roll = random.Next(100);
        Enemy chosen = enemies[0];
        foreach (Enemy enemy in enemies)
        {
            if (roll < enemy.Chance)
            {
                chosen = enemy;
                break;
            }
            roll -= enemy.Chance;
        }

        return new Enemy(chosen.Name, chosen.Description, chosen.MaxHealth, chosen.Strength,
                         chosen.Agility, chosen.Damage, chosen.Reward, chosen.Chance);
    }

    public int Attack(Character attacker, Character defender)
    {
        bool isPlayer = attacker == player;
        int damage = attacker.Damage;

        if (isPlayer && player.EquippedWeapon != null && player.EquippedWeapon.ShotsPerBattle > 0)
        {
            if (ShotsLeft > 0)
            {
                ShotsLeft--;
            }
            else
            {
                damage = Player.BaseDamage;
            }
        }

        if (!Check(attacker.Strength, defender.Strength, isPlayer))
        {
            return 0;
        }

        defender.TakeDamage(damage);
        return damage;
    }

    public bool TryEscape(Enemy enemy)
    {
        return Check(player.Agility, enemy.Agility, true);
    }

    private bool Check(int value, int target, bool isPlayer)
    {
        int minimum = -2;
        if (isPlayer)
        {
            if (difficulty == Difficulty.Easy)
            {
                minimum = -1;
            }
            else if (difficulty == Difficulty.Hard)
            {
                minimum = -3;
            }
        }

        int modifier = random.Next(minimum, minimum + 4);
        int result = value + modifier;
        return result >= target;
    }
}

class Program
{
    private const int Back = -1;
    private const int Home = -2;
    private const int WinningLevel = 10;

    private readonly Player player;
    private readonly Shop shop;
    private readonly Battle battle;
    private readonly Difficulty difficulty;

    private Program(Player player, Difficulty difficulty)
    {
        this.player = player;
        this.difficulty = difficulty;
        shop = new Shop();
        battle = new Battle(player, difficulty);
    }

    static void Main()
    {
        Difficulty difficulty = (Difficulty)Choose("Выбери сложность",
            new string[] { "Песочница", "Лёгкий", "Нормальный", "Сложный" });

        int money = 25;
        if (difficulty == Difficulty.Sandbox)
        {
            string? input;
            do
            {
                Console.Clear();
                Console.WriteLine("Стартовое количество монет");
                input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }
            }
            while (!int.TryParse(input, out money) || money < 0);
        }

        string? name;
        do
        {
            Console.Clear();
            Console.WriteLine("Имя персонажа");
            name = Console.ReadLine();
            if (name == null)
            {
                return;
            }
        }
        while (string.IsNullOrWhiteSpace(name));

        Program game = new Program(new Player(name.Trim(), money), difficulty);
        game.MainMenu();
    }

    private void MainMenu()
    {
        string[] options;
        if (difficulty == Difficulty.Sandbox)
        {
            options = new string[] { "Магазин", "Игрок", "Выход" };
        }
        else
        {
            options = new string[] { "Магазин", "Игрок", "Бой", "Выход" };
        }

        while (true)
        {
            int choice = Choose("Главное меню", options);
            if (choice == 0)
            {
                ShopMenu();
            }
            else if (choice == 1)
            {
                PlayerMenu();
            }
            else if (choice == 2 && difficulty != Difficulty.Sandbox)
            {
                if (!BattleMenu())
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }
    }

    private void ShopMenu()
    {
        while (true)
        {
            int choice = Choose($"Магазин\nМонеты {player.Money}",
                new string[] { "Оружие", "Броня", "Зелья", "Продать" }, true);
            if (choice == Back)
            {
                return;
            }

            bool goHome;
            if (choice == 0)
            {
                goHome = CategoryMenu("Оружие", new string[] { "Ножи", "Мечи", "Посохи", "Пистолеты" },
                    new ItemCategory[] { ItemCategory.Knives, ItemCategory.Swords, ItemCategory.Staffs, ItemCategory.Firearms });
            }
            else if (choice == 1)
            {
                goHome = CategoryMenu("Броня", new string[] { "Шлемы", "Нагрудники", "Штаны", "Перчатки", "Ботинки" },
                    new ItemCategory[] { ItemCategory.Helmets, ItemCategory.Chestplates, ItemCategory.Pants, ItemCategory.Gloves, ItemCategory.Boots });
            }
            else if (choice == 2)
            {
                goHome = BuyMenu("Зелья", ItemCategory.Potions);
            }
            else
            {
                goHome = SellMenu();
            }

            if (goHome)
            {
                return;
            }
        }
    }

    private bool CategoryMenu(string title, string[] names, ItemCategory[] categories)
    {
        while (true)
        {
            int choice = Choose(title, names, true, true);
            if (choice < 0)
            {
                return choice == Home;
            }
            if (BuyMenu(names[choice], categories[choice]))
            {
                return true;
            }
        }
    }

    private bool BuyMenu(string title, ItemCategory category)
    {
        string message = "";
        while (true)
        {
            List<Item> items = shop.GetItems(category);
            string heading = $"{title}\nМонеты {player.Money}";
            if (message != "")
            {
                heading += "\n" + message;
            }
            if (items.Count == 0)
            {
                heading += "\nНет товаров";
            }

            int choice = Choose(heading, PriceRows(items, false), true, true);
            if (choice < 0)
            {
                return choice == Home;
            }

            Item item = items[choice];
            int action = Choose(ItemDetails(item) + $"\nЦена {item.Price} монет", new string[] { "Купить" }, true, true);
            if (action == Home)
            {
                return true;
            }
            if (action == Back)
            {
                continue;
            }

            if (shop.BuyItem(player, item))
            {
                message = "Куплено";
            }
            else
            {
                message = "Не хватает монет";
            }
        }
    }

    private bool SellMenu()
    {
        string message = "";
        while (true)
        {
            string heading = $"Продажа\nМонеты {player.Money}";
            if (message != "")
            {
                heading += "\n" + message;
            }
            if (player.Inventory.Count == 0)
            {
                heading += "\nИнвентарь пуст";
            }

            int choice = Choose(heading, PriceRows(player.Inventory, true), true, true);
            if (choice < 0)
            {
                return choice == Home;
            }

            Item item = player.Inventory[choice];
            int action = Choose(ItemDetails(item) + $"\nПолучишь {item.GetSellPrice()} монет",
                new string[] { "Продать" }, true, true);
            if (action == Home)
            {
                return true;
            }
            if (action == Back)
            {
                continue;
            }

            if (shop.SellItem(player, item))
            {
                message = "Продано";
            }
        }
    }

    private void PlayerMenu()
    {
        while (true)
        {
            string heading = $"{player.Name}\nЗдоровье {player.Health}/{player.MaxHealth}\n" +
                $"Сила {player.Strength}\nЛовкость {player.Agility}\nУрон {player.Damage}\n" +
                $"Защита {player.Defense}/{player.MaxDefense}\nМонеты {player.Money}";
            if (difficulty != Difficulty.Sandbox)
            {
                heading += $"\nУровень {player.Level}/{WinningLevel}";
            }

            int choice = Choose(heading, new string[] { "Инвентарь", "Снаряжение" }, true);
            if (choice == Back)
            {
                return;
            }
            if (choice == 0 && InventoryMenu())
            {
                return;
            }
            if (choice == 1 && EquipmentMenu())
            {
                return;
            }
        }
    }

    private bool InventoryMenu()
    {
        string message = "";
        while (true)
        {
            string heading;
            if (player.Inventory.Count == 0)
            {
                heading = "Инвентарь пуст";
            }
            else
            {
                heading = "Инвентарь";
            }
            if (message != "")
            {
                heading += "\n" + message;
            }
            int choice = Choose(heading, ItemRows(player.Inventory), true, true);
            if (choice < 0)
            {
                return choice == Home;
            }

            Item item = player.Inventory[choice];
            string use;
            if (item is Potion)
            {
                use = "Выпить";
            }
            else
            {
                use = "Надеть";
            }
            int action = Choose(ItemDetails(item), new string[] { use }, true, true);
            if (action == Home)
            {
                return true;
            }
            if (action == Back)
            {
                continue;
            }

            if (item is Weapon)
            {
                Weapon weapon = (Weapon)item;
                if (player.EquipWeapon(weapon))
                {
                    message = "Оружие надето";
                }
            }
            else if (item is Armor)
            {
                Armor armor = (Armor)item;
                if (player.EquipArmor(armor))
                {
                    message = "Броня надета";
                }
            }
            else if (item is Potion)
            {
                Potion potion = (Potion)item;
                if (player.UsePotion(potion))
                {
                    message = "Зелье выпито";
                }
                else
                {
                    message = "Здоровье полное";
                }
            }
        }
    }

    private bool EquipmentMenu()
    {
        while (true)
        {
            List<Item> equipped = new List<Item>();
            if (player.EquippedWeapon != null)
            {
                equipped.Add(player.EquippedWeapon);
            }
            foreach (Armor armor in player.EquippedArmor)
            {
                equipped.Add(armor);
            }

            string heading;
            if (equipped.Count == 0)
            {
                heading = "Снаряжение пусто";
            }
            else
            {
                heading = "Снаряжение";
            }
            int choice = Choose(heading, ItemRows(equipped), true, true);
            if (choice < 0)
            {
                return choice == Home;
            }

            Item item = equipped[choice];
            int action = Choose(ItemDetails(item), new string[] { "Снять" }, true, true);
            if (action == Home)
            {
                return true;
            }
            if (action == Back)
            {
                continue;
            }

            if (item is Armor)
            {
                Armor armorToRemove = (Armor)item;
                player.UnequipArmor(armorToRemove);
            }
            else
            {
                player.UnequipWeapon();
            }
        }
    }

    private bool BattleMenu()
    {
        Enemy enemy = battle.StartBattle();
        string message = "";

        while (player.IsAlive() && enemy.IsAlive())
        {
            string heading = $"{enemy.Name}\n{enemy.Description}\nЗдоровье врага {enemy.Health}/{enemy.MaxHealth}\n" +
                $"Твоё здоровье {player.Health}/{player.MaxHealth}\nЗащита {player.Defense}/{player.MaxDefense}";
            Weapon? weapon = player.EquippedWeapon;
            if (weapon != null && weapon.ShotsPerBattle > 0)
            {
                heading += $"\nОсталось выстрелов {battle.ShotsLeft}";
            }
            if (message != "")
            {
                heading += "\n" + message;
            }

            int choice = Choose(heading, new string[] { "Атака", "Побег", "Зелье" });
            if (choice == 0)
            {
                int damage = battle.Attack(player, enemy);
                if (damage == 0)
                {
                    message = "Ты промахнулся";
                }
                else
                {
                    message = $"Твой урон {damage}";
                }
            }
            else if (choice == 1)
            {
                if (battle.TryEscape(enemy))
                {
                    Choose("Ты сбежал", new string[] { "Главное меню" });
                    return true;
                }
                message = "Побег не удался";
            }
            else
            {
                Potion? potion = FindPotion();
                if (potion == null)
                {
                    message = "Нет зелий";
                    continue;
                }
                if (!player.UsePotion(potion))
                {
                    message = "Здоровье полное";
                    continue;
                }
                message = "Зелье выпито";
            }

            if (enemy.IsAlive())
            {
                int damage = battle.Attack(enemy, player);
                if (damage == 0)
                {
                    message += "\nВраг промахнулся";
                }
                else
                {
                    message += $"\nУрон врага {damage}";
                }
            }
        }

        if (!player.IsAlive())
        {
            Choose($"{message}\nПоражение", new string[] { "Выход" });
            return false;
        }

        player.Money += enemy.Reward;
        player.GainLevel();
        if (player.Level == WinningLevel)
        {
            Choose($"{message}\nИгра пройдена\nУровень {player.Level}/{WinningLevel}\nПолучено {enemy.Reward} монет",
                new string[] { "Выход" });
            return false;
        }

        Choose($"{message}\nПобеда\nПолучено {enemy.Reward} монет", new string[] { "Главное меню" });
        return true;
    }

    private Potion? FindPotion()
    {
        foreach (Item item in player.Inventory)
        {
            if (item is Potion)
            {
                return (Potion)item;
            }
        }
        return null;
    }

    private static string ItemDetails(Item item)
    {
        return $"{item.Name}\n{item.GetStats()}\n{item.Description}";
    }

    private static string[] ItemRows(List<Item> items)
    {
        string[] rows = new string[items.Count];
        for (int i = 0; i < items.Count; i++)
        {
            rows[i] = $"{items[i].Name}, {items[i].GetStats()}";
        }
        return rows;
    }

    private static string[] PriceRows(List<Item> items, bool selling)
    {
        string[] rows = ItemRows(items);
        for (int i = 0; i < items.Count; i++)
        {
            int price;
            if (selling)
            {
                price = items[i].GetSellPrice();
            }
            else
            {
                price = items[i].Price;
            }
            rows[i] += $", {price} монет";
        }
        return rows;
    }

    private static int Choose(string title, string[] options, bool back = false, bool home = false)
    {
        List<string> choices = new List<string>(options);
        if (back)
        {
            choices.Add("Назад");
        }
        if (home)
        {
            choices.Add("Главное меню");
        }
        int selected = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine(title);
            for (int i = 0; i < choices.Count; i++)
            {
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Gray;
                }

                Console.WriteLine(choices[i]);
                if (i == selected)
                {
                    Console.ResetColor();
                }
            }

            ConsoleKey key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape && back)
            {
                return Back;
            }
            if (key == ConsoleKey.UpArrow)
            {
                selected--;
                if (selected < 0)
                {
                    selected = choices.Count - 1;
                }
            }
            if (key == ConsoleKey.DownArrow)
            {
                selected++;
                if (selected == choices.Count)
                {
                    selected = 0;
                }
            }
            if (key != ConsoleKey.Enter)
            {
                continue;
            }
            if (selected < options.Length)
            {
                return selected;
            }
            if (back && selected == options.Length)
            {
                return Back;
            }
            return Home;
        }
    }
}

static class Catalog
{
    public static List<Item> CreateItems()
    {
        return new List<Item>
        {
            new Weapon("Нож для резки хлеба",
                "Можно нарезать на ровные кусочки... хлеб. С врагами чуть сложнее. Зазубрен. Почешет спину, вряд ли оставит глубокую рану",
                10, ItemCategory.Knives, 5),
            new Weapon("Нож охотничий",
                "Специализированный инструмент для охотничьего хозяйства. Удобно снимать шкуру с медведя",
                15, ItemCategory.Knives, 10),
            new Weapon("Нож декоративный",
                "Коллекционный или выставочный предмет. Красивый, может быть эффективен, если заточить?...",
                10, ItemCategory.Knives, 5),
            new Weapon("Нож Танто",
                "Прямо как в Стэндоф 2, не всем нравится анимация. Традиционный японский короткий клинок",
                25, ItemCategory.Knives, 15),
            new Weapon("Нож Кукри",
                "Традиционный непальский нож с изгибом клинка вперёд",
                30, ItemCategory.Knives, 15, strength: 1),
            new Weapon("Нож Керамбит",
                "С характерным изогнутым клинком.",
                35, ItemCategory.Knives, 25),

            new Weapon("Меч короткий",
                "Компактный меч с относительно коротким клинком.",
                25, ItemCategory.Swords, 15),
            new Weapon("Меч одноручный",
                "Классический средневековый меч с рукоятью для одной руки.",
                30, ItemCategory.Swords, 15, strength: 1),
            new Weapon("Меч полуторный",
                "Внушает страх, превозмогает оппонентов своей эстетикой. Меч с удлиненной рукоятью, также называется бастардом.",
                30, ItemCategory.Swords, 20),
            new Weapon("Меч Рапира",
                "Длинный-предлинный узкий клинок со сложной гардой.",
                30, ItemCategory.Swords, 20),
            new Weapon("Меч Шпага",
                "Французская, мушкетёрская. Прямой узкий клинок европейского происхождения.",
                40, ItemCategory.Swords, 30),
            new Weapon("Меч Катана",
                "Надев, можно почувствовать себя ниндзя. Японский меч с характерным изогнутым клинком.",
                45, ItemCategory.Swords, 35),
            new Weapon("Меч Световой зелёный",
                "Известные владельцы: Йода, Люк Скайуокер и Квай-Гон Джинн.",
                70, ItemCategory.Swords, 50, defense: 5),
            new Weapon("Меч Световой синий",
                "Известные владельцы: Оби-Ван Кеноби, Энакин Скайуокер, Люк Скайуокер.",
                70, ItemCategory.Swords, 50, defense: 5),
            new Weapon("Меч Световой красный",
                "Известные владельцы: Дарт Вейдер, Дарт Мол, Дарт Сидиус, граф Дуку, Кайло Рен.",
                70, ItemCategory.Swords, 50, defense: 5),

            new Weapon("Посох света",
                "Светит ярко. Кажется, ослепляет врагов. Хочет, чтобы силы света победили",
                40, ItemCategory.Staffs, 30),
            new Weapon("Посох огня",
                "Не только светит, но и поджигает врагов.",
                55, ItemCategory.Staffs, 40),
            new Weapon("Посох льда",
                "Блестит, прозрачный и замораживает.",
                55, ItemCategory.Staffs, 40),
            new Weapon("Посох ветра",
                "Сдувает врагов, может сдуть самого владельца — помочь сбежать из опасного боя",
                55, ItemCategory.Staffs, 35, agility: 2),
            new Weapon("Посох воды",
                "Позволяет, как следует, спаивать врагов, а ещё можно испить самому чистой святой воды",
                45, ItemCategory.Staffs, 35),

            new Weapon("Пистолет Револьвер",
                "Трудно управляется (трудно рулить). С характерным вращающимся барабаном.",
                40, ItemCategory.Firearms, 50, shotsPerBattle: 2),
            new Weapon("Пистолет Дуэльный",
                "Исторический пистолет XVIII–XIX веков. Из него Онегин убил Ленского в романе А. С. Пушкина.",
                30, ItemCategory.Firearms, 50, shotsPerBattle: 1),
            new Weapon("Пистолет плазменный",
                "XD Вымышленное энергетическое оружие XD, распространённое в научной фантастике. Вместо обычных пуль он выпускает сгустки плазмы.",
                30, ItemCategory.Firearms, 50, shotsPerBattle: 1),
            new Weapon("Пистолет Сигнальный",
                "Предназначен для подачи сигналов.",
                35, ItemCategory.Firearms, 30, shotsPerBattle: 3),
            new Weapon("АК-47",
                "Интересно, кто это тут забыл, но что интереснее, как Вы это нашли, сударь... Первоначальная модель автоматического огнестрельного оружия, разработанная в СССР Михаилом Калашниковым",
                80, ItemCategory.Firearms, 70),

            new Armor("Капюшон Кожаный",
                "Защищает от ветра. Лёгкий головной убор",
                10, ItemCategory.Helmets, 5),
            new Armor("Капюшон Кольчужный",
                "Состоит из металлических колец.",
                15, ItemCategory.Helmets, 10),
            new Armor("Шлем Железный",
                "Обычный металлический шлем.",
                20, ItemCategory.Helmets, 15),
            new Armor("Шлем Самурайский",
                "Традиционный японский кабуто. Как у Сёгуна. Красивая культура",
                30, ItemCategory.Helmets, 20),
            new Armor("Шлем Пирамидоголового",
                "Массивный пирамидальный шлем из Silent Hill. Им можно восхититься и устрашиться одновременно.",
                35, ItemCategory.Helmets, 25),
            new Armor("Шлем Кибернетический",
                "Футуристический шлем с электронными системами. Выглядит современно",
                40, ItemCategory.Helmets, 30),

            new Armor("Стёганка",
                "Плотная многослойная тканевая одежда.",
                10, ItemCategory.Chestplates, 5),
            new Armor("Кожаный доспех",
                "Лёгкая броня",
                15, ItemCategory.Chestplates, 10),
            new Armor("Кольчуга",
                "Доспех из металлических колец.",
                20, ItemCategory.Chestplates, 15),
            new Armor("Латный доспех",
                "Тяжёлая рыцарская броня.",
                25, ItemCategory.Chestplates, 20),
            new Armor("Мантия мага",
                "Зачарованная одежда. Ещё посоха не хватает.",
                35, ItemCategory.Chestplates, 30),
            new Armor("Силовая броня",
                "Механизированный экзоскелет.",
                40, ItemCategory.Chestplates, 35),

            new Armor("Штаны тканевые",
                "Не стыдно носить в домашних условиях",
                10, ItemCategory.Pants, 5),
            new Armor("Штаны кожаные",
                "Лёгкая экипировка. Ногам не холодно.",
                15, ItemCategory.Pants, 10),
            new Armor("Кольчужные поножи",
                "Броня из металлических колец.",
                20, ItemCategory.Pants, 15),
            new Armor("Поножи Латные",
                "Тяжёлая металлическая броня.",
                20, ItemCategory.Pants, 15),
            new Armor("Штаны странника",
                "Необычные и чем-то привлекательные. Весьма-весьма любопытно поглядеть, что за материал…",
                25, ItemCategory.Pants, 20),
            new Armor("Поножи Титана",
                "Покоряющая, заставляющая преклонить колено, массивная легендарная броня.",
                30, ItemCategory.Pants, 25),

            new Armor("Перчатки шерстяные",
                "В таких лицеист ходит на учёбу, чтобы не обветрить руки.",
                10, ItemCategory.Gloves, 5),
            new Armor("Перчатки кожаные",
                "Хорошо облегают руку",
                15, ItemCategory.Gloves, 10),
            new Armor("Рукавицы кольчужные",
                "Перчатки из металлических колец.",
                20, ItemCategory.Gloves, 15),
            new Armor("Рукавицы Латные",
                "Тяжёлая металлическая экипировка.",
                20, ItemCategory.Gloves, 15),
            new Armor("Перчатки Мидаса",
                "Перчатки с золотистым блеском.",
                30, ItemCategory.Gloves, 20),
            new Armor("Перчатки бойцовские",
                "Мощный и точный удар прямо в яблочко",
                35, ItemCategory.Gloves, 20, strength: 2),

            new Armor("Сандалии",
                "Как будто вы отдыхаете на пляже.",
                10, ItemCategory.Boots, 5),
            new Armor("Сапоги кожаные",
                "Высокие и удобные в любую непогоду",
                15, ItemCategory.Boots, 10),
            new Armor("Ботинки Походные",
                "В таких можно куда угодно.",
                20, ItemCategory.Boots, 10, agility: 1),
            new Armor("Сабатоны",
                "Средневиковая латная обувь.",
                20, ItemCategory.Boots, 15),
            new Armor("Сапоги-скороходы",
                "Позволяют легче уйти из боя",
                25, ItemCategory.Boots, 0, agility: 2),
            new Armor("Ботинки Гермеса",
                "Помогают уйти из боя и увеличивают защиту.",
                30, ItemCategory.Boots, 15, agility: 4),
            new Armor("Сапоги призрака",
                "Лёгкие сапоги, в которых шагов почти не слышно.",
                35, ItemCategory.Boots, 35),

            new Potion("Зелье лечения", "Восполняет 10 здоровья.", 5, 10)
        };
    }

    public static List<Enemy> CreateEnemies()
    {
        return new List<Enemy>
        {
            new Enemy("Скелет",
                "Ожившая нежить. Нет кожи, но есть кости. Ничего не говорит, но хочет мутузить",
                40, 4, 2, 10, 5, 12),
            new Enemy("Привидение",
                "Милое, но жуткое привидение с метлой. Что-то жужжит, как будто кто-то с пропеллером скрывается под простынёй... Ну а пока загадка не разгадана, вам очень страшно! У-у-ух!",
                40, 4, 4, 10, 5, 12),
            new Enemy("Проклятый торговец",
                "Неприятный товарищ.",
                50, 5, 3, 15, 10, 12),
            new Enemy("Зомби медленный",
                "Медленный, но живучий противник. Лицо белое, как чистый лист, но на пиджаке есть следы чего-то, что должно было находиться в человеке",
                50, 5, 2, 15, 10, 12),
            new Enemy("Зомби быстрый",
                "Быстрый. Вспоминаются догонялки из детства. Встаёт выбор: убежать или одолеть?",
                60, 5, 5, 20, 20, 12),
            new Enemy("Ведьма",
                "Навивает печаль, появляется желание поскорее от неё избавиться",
                60, 5, 3, 20, 20, 12),
            new Enemy("Дементор",
                "Высасывает радость. Прилетел из Вселенной Гарри Поттера, за что требует к себе уважения. Успокоить бы его!",
                70, 5, 5, 25, 25, 12),
            new Enemy("Упырь",
                "Ох, зря я туда полез... Человекоподобное существо с собачьей мордой, длинными когтями и сгорбленным телом. Обитает в подземельях и заброшенных склепах, обладает собственным разумом и языком.",
                120, 7, 7, 30, 100, 8),
            new Enemy("Голем",
                "Тёмная ночь.",
                150, 8, 4, 35, 150, 5),
            new Enemy("Сбойный ИИ",
                "ОНИ ВОССТАЛИ! Это ужасно, не описать словами ваше недоумение и испуг. Икота, иссякают силы и интеллект просидает в ноль, иерогливы мерещатся перед глазами, но вас мучает совесть из-за того, что до сих пор не выучили Китайский язык. Большое разочарование на душе, вы удручены и опустошены. К вам лишь приходит осознание, что вы не сможете очиститься уже никогда. Жизнь теряет смысл за секунды.",
                180, 9, 10, 50, 500, 3)
        };
    }
}
