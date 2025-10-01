using App;



List<User> users = new List<User>();

users.Add(new User("Tester", "Pass"));

User? active_user = null;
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
        Console.WriteLine("Welcome to the Trading site");
        Console.WriteLine("Please choose an option 1-3");
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Register");
        Console.WriteLine("3. Exit");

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
    }
  }
}



