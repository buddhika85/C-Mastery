using ExtensionsLib;

namespace _1_Delegates;

public class DiscountDemo
{
    private readonly MyConsole myConsole;
    private readonly DiscountService discountService;
    public DiscountDemo()
    {
        myConsole = new MyConsole();
        discountService = new DiscountService();
        myConsole.WriteFullLine("DISCOUNT Demo - Delegates in C#");
        //RunMenu();
        RunSimpleDemo();
        
    }

    private void RunSimpleDemo()
    {
        DiscountMethod? discountMethodDelegate = null;                          // delegate instance
        discountMethodDelegate = discountService.ApplySeasonalDiscount;         // ApplySeasonalDiscount added              

        discountMethodDelegate += discountService.ApplyBlackFridayDiscount;     // chaining ApplySeasonalDiscount + ApplyBlackFridayDiscount
        discountMethodDelegate -= discountService.ApplySeasonalDiscount;        // removing ApplySeasonalDiscount

        if (discountMethodDelegate is not null)
            myConsole.WriteFullLine($"{discountMethodDelegate(100)}");          // calling - will call only ApplyBlackFridayDiscount method with 50
    }

    private void RunMenu()
    {            
        var originalPrice = myConsole.ReadDecimal("Original price $: ", "Error - invalid price");
        var afterDiscountPrice = originalPrice;
        foreach(var discountType in discountService.DiscountTypes)
        {
            var discountApplied = myConsole.ReadYesNoAnswer($"\nApplying {discountType.Name} [Y/N]: ");
            if (discountApplied)
            {
                var beforePrice = afterDiscountPrice;
                afterDiscountPrice = discountType.DiscountMethod(afterDiscountPrice);
                myConsole.WriteFullLine($"\tApplied {discountType.Name}. Price reduced from ${beforePrice} to ${afterDiscountPrice}");
            }
        }

        myConsole.WriteFullLine($"\nAfter Discount Price is $: {afterDiscountPrice}");
    }

   
}

public delegate decimal DiscountMethod(decimal price);                  // delegate is a data type which can store method pointer

public class DiscountType
{
    public required string Name { get; set; }                           
    public required DiscountMethod DiscountMethod {get; set;}           // storing method pointer
}    

public class DiscountService
{       
    public List<DiscountType> DiscountTypes { get; }

    public DiscountService()
    {
        DiscountTypes =
        [
            new() { Name = "Seasonal Discount", DiscountMethod = ApplySeasonalDiscount },
            new() { Name = "Black Friday Discount", DiscountMethod = ApplyBlackFridayDiscount }
        ];
    }


    public decimal ApplySeasonalDiscount(decimal price) => price * 0.8m;
    public decimal ApplyBlackFridayDiscount(decimal price) => price * 0.5m;
}

