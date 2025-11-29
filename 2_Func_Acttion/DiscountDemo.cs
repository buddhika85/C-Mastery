
using static System.Console;
using ExtensionsLib;

namespace _2_Func_Acttion
{
    public class DiscountDemo
    {
        private MyConsole myConsole;
        private IEnumerable<DiscountType> funcs;

        public DiscountDemo()
        {
            myConsole = new MyConsole();
            funcs = new List<DiscountType>
            {
                new("BlackFridayDiscount", price => price * 0.8m), new ("Seasonal Discount", ApplySeasonalDiscount)
            };
        }

        public void Run()
        {
            var originalPrice = myConsole.ReadDecimal("Order price $:");
            var discountedPrice = originalPrice;
            foreach (var discountFunc in funcs)
            {
                var yes = myConsole.ReadYesNoAnswer($"Apply {discountFunc.Name} [y/n]: ");
                if (yes)
                {
                    discountedPrice = discountFunc.FuncToApply(discountedPrice);
                    WriteLine($"\tApplied {discountFunc.Name} - discounted price now ${discountedPrice}");
                }
            }

            WriteLine($"Discounts applied. Original price was {originalPrice} and discounted price is {discountedPrice}");
        }

        public void RunWithLinq()
        {
            var originalPrice = myConsole.ReadDecimal("Order price $:");
            
            var finalPrice = funcs.Where(x => myConsole.ReadYesNoAnswer($"Apply {x.Name} [y/n]: "))
                                        .Aggregate(originalPrice, (price, x) =>
                                        {
                                            var discountedPrice = x.FuncToApply(price);
                                            WriteLine($"\tApplied {x.Name} - discounted price now ${discountedPrice}");
                                            return discountedPrice;
                                        });

            WriteLine($"Discounts applied. Original price was {originalPrice} and discounted price is {finalPrice}");
        }

        public decimal ApplySeasonalDiscount(decimal price) => price * 0.8m;
        //public decimal ApplyBlackFridayDiscount(decimal price)=> price * 0.5m;
    }

    public record DiscountType(string Name, Func<decimal, decimal> FuncToApply);
}