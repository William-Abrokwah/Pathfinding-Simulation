public class Order
{
    public Character character;
    public House house;

    // The bot delivering the order (null until a bot takes it)
    public DeliveryBot bot;

    public float timePlaced;

    public Order(Character character, House house, float timePlaced)
    {
        this.character = character;
        this.house = house;
        this.timePlaced = timePlaced;
        bot = null;
    }
}