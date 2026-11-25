namespace HelloApp.Inventory.Screen;
class Menu
{
    private static void Options()
    {
        Console.Clear();
        Head.Display();
        Console.WriteLine("1: Buy Product");
        Console.WriteLine("2: Exit\n");
    }
    public static int Show(int[] validOptions)
    {
        string option = "";
        int input = -1;
        bool exit = false;
        int attemp = 1;
        
        do
        {
            Options();
            Console.Write(
                attemp >1 ? $" \"{option}\" is a invalid option, try again, intro the option: " : "Intro the option: "
            );
            try
            {
                option = Console.ReadLine() ?? "0";
                input = int.Parse(option);
                if(validOptions.IndexOf(input) == -1)
                {
                    throw new Exception();
                }    
                exit = true;
            } catch (Exception)
            {
                attemp++;
                exit = false;
            }   
        } while(!exit);
        
        return input;
    }
}