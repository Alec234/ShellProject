namespace CodeCrafters.Shell.src
{
    //All commands need to return an exit code
    public static class Commands
    {
        static Commands()
        {
            
        }

        public static int Echo(string commandArgs)
        {
            //here want to repeat everything after 'Echo'
            //slice off 'echo'
            string returnString = commandArgs[0..3].TrimStart();
            Console.WriteLine(commandArgs);
            return 1;
        }
    }    
}