using App;

List<User> users = new List<User>();
List<Item> items = new List<Item>();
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
}



