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
        string userInput = String.Empty;
        //Display a prompt
        while(userInput != "q!")
        {
            Console.Write("$ ");
            userInput = Console.ReadLine();
            //parse
            if(userInput == null)
            {
                throw new Exception("User input cannot be null");
            }
            //evaluate
            Console.WriteLine(ValidateCommand(userInput));
        }

    }
}
