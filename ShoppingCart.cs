namespace knightmoves;

public class ShoppingCart{
    public List<string> items {get;}

    private Logger logger;
    public ShoppingCart(Logger logger){
        items = new List<string>();
        this.logger = logger;
    }
    public void AddItem(string item){
        items.Add(item);
        logger.Log($"Added item '{item}' to cart");
    }
}