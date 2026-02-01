public class Program
{
    public static void Main(string[] args)
    {
        string dest;
        string source;

        if( args.Length < 2 )
        {
            Console.WriteLine("Two directory paths are needed to compare them.");
            Console.WriteLine("Enter destination directory: ");
            dest = Console.ReadLine();
            Console.WriteLine("Enter source directory: ");
            source = Console.ReadLine();
        }
        else
        {
            dest = args[0];
            source = args[1];
        }

        if( string.IsNullOrEmpty(dest) || string.IsNullOrEmpty(source))
        {
            return;
        }

        string destDirectoryPath = dest;
        string sourceDirectoryPath = source;

        string path = "Output.txt";
        using (StreamWriter sw = File.CreateText(path))
        {
            int index = 0;
            DetermineDifferences(destDirectoryPath, sourceDirectoryPath, sw, ref index);
        }
    }

    public static void DetermineDifferences( string destDirectoryPath, string sourceDirectoryPath, StreamWriter sw, ref int index )
    {
        // Get all directories under the paths
        List<string> destDirectories;
        try
        {
            destDirectories = Directory.EnumerateDirectories(destDirectoryPath).ToList();
        }
        catch ( DirectoryNotFoundException ex )
        {
            return;
        }
        List<string> sourceDirectories = Directory.GetDirectories(sourceDirectoryPath).ToList();

        

        // Get all directory names under the paths
        List<string> destDirectoryNames = destDirectories.Select( ds => 
            { 
                DirectoryInfo directoryInfo = new DirectoryInfo(ds);
                return directoryInfo.Name;
            }).ToList();
        List<string> sourceDirectoryNames = sourceDirectories.Select(ss =>
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(ss);
            return directoryInfo.Name;
        }).ToList();

        // Get the missing directory names
        List<string> missingDirectoryNames = sourceDirectories.Select(ss =>
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(ss);
                return directoryInfo.Name;
            }).ToList();
        missingDirectoryNames.RemoveAll( ss => destDirectoryNames.Contains(ss));

        // Get all files under the paths
        List<string> destFiles = Directory.EnumerateFiles(destDirectoryPath).ToList();
        List<string> missingFiles = Directory.EnumerateFiles(sourceDirectoryPath).ToList();

        // Get just the names
        destFiles = destFiles.Select(ds => Path.GetFileName(ds)).ToList();
        missingFiles = missingFiles.Select(ss => Path.GetFileName(ss)).ToList();

        // Get the missing file names
        missingFiles.RemoveAll(sf => destFiles.Contains(sf));

        // List the current directory being checked
        if ( missingFiles.Count > 0 || missingDirectoryNames.Count > 0 )
        {
            sw.WriteLine($"{sourceDirectoryPath}:");
        }

        // List out the missing file names
        if( missingFiles.Count > 0 )
        {
            sw.WriteLine($"Destination directory is missing {missingFiles.Count} files:");
            foreach(string file in missingFiles)
            {
                sw.WriteLine($"{++index} : {file}");
            }
        }

        // List out the missing directory names
        if( missingDirectoryNames.Count > 0 )
        {
            sw.WriteLine($"Destination directory is missing {missingDirectoryNames.Count}:");
            foreach(string directory in missingDirectoryNames)
            {
                sw.WriteLine($"{++index} : {directory}");
            }
        }

        if (missingFiles.Count > 0 || missingDirectoryNames.Count > 0)
        {
            sw.WriteLine();
        }

        foreach ( string directoryName in sourceDirectoryNames )
        {
            DetermineDifferences(destDirectoryPath + "\\" + directoryName, sourceDirectoryPath + "\\" + directoryName, sw, ref index);
        }
    }
}