using static System.Console;

namespace ExtensionsLib
{
    public class MyConsole {}


    public static class ConsoleReader
    {
        public static decimal ReadDecimal(this MyConsole console, string question)
        {
            decimal price;
            do
            {
                Write($"{question}");                
            }while(!decimal.TryParse(ReadLine(), out price));
            return price;
        }

        public static decimal ReadDecimal(this MyConsole console, string question, string errorMessage = "Invalid Decimal Input!!")
        {           
            while(true)
            {
                Write($"{question}");
                if (decimal.TryParse(ReadLine(), out decimal price))
                    return price;
                WriteLine(errorMessage);
            }
        }

        public static bool ReadYesNoAnswer(this MyConsole console, string question, string errorMessage = "Invalid Input - only Y or N allowed!!")
        {
            while(true)
            {
                Write($"{question}");
                var answer = ReadLine();
                if (!string.IsNullOrWhiteSpace(answer))
                {
                    var lowerFirstChar = char.ToLower(answer[0]);
                    if (lowerFirstChar == 'y') return true;
                    if (lowerFirstChar == 'n') return false;
                }
                WriteLine(errorMessage);
            }
        }
    }

    public static class ConsoleWriter
    {
        public static void WritePartialLine(this MyConsole console, object message) => Write(message);
        public static void WriteFullLine(this MyConsole console, object message) => WriteLine(message);
    }
}