namespace App;

class Trade
{
  public string Item;
  public string Buyer;
  public string Seller;
  public TradeStatus Status;

  public Trade(string item, string buyer, string seller, TradeStatus status)
  {
    Item = item;
    Buyer = buyer;
    Seller = seller;
    Status = status;
  }
}