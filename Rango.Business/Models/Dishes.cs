using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Dishes
{

    public Guid Id { get; set; }
    public string FoodName { get; set; }
    public double FoodPrice { get; set; }
    public List<string> ListOfIngredients { get; set; }
    public string FoodDescription { get; set; }
    public FoodTypesEnum? FoodTypes { get; set; }
    public string FoodPhotoPath { get; set; }
    
}