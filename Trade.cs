namespace App;

class Trade
{
  public Item Item;
  public User Buyer;
  public User Seller;
  public TradeStatus Status;
  public Trade(Item item, User buyer, User seller, TradeStatus status)
  {
    Item = item;
    Buyer = buyer;
    Seller = seller;
    Status = status;
  }
}