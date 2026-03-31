using System.Runtime.CompilerServices;
using System.Xml;

namespace FinalAssignment
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //This is gonna be a simple fighting game, with menus, and characters

            //Defining the classes
            List<gameClass> classes = new List<gameClass>();
            classes.Add(new ("Traveller", 4, 5, 10));
            classes.Add(new ("Knight", 2, 8, 12));
            classes.Add(new ("Archer", 2, 6, 18));

            Console.CursorVisible = false;

            //introducing player to the game with instructions
            Console.WriteLine("WELCOME TO MY GAME!!!, Select which class you want to be with the arrow keys, and press enter");
            Console.WriteLine("Also bonusses unlock once you reach xp level 11 and up");
            int selectedClass = DrawMenu([
                classes[0].toString(),
                classes[1].toString(),
                classes[2].toString()
                ]);

            // setting game values
            int HP =  classes[selectedClass].Hp;
            int DMG = classes[selectedClass].Dmg;
            int INV = classes[selectedClass].Inv;
            int XP = 0;
            int BONUS = 1;
            List<item> Inventory = new List<item>();

            GameState gameState = GameState.Main;
            enemy thisEnemy = new();

            //allowing for loop to end
            bool gaming = true;
            //main game loop
            while (gaming)
            {
                switch (gameState)
                {
                    //main game loop
                    case GameState.Main:
                        GameMain();
                        break;
                    case GameState.Loot:
                        GameLootTurn();
                        break;
                    case GameState.PlayerTurn:
                        GamePlayerTurn();
                        break;
                    case GameState.EnemyTurn:
                        GameEnemyTurn();
                        break;
                    case GameState.DEATH:
                        Console.WriteLine("Game Over :(");
                        gaming = false;
                        break;
                    case GameState.Inventory:
                        GameInventory();
                        break;

                }
            }
            Console.WriteLine();
            Console.WriteLine("Thanks for playing my cool game!");

            //defining loot turn
            void GameLootTurn()
            {
                Console.Clear();
                //telling player THEY FOUND AN EPIC ITEM!!!
                item randomItem = RandomItem(XP + 3);
                Console.WriteLine($"You found: {randomItem.toString()}");

                //but they dont have enough room for it.....
                if (Inventory.Count >= INV)
                {
                    Console.WriteLine("You don't have enough room for it....");
                    Console.ReadLine();
                }
                else
                //or maybe they do!
                if (DrawMenu(["Keep", "Discard"]) == 0)
                {
                    AddItem(randomItem);
                }
                Console.Clear();

                //random bonusses, but only after xp level 10

                if (XP > 10)
                {
                    Console.WriteLine("Now time for bonnuses!");
                    Console.WriteLine("");
                    //rolls for evey bonus thats allowed
                    for (int i = 0; i < BONUS; i++)
                    {
                        Console.WriteLine("Rolling...");
                        Thread.Sleep(1000);
                        RandomBonus();
                    }

                    Console.WriteLine("  ");
                    Console.WriteLine("Press enter to continue");
                    Console.ReadLine();
                }
                gameState = GameState.Main;
            }

            //defining player turn
            void GamePlayerTurn()
            {
                Console.Clear();
                //telling player they found an extremely scary monster
                
                Console.WriteLine($"You are fighting against {thisEnemy.toString()}");

                //gives the player 3 options
                int selectedOption = DrawMenu(["Attack!", "Escape!", "Bargain!"]);

                //yet another switch case deciding behaviour!
                Console.Clear();
                switch (selectedOption)
                {
                    case 0:
                        //simply attacks
                        Console.WriteLine($"You attack the opposition dealing it {DMG} damage, press enter");
                        thisEnemy.Hp -= DMG;


                        Console.ReadLine();
                        //dramatic death text
                        if (thisEnemy.Hp < 1)
                        {
                            Console.WriteLine($"The beast whales in pain as it slowly dies, are you proud of yourself? (+{2+BONUS} xp), press enter to continue to the LOOT!!");
                            XP += 2 + BONUS;
                            Console.ReadLine();
                            gameState = GameState.Loot;
                        }
                        else
                        {
                            gameState = GameState.EnemyTurn;
                        }

                        break;
                    case 1:
                        //allows the player to flee if theyre strong enough
                        if (DMG < thisEnemy.Dmg)
                        {
                            Console.WriteLine("You managed to escape, you lost an experience point, press enter");
                            XP -= 1;
                            Console.ReadLine();
                            gameState = GameState.Main;
                        }
                        else
                        {
                            Console.WriteLine("You failed at escaping, but your opposition gives you another chance, press enter");
                            Console.ReadLine();
                            gameState = GameState.PlayerTurn;
                        }
                        break;
                    case 2:
                        //allows the player to give the monster one of their items, if they accept it
                        //check every item in inventory4
                        Console.Clear();
                        int ind = 0;
                        bool succes = false;
                        foreach (item i in Inventory)
                        {
                            
                            if (i.Dmg > thisEnemy.Dmg)
                            {
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"{thisEnemy.Name}, really likes your {i.Name}, would you give it to them for {(i.Dmg + i.Hp) / 3 + 2} XP?");

                                //sells the item
                                if (DrawMenu(["Hell yes", "Hell no"]) == 0)
                                {
                                    ConsumeItem(ind, false);
                                    XP += (i.Dmg + i.Hp) / 3 + 2;
                                    succes = true;
                                    Console.Clear();
                                    Console.WriteLine("Your opposition bought the item, press enter to go back to main");
                                    Console.ReadLine();
                                    gameState = GameState.Main;
                                }
                                //ACCORDING to google this escapes the loop
                                break;
                            }
                            ind++;
                        }
                        if (!succes)
                        {
                            Console.WriteLine("Your opposition did NOT want anything from you, press enter");
                            Console.ReadLine();
                            gameState = GameState.EnemyTurn;
                        }
                        break;
                }

            }

            //defining enemy turn
            void GameEnemyTurn()
            {
                Console.WriteLine($"{thisEnemy.Name} attacks with all their might and deals {thisEnemy.Dmg} damage, OUCH!");
                HP -= thisEnemy.Dmg;
                if (HP < 1)
                {
                    //letting the player die :(
                    if (BONUS < 1)
                    {

                        Console.WriteLine("the opposition laughs as your vision starts blurring...");
                        Console.WriteLine("you died, press enter");
                        gameState = GameState.DEATH;
                    } else
                    {
                        gameState = GameState.Main;
                        Console.WriteLine($"you died but you have {BONUS} more chance(s), and your health has been set to {DMG * 2}, you lost all your xp, press enter");
                        BONUS -= 1;
                        XP = 0;
                        HP = DMG * 2;
                    }

                    
                } else
                {
                    Console.WriteLine($"you are still alive!, with {HP} health, press enter");
                    gameState = GameState.PlayerTurn;
                }
                    Console.ReadLine();
            }

            //defining main menu
            void GameMain()
            {
                Console.Clear();
                //telling player info
                Console.WriteLine($"Welcome player, your stats are {HP} Hp, {DMG} Dmg and {XP} xp, Select your next action");

                //letting player choose what to do
                int selected = DrawMenu(["Battle", "Inventory"]);
                if (selected == 0)
                {
                    thisEnemy = GenerateEnemy(XP + 3);
                    gameState = GameState.PlayerTurn;
                }
                if (selected == 1)
                {
                    gameState = GameState.Inventory;
                }
            }

            //defining inventory management
            void GameInventory()
            {
                Console.Clear();
                string[] itemNames = new string[Inventory.Count + 1];
                itemNames[itemNames.Length - 1] = "Back";



                //creates the item names so you can select from your items
                int index = 0;
                foreach (item i in Inventory)
                {
                    itemNames[index] = i.Name;
                    index++;
                }

                Console.WriteLine($"{Inventory.Count} out of {INV} used, Select an item");
                int selectedItem = DrawMenu(itemNames);

                if (selectedItem == itemNames.Length - 1)
                {
                    gameState = GameState.Main;
                    return;
                }

                //alows for deleting or consuming items
                Console.Clear();
                Console.WriteLine($"Selected \"{Inventory[selectedItem].toString()}\", what are you gonna do with it?");
                if (DrawMenu(["Consume/Discard", "Nevermind"]) == 0)
                {
                    ConsumeItem(selectedItem);
                }

            }


            //draw menu method, accepts a string array for all the menu options
            int DrawMenu(string[] menu)
            {
                int selected = 0;

                //using a WHILE loop to force the player to make a choice
                while (true)
                {
                    // Rendering the actual menu
                    //Console.Clear();
                    Console.SetCursorPosition(0, 2);
                    for (int i = 0; i < menu.Length; i++)
                    {
                        //setting the background and foreground color to green IF AND ONLY IF the option is selected
                        Console.BackgroundColor = selected == i ? ConsoleColor.White : ConsoleColor.Black;
                        Console.ForegroundColor = selected == i ? ConsoleColor.Black : ConsoleColor.White;
                        Console.WriteLine(menu[i]);
                    }
                    //resetting background color back to black cus it looks better
                    Console.BackgroundColor= ConsoleColor.Black;
                    // and foreground color back to white
                    Console.ForegroundColor = ConsoleColor.White;

                    //making it interactable
                    ConsoleKey lastKey = Console.ReadKey().Key; //reading keypress

                    // A SWITCH CASE!!!
                    switch (lastKey)
                    {
                        case ConsoleKey.Enter:
                            //selecting the current item as output
                            return selected;
                            break;
                        case ConsoleKey.UpArrow:
                            // checking if the selected option is lower than 0 and if so set it to the last item in the menu, basically making it scrollable
                            selected = selected - 1 < 0 ? menu.Length - 1 : selected - 1;
                            break;
                        case ConsoleKey.DownArrow:
                            // adding one to the select int, applying modulo menu length to make it unable to escape the menu
                            selected = (selected + 1) % menu.Length;
                            break;
                    }


                    
                }
            }
            //random item method
            item RandomItem(int power)
            {
                //intitializing a new instance of the random class
                Random random = new Random();
                int type = random.Next(0, 4);
                item output = new item(0, 0, false);
                power /= 2;

                //item names
                string[] foods = ["Apple", "Pear", "Stew", "Steak", "Beef jerky","Banana","Bread"];
                string[] weapons = ["Sword", "Axe", "Bat", "Mace", "Blade"];
                string[] armor = ["Chestplate", "Helmet", "Boots", "Glasses", "Hat"];
                string[] prefix = ["Spiky", "Laced", "Strong", "Double-sided", "Sharp"];

                //item name, for filler items
                string[] randomName = ["Dust", "Rotten apple", "Battery", "Old coin", "Pencil", "Pebble", "Feathers", "Glass shard", "Stick", "Tape"];
                if (random.Next(0,2) == 0)
                {
                    output.Name = randomName[random.Next(0, randomName.Length)];
                    return output;
                }

                //setting prefix
                string name = prefix[random.Next(0, prefix.Length)] + " ";

                //randomizing the item
                switch (type){
                    case 0:
                        //food item
                        output.CE = true;
                        output.Hp = 2 + power + random.Next(-2, 3);
                        name += foods[random.Next(0, foods.Length)];
                        break;
                    case 1:
                        // armor item
                        output.CE = false;
                        output.Hp = 2 + power + random.Next(-2, 3);
                        name += armor[random.Next(0, armor.Length)];
                        break;
                    case 2:
                        // weapon item
                        output.CE = false;
                        output.Dmg = 2 + power + random.Next(-2, 3);
                        name += weapons[random.Next(0, weapons.Length)];
                        break;
                    case 3:
                        // special armor item
                        output.CE = false;
                        output.Hp = 2 + power + random.Next(-2, 3);
                        output.Dmg = power;
                        name += armor[random.Next(0, armor.Length)];
                        break;
                }

                name += $" (Tier {power/10+1})";

                output.Name = name ;

                return output;
            }
            //adding item to inventory
            void AddItem(item item)
            {
                if (Inventory.Count < INV)
                {
                    Inventory.Add(item);

                    if (!item.CE)
                    {
                        //adding stats if its an armor type or a weapon type
                        HP +=  item.Hp;
                        DMG += item.Dmg;
                    }
                }
            }
            //consume item
            void ConsumeItem(int itemt, bool apply = true)
            {
                if (itemt < INV)
                {
                    //grabbing item and removing it
                    item newItem = Inventory[itemt];
                    Inventory.RemoveAt(itemt);

                    switch (!newItem.CE)
                    {
                        case false:
                            //consuming item
                            if (apply)
                            {
                                HP += newItem.Hp;
                                DMG += newItem.Dmg;
                            }
                            break;
                        case true:
                            //retracting earlier boosts
                            HP -= newItem.Hp;
                            DMG -= newItem.Dmg;
                            if (HP < 1) { HP = 1; }
                            if (DMG < 1) { DMG = 1; }
                            break;
                    }
                }
            }
            //generate enemy
            enemy GenerateEnemy(int level)
            {
                //intializing random
                Random random = new Random();

                //random names
                string[] firstNames = ["Akward", "Scary", "Goofy", "Doodoo", "Screaching", "Many-legged", "One-eyed", "Goofy ahh"];
                string[] lastNames = ["bug", "worm", "dog", "cat", "gorrila", "spider", "creeper", "zombie", "alien"];
                string name = $"{firstNames[random.Next(0,firstNames.Length)]} {lastNames[random.Next(0, lastNames.Length)]}";

                //randomizing stats
                int hp = random.Next(level, level + 3)/2+(level/2);
                int dmg = random.Next(level/2, level/2 + 3)/2+(level/2);

                enemy newEnemy = new enemy(hp, dmg);

                newEnemy.Name = name;

                return newEnemy;
            }
            //random bonus
            void RandomBonus()
            {
                switch (new Random().Next(0, 20))
                {
                    case 0:
                        //extra invent slot
                        Console.WriteLine($"And you got an extra inventory slot!!");
                        INV++;
                        break;
                    case 1:
                        //extra hp
                        Console.WriteLine($"And you got +{XP / 2} extra health!");
                        HP += XP / 2;
                        break;
                    case 2:
                        //extra dmg
                        Console.WriteLine($"And you got +{XP / 4} extra damage!");
                        DMG += XP / 4;
                        break;
                    case 3:
                        //extra bonus
                        Console.WriteLine($"And you got an extra bonus roll!");
                        RandomBonus();
                        RandomBonus();
                        break;
                    case 4:
                        //extra bonus but permanent
                        Console.WriteLine($"And you got a PERMANENT extra bonus roll!");
                        BONUS++;
                        break;
                    default:
                        //no bonus :(
                        Console.WriteLine("You rolled a bonus but got nothing...");
                        break;
                }
            }

        }
        //struct for defining classes stats
        struct gameClass(string name, int inventorySpace,int damagePoints, int healthPoints)
        {
            //making the vars public so they actually be accesed
            public string Name = name;
            public int Inv = inventorySpace;
            public int Dmg = damagePoints;
            public int Hp = healthPoints;

            //Adding a toString method so i can just give it to the menu
            //wouldve made it with a capital t but idk how to overwrite the stuff
            public string toString()
            {
                //adding spaces to the name so it looks better
                string newName = Name;
                while (newName.Length < 10)
                {
                    newName += " ";
                }
                //returning the new name and the data
                return $"{newName}[{Inv} Inv] [{Dmg} Dmg] [{Hp} Hp]";
            }
        }
        //defining the struct for items
        struct item(int damagePoints, int healthPoints, bool consumeEquip)
        {
            //setting public vars
            public int Dmg = damagePoints;
            public int Hp = healthPoints;
            public bool CE = consumeEquip;
            public string Name;

            //displaying 
            public string toString()
            {
                string output = Name;
                if (Hp + Dmg > 0)
                {
                    output += CE ? " (Consumed:" : " (Equiped:";
                    if (Hp > 0)
                    {
                        output += $" [+{Hp} Hp]";
                    }
                    if (Dmg > 0)
                    {
                        output += $" [+{Dmg} Dmg]";
                    }
                    return output + ")";
                }
                return output;
            }
        }

        //defining the struct for scary and goofy enemies
        struct enemy(int health, int damage)
        {       

            public string Name = "";

            public int Dmg = damage;
            public int Hp = health;
            
            //converting to string
            public string toString()
            {
                //returns name with stats

                return $"\"{Name}\" with {Hp} health and {Dmg} attack";
            }
        }
        //the required enum
        enum GameState
        {
            PlayerTurn,
            EnemyTurn,
            Loot,
            Inventory,
            Main,
            DEATH
        }
    }
}
