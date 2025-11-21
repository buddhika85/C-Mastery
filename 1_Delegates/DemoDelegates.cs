using static System.Console;
namespace _1_Delegates
{
    public class DemoDelegates
{
    private delegate void PriceCalculatorDelegate(Zone zone, ref decimal price);
    private readonly Zone[] zones =  
    [ 
        new() { Name = "Zone 1", IsHighRisk = false, ShippingFeePercentage = 0.25m },
        new() { Name = "Zone 2", IsHighRisk = true, ShippingFeePercentage = 0.12m },
        new() { Name = "Zone 3", IsHighRisk = false, ShippingFeePercentage = 0.08m },
        new() { Name = "Zone 4", IsHighRisk = true, ShippingFeePercentage = 0.04m },
    ];


    public void Run()
    {
        var again = true;
        do
        {
            Write($"Destination Zone [1-{zones.Length}]? : ");
            if (byte.TryParse(ReadLine(), out byte input) && input > 0 && input <= zones.Length)
            {
                var selectedZone = zones[input - 1];
                WriteLine($"\t{selectedZone.Name} selected.");
                Write("Order price ? : ");
                if (decimal.TryParse(ReadLine(), out decimal orderPrice) && orderPrice > 0)
                {
                    var shipping = new Shipping();
                    PriceCalculatorDelegate calculator = shipping.CalculatePrice;
                    if (selectedZone.IsHighRisk)
                        calculator += shipping.ApplyRiskFee;

                    var price = orderPrice;
                    calculator(selectedZone, ref price);
                    WriteLine($"\tThe shipping fee is : ${price}\n");
                }
            }
            else
            {
                DisplayError("Error - invalid zone input !!");
            }

            Write("Go again [y-n] ? : ");
            if (ReadLine()?[0] == 'n')
            {
                WriteLine("\tExiting !!\n");
                again = false;
            }
            else 
                again = true;

        }while(again);
    }


    private void DisplayError(string errorMessage) => WriteLine($"\t{errorMessage}");
}


public class Zone
{
    public required string Name { get; set; }
    public decimal ShippingFeePercentage { get; set; }
    public bool IsHighRisk { get; set; }
}

public class Shipping
{
    public decimal RiskAddition { get; set; } = 25;
    public void CalculatePrice(Zone zone, ref decimal price)
    {
        price *= zone.ShippingFeePercentage;
    }

    public void ApplyRiskFee(Zone zone, ref decimal price)
    {        
        price += RiskAddition;
    }
}
}