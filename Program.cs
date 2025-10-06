using App;
using Microsoft.VisualBasic;

//listor med användare, items och trades som lagras i csv-filer
List<User> users = new List<User>();
List<Item> items = new List<Item>();
List<Trade> trades = new List<Trade>();

//för att kolla om filen users.csv finns, finns den läs in alla användare
if (File.Exists("users.csv"))
{
  string[] lines = File.ReadAllLines("users.csv"); //läser alla rader i filen
  foreach (string line in lines) // loopar igenom alla användare
  {
    string[] userData = line.Split(','); // "splittar" på kommat, delar upp det för att kunna läsa rätt
    if (userData.Length == 2) // kontrollerar så att det är rätt antal fält
    {
      users.Add(new User(userData[0], userData[1]));
    }
  }
}

//samma som med users fast med items, kollar så filen finns först sen läser in filen
if (File.Exists("items.csv"))
{
  string[] itemsLines = File.ReadAllLines("items.csv");
  foreach (string line in itemsLines)
  {
    string[] itemData = line.Split(',');
    if (itemData.Length == 3)
    {
      string itemName = itemData[0]; //items namn
      string itemDesc = itemData[1]; //beskrivning på item
      string ownerName = itemData[2]; //ägarens användarnamn 

      //för att hitta ägaren baserat på användarnamn
      User owner = null;
      foreach (var user in users)
      {
        if (user.UserName == ownerName)
        {
          owner = user;
          break;
        }
      }
      if (owner != null) //om ägaren finns, lägg till item i listan
      {
        items.Add(new Item(itemName, itemDesc, owner));
      }
    }
  }
}

//en test användare bara
users.Add(new User("Tester", "Pass"));

User active_user = null; //håller koll på vem som är inloggad
Menu currentMenu = Menu.None; //variabel som styr vilken meny som ska visas för användaren

bool isrunning = true;

while (isrunning)
{
  if (active_user == null) //om inte nån är inloggad visas login/register menyn, första menyn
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

        switch (Console.ReadLine()) //läser in vad användaren valde 1,2,3
        {
          case "1":
            currentMenu = Menu.Login; //meny för att logga in
            break;
          case "2":
            currentMenu = Menu.Register; //meny för att registrera sig
            break;
          case "3":
            isrunning = false; //avslutar programmet
            break;
        }
        break;

      //menyn för inlogg, läser in användarens namn och lösenord
      case Menu.Login:
        Console.Clear();
        Console.WriteLine("Login to your account");
        Console.Write("Enter Username: ");
        string username = Console.ReadLine();
        Console.Clear();

        Console.Write("Enter your Password: ");
        string password = Console.ReadLine();
        Console.Clear();

        //loopar igenom användare i users för att kunna logga in
        foreach (User user in users)
        {
          if (user.TryLogin(username, password))
          {
            active_user = user; //sätter aktiv användare
            currentMenu = Menu.Main; //sätter till huvudmenyn
            break;
          }
        }
        if (active_user == null) //om användaren inte finns, skickas tillbaka till startmenyn
        {
          Console.WriteLine("Could not find a User");
          Console.WriteLine("Press ENTER to quit");
          Console.ReadLine();
          currentMenu = Menu.None;
        }
        break;

      //menyn för att registrera sig, läser in nytt användarnamn
      case Menu.Register:
        Console.Clear();
        Console.WriteLine(" --- User registration --- ");
        Console.Write("Enter a Username: ");
        string newUsername = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newUsername)) //kontrollerar så användarnamnet inte är tomt
        {
          Console.WriteLine("Username can't be empty, press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.None;
          break;
        }
        bool userExists = false; //kollar om användarnamnet redan finns i programmet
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
        string newPassword = Console.ReadLine();  //läser in lösenordet
        if (string.IsNullOrWhiteSpace(newPassword)) //kollar så det inte är tomt
        {
          Console.WriteLine("Password can't be empty! Press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.None;
          break;
        }
        Console.Clear();
        User newUser = new User(newUsername, newPassword);
        users.Add(new User(newUsername, newPassword)); //lägger till den nya användaren

        //sparar den nya användaren i csv filen i en lista
        List<string> newLine = new List<string> { $"{newUser.UserName},{newUser.Password}" };
        File.AppendAllLines("users.csv", newLine);

        Console.WriteLine("Registration was Successful, Welcome! Press Enter to continue");
        Console.ReadLine();
        currentMenu = Menu.Login; // går tillbaka till login menyn
        break;
    }
  }
  else
  {
    //visar huvudmenyn för inloggad användare
    switch (currentMenu)
    {
      case Menu.Main: //meny val för inloggade användare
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
            currentMenu = Menu.Trade; //går till menyn för att lägga till item
            break;

          case "2":
            Console.Clear();
            Console.WriteLine("Your items");

            bool hasItems = false; //för att se om användaren har några items
            foreach (var item in items)
            {
              if (item.Owner == active_user) //visar bara användarens egna items
              {
                Console.WriteLine($"* {item.Name}: {item.Description}");
                hasItems = true;
              }
            }
            if (hasItems == false) //om inga items finns att visa, så visas detta meddelande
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
              Console.WriteLine("No items up for trade"); //om count är 0
            }
            else
            {
              foreach (var item in items) //visa alla items med namn, bekrivning och ägaren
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
            List<Item> avalibleItems = new List<Item>(); // lista med tillgängliga items
            int index = 1;

            foreach (var item in items)
            {
              if (item.Owner != active_user) //för att inte visa den inloggades items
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

            //bekräftar valet och skapar en trade request
            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= avalibleItems.Count)
            {
              Item selectedItem = avalibleItems[choice - 1];
              trades.Add(new Trade(selectedItem, active_user, selectedItem.Owner, TradeStatus.Pending)); //lägger till traden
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

            List<Trade> incoming = new List<Trade>(); //en lista för inkommande trades
            foreach (var trade in trades)
            {
              if (trade.Seller == active_user && trade.Status == TradeStatus.Pending) // Endast pending trades där du är säljare
              {
                incoming.Add(trade);
              }
            }
            if (incoming.Count == 0) //finns inga trade request
            {
              Console.WriteLine("No trade requests pending");
              Console.ReadLine();
              break;
            }

            int tradeIndex = 1; //index för att lista trade request
            foreach (var trade in incoming)
            {
              Console.WriteLine($"{tradeIndex}. {trade.Buyer.UserName} wants to trade for your {trade.Item.Name}");
              tradeIndex++;
            }
            Console.WriteLine("Press the number to respond or 0 to go back");
            string tradeInput = Console.ReadLine();
            if (int.TryParse(tradeInput, out int tradeChoice) && tradeChoice >= 1 && tradeChoice <= incoming.Count)
            {
              Trade selectedTrade = incoming[tradeChoice - 1]; // för att välja vilken trade man vill hantera 
              Console.Write("Accept trade? (yes/no): ");
              string response = Console.ReadLine().ToLower();

              if (response == "yes")
              {
                selectedTrade.Status = TradeStatus.Accepted; //sätter status till Accepted
                selectedTrade.Item.Owner = selectedTrade.Buyer; //byter ägare på item
                Console.WriteLine("Trade accepted, the ownership has changed.");
              }
              else
              {
                selectedTrade.Status = TradeStatus.Denied; //sätter status till nekad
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

      //menyn för att lägga till items
      case Menu.Trade:
        Console.Clear();
        Console.WriteLine("Add new item");
        Console.Write("Enter item name: ");
        string itemName = Console.ReadLine();

        Console.Write("Enter item description: ");
        string itemDesc = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(itemDesc)) //kontrollerar att namn och beskrivning är ifylld
        {
          Console.WriteLine("Name and descritpion must be filled in, press ENTER to return");
          Console.ReadLine();
          currentMenu = Menu.Main;
          break;
        }

        Item newItem = new Item(itemName, itemDesc, active_user); //skapar nytt item med namn, beskrivning och kopplat till användaren
        items.Add(newItem);

        //sparar items i csv filen
        File.AppendAllText("items.csv", $"{itemName}, {itemDesc},{active_user.UserName}{Environment.NewLine}");
        Console.WriteLine("Your item has been added, press ENTER to return");
        Console.ReadLine();
        currentMenu = Menu.Main;
        break;
    }
  }
}




