class Program
{
    //dictionary with a delegate to different commands
    //unsure what the commands will return so returning a flexible object for now
    private static Dictionary<string, Func<string, object>> ValidCommands = new Dictionary<string, Func<string, object>>();

    public static string ValidateCommand(string command)
    {
        if(!ValidCommands.ContainsKey(command))
        {
            return $"{command}" + ": command not found";   
        }

        return "Command completed successfully";
    }




    static void Main()
    {
        string userInput = String.Empty;
        bool isRunning = true;
        //Display a prompt
        while(isRunning)
        {
            Console.Write("$ ");
            userInput = Console.ReadLine();
            //parse
            if(userInput == null)
            {
                throw new Exception("User input cannot be null");
            }
            else if(userInput == "exit")
            {
                isRunning = false;
                break;
            }
            //evaluate
            Console.WriteLine(ValidateCommand(userInput));
        }

    }
}
