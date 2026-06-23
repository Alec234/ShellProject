using System.Text;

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
                    Commands.Cd(commandArgs);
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
        //Assumptions:
        //assume we have already seperated the command from the args
        //assume we already validated that the input contains quotes
        public static List<string> HasQuotes(string commandArgs)
        {
            //cases:
            //spaces preserved within quotes
            //adjacent quoted strings are concatenated
            //empty quotes are ignored
            char[] commandArray = commandArgs.ToCharArray();
            List<string> commandArgList = new List<string>();
            StringBuilder sb = new StringBuilder();
            //state holders
            bool inSingleQuote = false;
            bool inDoubleQuote = false;
            //perform state behaviors. remove all quotes at the end
            for(int i = 0; i < commandArray.Length;i++)
            {
                if(commandArray[i] == '\'' && inDoubleQuote == false)
                {
                    //if we are not in a singlequote state, enter it. Otherwise leave the state
                    inSingleQuote = inSingleQuote ? false : true;
                }
                else if (commandArray[i] == '\"' && inSingleQuote == false)
                {
                    //if we see a double quote and are not in singleQuote state, then begin double Quote state
                    inDoubleQuote = inDoubleQuote ? false : true;
                }
                else if (commandArray[i] == ' ' && inSingleQuote == false && inDoubleQuote == false)
                {
                    if(sb.Length > 0)
                    {
                        commandArgList.Add(sb.ToString());
                        sb.Clear();
                    }
                }
                else
                {
                    sb.Append(commandArray[i]);   
                }
            }
            
            if(sb.Length > 0)
            {
                commandArgList.Add(sb.ToString());
                sb.Clear();
            }

            return commandArgList;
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
                    continue;
                    //throw new Exception("User input cannot be null");
                }
                else if(userInput == "exit")
                {
                    isRunning = false;
                    break;
                }

                //split the command and the args
                List<string> parsedInput = HasQuotes(userInput);

                //evaluate
                ValidateCommand(parsedInput[0], parsedInput.Count > 1 ? string.Join(" ", parsedInput.Skip(1)) : "");
            }

        }
    }
}
