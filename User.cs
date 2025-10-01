using System.ComponentModel;

namespace App;

class User
{
  public string UserName;
  public string Password;

  public User(string username, string password)
  {
    Password = password;
    UserName = username;
  }

  public bool TryLogin(string username, string password)
  {
    return username == UserName && password == Password;
  }


}