using FullStackFun.Data;
using Microsoft.AspNetCore.Mvc;

namespace FullStackFun.Controllers;

[ApiController]
[Route("[controller]")]
public class MarriottFoodController : ControllerBase
{
    private FoodDbContext _foodContext;

    public MarriottFoodController(FoodDbContext temp)
    {
        _foodContext = temp;
    }
    
    
    [HttpGet(Name = "GetMarriottFood")]
    public IEnumerable<MarriottFood> Get()
    {
        var foodList = _foodContext.Foods.ToList();

        return (foodList);
    }
    
}