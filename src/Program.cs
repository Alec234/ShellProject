using System.Collections.Immutable;
using System.Text;

namespace CodeCrafters.Shell.src
{
    class Program
    {
        private static List<string> ValidCommandList = new List<string>();
        private enum ParserState
        {
            Normal,
            SingleQuotes,
            DoubleQuotes
        }


        //prefill the dictionary
        public static void Setup()
        {
            //map commands
            ValidCommandList.Add("echo");
            ValidCommandList.Add("type");
            ValidCommandList.Add("pwd");
            ValidCommandList.Add("cd");
        }

        public static void RunCommand(string command, List<string> commandArgs)
        {
            try
            {
                var redirectedArgs = new List<string>(commandArgs);
                string? stdoutRedirectPath = null;
                ParseStdoutRedirection(redirectedArgs, out stdoutRedirectPath);

                var joined = string.Join(" ", redirectedArgs);
                string returnedMessage = "";

                switch (command)
                {
                    case "echo":
                        returnedMessage = Commands.Echo(joined);
                        break;
                    case "type":
                        returnedMessage = Commands.Type(joined);
                        break;
                    case "pwd":
                        returnedMessage = Commands.Pwd();
                        break;
                    case "cd":
                        returnedMessage = Commands.Cd(joined);
                        break;
                    default:
                        break;
                }

                if (string.IsNullOrEmpty(returnedMessage))
                {
                    return;
                }

                if (stdoutRedirectPath is not null)
                {
                    File.WriteAllText(stdoutRedirectPath, returnedMessage + Environment.NewLine);
                    return;
                }

                Console.WriteLine(returnedMessage);

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
            }
        }

        public static void ValidateCommand(string command, List<string> args)
        {
            var commandArgs = new List<string>(args);
            string? stdoutRedirectPath = null;
            ParseStdoutRedirection(commandArgs, out stdoutRedirectPath);

            if (ValidCommandList.Contains(command))
            {
                RunCommand(command, commandArgs);
                return;
            }

            if (Commands.ExecuteProgram(command, commandArgs, out var stdout, out var stderr))
            {
                if (!string.IsNullOrEmpty(stderr))
                {
                    Console.Error.Write(stderr);
                }

                if (string.IsNullOrEmpty(stdout))
                {
                    return;
                }

                if (stdoutRedirectPath is not null)
                {
                    File.WriteAllText(stdoutRedirectPath, stdout);
                    return;
                }

                Console.Write(stdout);
                return;
            }

            // 3) Not found
            Console.WriteLine($"{command}: command not found");
        }

        private static void ParseStdoutRedirection(List<string> args, out string? stdoutRedirectPath)
        {
            stdoutRedirectPath = null;

            for (int i = 0; i < args.Count; i++)
            {
                if (args[i] != ">" && args[i] != "1>")
                {
                    continue;
                }

                if (i + 1 >= args.Count)
                {
                    Console.Error.WriteLine("redirection: missing filename");
                    args.RemoveAt(i);
                    return;
                }

                stdoutRedirectPath = args[i + 1].Trim();
                args.RemoveAt(i + 1);
                args.RemoveAt(i);
                return;
            }
        }

        public static List<string> HasQuotes(string commandArgs)
        {
            //cases:
            //spaces preserved within quotes
            //adjacent quoted strings are concatenated
            //empty quotes are ignored
            char[] commandArray = commandArgs.ToCharArray();
            List<string> commandArgList = new List<string>();
            StringBuilder sb = new StringBuilder();

            ParserState state = ParserState.Normal;

            void FlushToken()
            {
                if (sb.Length > 0)
                {
                    commandArgList.Add(sb.ToString());
                    sb.Clear();
                }
            }

            //perform state behaviors. remove all quotes at the end
            for (int i = 0; i < commandArray.Length; i++)
            {
                char current = commandArray[i];

                if (current == '\\' && (state == ParserState.Normal || state == ParserState.DoubleQuotes))
                {
                    //if we see a \ thenb we need to reach to the next character and handle it
                    var futureElement = commandArray[i + 1];
                    //handle the case where we are escaping another backslash
                    sb.Append(futureElement);
                    i++;
                    continue;
                }

                switch (state)
                {
                    case ParserState.Normal:
                        if (current == '\'')
                        {
                            state = ParserState.SingleQuotes;
                        }
                        else if (current == '\"')
                        {
                            state = ParserState.DoubleQuotes;
                        }
                        else if (current == ' ')
                        {
                            FlushToken();
                        }
                        else
                        {
                            sb.Append(current);
                        }
                        break;

                    case ParserState.SingleQuotes:
                        if (current == '\'')
                        {
                            state = ParserState.Normal;
                        }
                        else
                        {
                            sb.Append(current);
                        }
                        break;

                    case ParserState.DoubleQuotes:
                        if (current == '"')
                        {
                            state = ParserState.Normal;
                        }
                        else
                        {
                            sb.Append(current);
                        }
                        break;
                }
            }

            FlushToken();
            return commandArgList;
        }

        //stdout can only be triggered through the echo command and the cat command
        public static void ArgumentScanner(string parsedArgs)
        {
            if (parsedArgs.Contains('>'))
            {
                string joined = "I am a joined statement 1>";
                int index = joined.IndexOf("1>");
            }
        }
        static void Main()
        {
            string? userInput = String.Empty;
            bool isRunning = true;
            Setup();
            //Display a prompt
            while (isRunning)
            {
                Console.Write("$ ");
                userInput = Console.ReadLine();
                //parse
                if (userInput == null)
                {
                    continue;
                    //throw new Exception("User input cannot be null");
                }
                else if (userInput == "exit")
                {
                    isRunning = false;
                    break;
                }

                //evaluate
                var tokens = HasQuotes(userInput);
                if (tokens.Count == 0)
                {
                    continue;
                }

                var command = tokens[0];
                var args = tokens.Skip(1).ToList();
                ValidateCommand(command, args);
            }

        }
    }
}
