using Newtonsoft.Json;

namespace Rango.Business.Models;

public class Orders
{
    public string Id { get;  set; }
    public int TableNumber { get; set; }
    public List<string> FoodsOrder { get; set; }
    public string WaiterName { get; set; }
    public string FoodDescription { get; set; }
    public OrderStatusEnum OrderStatus { get; set; }

}