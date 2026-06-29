using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;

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
            ["pwd"] = "builtin",
            ["cd"] = "builtin"
        };

        public static string Echo(string commandArgs)
        {
            //error handling in case the user does not provide input after 'echo'
            if (string.IsNullOrEmpty(commandArgs))
            {
                //Console.WriteLine("Echo requires additional inputs");
                return "Echo requires additional inputs";
            }

            //Console.WriteLine(commandArgs);
            return commandArgs;
        }

        public static string Type(string commandArgs)
        {
            if (commandTypeList.TryGetValue(commandArgs.ToLowerInvariant(), out var result) && result == "builtin")
            {
                //Console.WriteLine($"{commandArgs} is a shell builtin");
                return $"{commandArgs} is a shell builtin";
            }

            string? pathValue = Environment.GetEnvironmentVariable("PATH");
            string[] paths = (pathValue ?? "")
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

            foreach (var path in paths)
            {
                string searchPath = Path.Combine(path, commandArgs);

                if (IsExecutable(searchPath))
                {
                    Console.WriteLine($"{commandArgs} is {searchPath}");
                    return $"{commandArgs} is {searchPath}";
                }
            }

            Console.WriteLine($"{commandArgs}: not found");
            return $"{commandArgs}: not found";
        }

        public static bool ExecuteProgram(string command, List<string> commandArgs)
        {
            try
            {
                //make sure the executable exists in PATH
                string path = SearchPATH(command);
                //if the command file has execute permissions, execute.
                //otherwise write out to user
                if (IsExecutable(path))
                {
                    // 1. Configure the program setup
                    //going to assume the command also includes the file extension
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = command,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    foreach (var i in commandArgs)
                    {
                        startInfo.ArgumentList.Add(i);
                    }


                    // 2. Start the process and wait for it to complete
                    using (Process process = Process.Start(startInfo))
                    {

                        string stdout = process.StandardOutput.ReadToEnd();
                        string stderr = process.StandardError.ReadToEnd();

                        process.WaitForExit(); // Pauses your C# code until the program closes
                        //return 1 if the process was successful
                        if (!string.IsNullOrEmpty(stdout))
                        {
                            Console.Write(stdout);
                        }

                        if (!string.IsNullOrEmpty(stderr))
                        {
                            Console.Error.Write(stderr);
                        }

                        return process.ExitCode == 0;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

        }

        public static string Pwd()
        {
            //string currentPath = Directory.GetCurrentDirectory();
            //Console.WriteLine(currentPath);
            return Directory.GetCurrentDirectory();
        }

        public static string Cd(string commandArgs)
        {
            string targetPath;
            if (Path.IsPathRooted(commandArgs))
            {
                targetPath = commandArgs;
            }
            else
            {
                if (commandArgs.Contains('~') && !commandArgs.Contains('\''))
                {
                    string homePath = Environment.GetEnvironmentVariable("HOME");
                    targetPath = commandArgs.Replace("~", homePath);
                }
                else
                {
                    targetPath = Path.Combine(Directory.GetCurrentDirectory(), commandArgs);
                }
            }

            targetPath = Path.GetFullPath(targetPath);
            if (!Directory.Exists(targetPath))
            {
                //Console.WriteLine($"cd: {targetPath}: No such file or directory");
                return $"cd: {targetPath}: No such file or directory";
            }

            Directory.SetCurrentDirectory(targetPath);
            return "";
        }

        #region helpers
        //Helpers
        private static bool IsExecutable(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }
            if (OperatingSystem.IsWindows())
            {
                string ext = Path.GetExtension(filePath);
                if (string.IsNullOrEmpty(ext))
                {
                    return false;
                }

                string? pathExtValue = Environment.GetEnvironmentVariable("PATHEXT");
                string[] pathExts = string.IsNullOrWhiteSpace(pathExtValue)
                    ? new[] { ".COM", ".EXE", ".BAT", ".CMD" }
                    : pathExtValue.Split(';', StringSplitOptions.RemoveEmptyEntries);

                foreach (string allowedExt in pathExts)
                {
                    if (ext.Equals(allowedExt, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }

            UnixFileMode mode = File.GetUnixFileMode(filePath);

            if (mode.HasFlag(UnixFileMode.UserExecute)) return true;
            if (mode.HasFlag(UnixFileMode.GroupExecute)) return true;
            if (mode.HasFlag(UnixFileMode.OtherExecute)) return true;

            return false;
        }

        private static string SearchPATH(string command)
        {
            string? pathValue = Environment.GetEnvironmentVariable("PATH");
            string[] paths = (pathValue ?? "")
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

            foreach (var path in paths)
            {
                string searchPath = Path.Combine(path, command);

                if (IsExecutable(searchPath))
                {
                    return searchPath;
                }
            }
            //return empty string if file not found in PATH
            return "";
        }
        #endregion

    }
}