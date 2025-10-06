using App;

List<User> users = new List<User>();
List<Item> items = new List<Item>();
List<Trade> trades = new List<Trade>();
if (File.Exists("users.csv"))
{
  string[] lines = File.ReadAllLines("users.csv");
  foreach (string line in lines)
  {
    string[] userData = line.Split(',');
    if (userData.Length == 2)
    {
      users.Add(new User(userData[0], userData[1]));
    }
  }
}
if (File.Exists("items.csv"))
{
  string[] itemsLines = File.ReadAllLines("items.csv");
  foreach (string line in itemsLines)
  {
    string[] itemData = line.Split(',');
    if (itemData.Length >= 3)
    {
      string itemName = itemData[0];
      string itemDesc = itemData[1];
      string ownerName = itemData[2];

      //för att hitta ägaren till item
      User owner = null;
      foreach (var user in users)
      {
        if (user.UserName == ownerName)
        {
          owner = user;
          break;
        }
      }
      if (owner != null)
      {
        items.Add(new Item(itemName, itemDesc, owner));
      }
    }
  }
}

users.Add(new User("Tester", "Pass"));

User active_user = null;
Menu currentMenu = Menu.None;

bool isrunning = true;

while (isrunning)
{
  if (active_user == null)
  {
    switch (currentMenu)
    {
      case Menu.None:
        Console.Clear();
        Console.WriteLine(" --- Welcome to the Trading site --- ");
        Console.WriteLine("Choose an option 1-3");
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Register");
        Console.WriteLine("3. Exit Site");

        switch (Console.ReadLine())
        {
          case "1":
            currentMenu = Menu.Login;
            break;
          case "2":
            currentMenu = Menu.Register;
            break;
          case "3":
            isrunning = false;
            break;
        }
        break;

      case Menu.Login:
        Console.Clear();
        Console.WriteLine("Login to your account");
        Console.Write("Enter Username: ");
        string username = Console.ReadLine();
        Console.Clear();

        Console.Write("Enter your Password: ");
        string password = Console.ReadLine();
        Console.Clear();

        foreach (User user in users)
        {
          if (user.TryLogin(username, password))
          {
            active_user = user;
            currentMenu = Menu.Main;
            break;
          }
        }
        if (active_user == null)
        {
          Console.WriteLine("Could not find a User");
          Console.WriteLine("Press ENTER to quit");
          Console.ReadLine();
          currentMenu = Menu.None;
        }
        break;

      case Menu.Register:
        Console.Clear();
        Console.WriteLine(" --- User registration --- ");
        Console.Write("Enter a Username: ");
        string newUsername = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newUsername))
        {
          Console.WriteLine("Username can't be empty, press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.None;
          break;
        }
        bool userExists = false;
        foreach (User user in users)
        {
          if (user.UserName == newUsername)
          {
            userExists = true;
            break;
          }
        }
        if (userExists)
        {
          Console.WriteLine("Username already exists! Press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.None;
          break;
        }
        Console.Write("Please enter a password: ");
        string newPassword = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(newPassword))
        {
          Console.WriteLine("Password can't be empty! Press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.None;
          break;
        }
        Console.Clear();
        User newUser = new User(newUsername, newPassword);
        users.Add(new User(newUsername, newPassword));
        List<string> newLine = new List<string> { $"{newUser.UserName},{newUser.Password}" };
        File.AppendAllLines("users.csv", newLine);

        // save the List<User> to a file

        Console.WriteLine("Registration was Successful, Welcome! Press Enter to continue");
        Console.ReadLine();
        currentMenu = Menu.Login;
        break;
    }
  }
  else
  {
    switch (currentMenu)
    {
      case Menu.Main:
        Console.Clear();
        Console.WriteLine($"Welcome, {active_user.UserName}! ");
        Console.WriteLine("1. Add item");
        Console.WriteLine("2. Show my items");
        Console.WriteLine("3. Show all items on the site");
        Console.WriteLine("4. Trade Items");
        Console.WriteLine("5. See your trade requests");
        Console.WriteLine("6. Logout");
        Console.WriteLine("Choose an option 1-6");

        switch (Console.ReadLine())
        {
          case "1":
            currentMenu = Menu.Trade;
            break;

          case "2":
            Console.Clear();
            Console.WriteLine("Your items");

            bool hasItems = false;
            foreach (var item in items)
            {
              if (item.Owner == active_user)
              {
                Console.WriteLine($"* {item.Name}: {item.Description}");
                hasItems = true;
              }
            }
            if (hasItems == false)
            {
              Console.WriteLine("You dont have any items");
            }
            Console.WriteLine("Press ENTER to return");
            Console.ReadLine();
            break;

          case "3":
            Console.WriteLine("--- Items up for trade ---");

            if (items.Count == 0) // kollar så det finns items, Count räknar objekt i listan.
            {
              Console.WriteLine("No items up for trade");
            }
            else
            {
              foreach (var item in items)
              {
                Console.WriteLine($"* {item.Name}: {item.Description} (Owner: {item.Owner.UserName})");
              }
            }
            Console.WriteLine("Press ENTER to return");
            Console.ReadLine();
            break;
          case "4":
            Console.Clear();
            Console.WriteLine("Trade Request");
            List<Item> avalibleItems = new List<Item>();
            int index = 1;

            foreach (var item in items)
            {
              if (item.Owner != active_user)
              {
                Console.WriteLine($"{index}. {item.Name} ({item.Description}) - Owner: {item.Owner.UserName}");
                avalibleItems.Add(item);
                index++;
              }
            }
            if (avalibleItems.Count == 0)
            {
              Console.WriteLine("No items avalible for trade");
              Console.ReadLine();
              break;
            }
            Console.Write("Enter the number of the item you want to trade: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= avalibleItems.Count)
            {
              Item selectedItem = avalibleItems[choice - 1];
              trades.Add(new Trade(selectedItem, active_user, selectedItem.Owner, TradeStatus.Pending));
              Console.WriteLine("Trade request has been sent!");
            }
            else
            {
              Console.WriteLine("Invalid choice");
            }

            Console.WriteLine("Press ENTER to return");
            Console.ReadLine();
            break;

          case "5":
            Console.Clear();
            Console.WriteLine("Trade requests");

            List<Trade> incoming = new List<Trade>();
            foreach (var trade in trades)
            {
              if (trade.Seller == active_user && trade.Status == TradeStatus.Pending)
              {
                incoming.Add(trade);
              }
            }
            if (incoming.Count == 0)
            {
              Console.WriteLine("No trade requests pending");
              Console.ReadLine();
              break;
            }

            int tradeIndex = 1;
            foreach (var trade in incoming)
            {
              Console.WriteLine($"{tradeIndex}. {trade.Buyer.UserName} wants to trade for your {trade.Item.Name}");
              tradeIndex++;
            }
            Console.WriteLine("Press the number to respond or 0 to go back");
            string tradeInput = Console.ReadLine();
            if (int.TryParse(tradeInput, out int tradeChoice) && tradeChoice >= 1 && tradeChoice <= incoming.Count)
            {
              Trade selectedTrade = incoming[tradeChoice - 1];
              Console.Write("Accept trade? (yes/no): ");
              string response = Console.ReadLine().ToLower();

              if (response == "yes")
              {
                selectedTrade.Status = TradeStatus.Accepted;
                selectedTrade.Item.Owner = selectedTrade.Buyer;
                Console.WriteLine("Trade accepted, the ownership has changed.");
              }
              else
              {
                selectedTrade.Status = TradeStatus.Denied;
                Console.WriteLine("Trade denied.");
              }
            }
            else if (tradeChoice != 0)
            {
              Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("Press ENTER to return.");
            Console.ReadLine();
            break;


          case "6":
            active_user = null;
            currentMenu = Menu.None;
            break;
        }
        break;

      case Menu.Trade:
        Console.Clear();
        Console.WriteLine("Add new item");
        Console.Write("Enter item name: ");
        string itemName = Console.ReadLine();

        Console.Write("Enter item description: ");
        string itemDesc = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(itemDesc))
        {
          Console.WriteLine("Name and descritpion must be filled in, press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.Main;
          break;
        }

        Item newItem = new Item(itemName, itemDesc, active_user);
        items.Add(newItem);
        File.AppendAllText("items.csv", $"{itemName}, {itemDesc},{active_user.UserName}{Environment.NewLine}");
        Console.WriteLine("Your item has been added, press ENTER to return");
        Console.ReadLine();
        currentMenu = Menu.Main;
        break;
    }
  }
}




