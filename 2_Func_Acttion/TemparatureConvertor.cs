using static System.Console;

namespace _2_Func_Acttion
{
    public class TemparatureConvertor
    {
        Func<double, double> toFaherenhite = c => (c * 9/5) + 32; // C is input
        Func<double, double> toCelcius = f => (f - 32) * 5/9;     // F is input

        public void Run()
        {
            var celcius = 25.0;
            var fahrenhite = toFaherenhite(25);
            
            WriteLine($"{celcius} C = {fahrenhite} F");

            celcius = toCelcius(fahrenhite);
            WriteLine($"{fahrenhite} F = {celcius} C");
        }
    }

    
}