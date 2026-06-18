namespace CodeCrafters.Shell.src
{
    class Program
    {
        //dictionary with a delegate to different commands
        //unsure what the commands will return so returning a flexible object for now
        private static Dictionary<string, Func<string, int>> ValidCommands = new Dictionary<string, Func<string, int>>();


        //prefill the dictionary
        public static void Setup()
        {
            //map commands
            ValidCommands.Add("echo", Commands.Echo);
            ValidCommands.Add("type", Commands.Type);
        }

        public static void ValidateCommand(string command, string commandArgs)
        {
            if(!ValidCommands.TryGetValue(command, out var currentFunction))
            {
                Console.WriteLine($"{command}" + ": command not found");
                return;
            }
    
            currentFunction(commandArgs);

            //Console.WriteLine("Command completed successfully");
        }




        static void Main()
        {
            string userInput = String.Empty;
            bool isRunning = true;
            Setup();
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

                //split the command and the args

                //find the first space
                int firstSpace = userInput.IndexOf(' ');

                string commandName;
                string argumentText;

                if (firstSpace == -1)
                {
                    commandName = userInput;
                    argumentText = "";
                }
                else
                {
                    commandName = userInput[..firstSpace];
                    argumentText = userInput[(firstSpace + 1)..];
                }
                //end copilot code
                //evaluate
                ValidateCommand(commandName, argumentText);
            }

        }
    }
}
