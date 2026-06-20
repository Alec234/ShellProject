namespace CodeCrafters.Shell.src
{
    class Program
    {
        private static List<string> ValidCommandList = new List<string>();


        //prefill the dictionary
        public static void Setup()
        {
            //map commands
            ValidCommandList.Add("echo");
            ValidCommandList.Add("type");
            ValidCommandList.Add("pwd");
            ValidCommandList.Add("cd");
        }

        public static void RunCommand(string command, string commandArgs)
        {
            switch (command)
            {
                case "echo":
                    Commands.Echo(commandArgs);
                    break;
                case "type":
                    Commands.Type(commandArgs);
                    break;
                case "pwd":
                    Commands.Pwd("");
                    break;
                case "cd":
                    Commands.Cd(command, commandArgs);
                    break;
                default:
                    break;
            }
        }

        public static void ValidateCommand(string command, string commandArgs)
        {
            if(ValidCommandList.Contains(command))
            {
                RunCommand(command, commandArgs);
                return;
            }

            if(Commands.ExecuteProgram(command, commandArgs))
            {
                return;
            }

            // 3) Not found
            Console.WriteLine($"{command}: command not found");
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
