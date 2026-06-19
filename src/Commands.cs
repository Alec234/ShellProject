using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CodeCrafters.Shell.src
{
    //All commands need to return an exit code
    public static class Commands
    {
        static Commands()
        {

        }
        //keep a running list of types as fields to refer to within static methods
        private static Dictionary<string, string> commandTypeList = new Dictionary<string, string>()
        {
          ["echo"] = "builtin",
          ["exit"] = "builtin",
          ["type"] = "builtin",
          ["test"] = "notbuiltin",
          
        };

        public static int Echo(string commandArgs)
        {
            //error handling in case the user does not provide input after 'echo'
            if(commandArgs.IndexOf(" ") == -1)
            {
                Console.WriteLine("Echo requires additional inputs");
                return 1;
            }
            //here want to repeat everything after 'Echo'
            //slice off 'echo'
            string returnString = commandArgs[0..3].TrimStart();
            Console.WriteLine(commandArgs);
            return 1;
        }


        public static int Type(string commandArgs)
        {
            if (commandTypeList.TryGetValue(commandArgs.ToLowerInvariant(), out var result) && result == "builtin")
            {
                Console.WriteLine($"{commandArgs} is a shell builtin");
                return 0;
            }

            string? pathValue = Environment.GetEnvironmentVariable("PATH");
            string[] paths = (pathValue ?? "")
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

            foreach (var path in paths)
            {
                string searchPath = Path.Combine(path, commandArgs);

                if (!File.Exists(searchPath))
                {
                    continue;
                }

                UnixFileMode mode = File.GetUnixFileMode(searchPath);
                bool canExecute =
                    mode.HasFlag(UnixFileMode.UserExecute) ||
                    mode.HasFlag(UnixFileMode.GroupExecute) ||
                    mode.HasFlag(UnixFileMode.OtherExecute);

                if (canExecute)
                {
                    Console.WriteLine($"{commandArgs} is {searchPath}");
                    return 0;
                }
            }

            Console.WriteLine($"{commandArgs}: not found");
            return 1;
        }
    }    
}