using System.ComponentModel;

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
          ["type"] = "builtin"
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
            if (commandTypeList.TryGetValue(commandArgs.ToLowerInvariant(), out var result))
            {
                Console.WriteLine($"{commandArgs} is a shell {result}");
            }
            else
            {
                Console.WriteLine($"{commandArgs}: not found");
            }
            return 1;
        }
    }    
}