class Program
{
    //string string, string for now. later we will build an object with a func to be called once x
    //key is searched
    private static Dictionary<string, string> ValidCommands = new Dictionary<string, string>();

    public static string ValidateCommand(string command)
    {
        string returnMessage = $"{command}" + ": command not found";
        return returnMessage;
    }




    static void Main()
    {
        // TODO: Uncomment the code below to pass the first stage
        Console.Write("$ ");
        string userInput = String.Empty;
        userInput = Console.ReadLine();
        if(userInput == null)
        {
            throw new Exception("User input cannot be null");
        }
        Console.WriteLine(ValidateCommand(userInput));
    }
}
