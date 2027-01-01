namespace NativeConsoleApp1.Classes;

/// <summary>
/// Provides sample command-processing logic that demonstrates labeled break and continue statements.
/// </summary>
/// <remarks>
/// From JetBrains code.
/// </remarks>
public static class LabeledSample
{
  
    public static void Start()
    {
        string[][] batchedCommands =
        [
            ["save", "skip", "print", "abortBatch", "export"], 
            ["upload", "end", "delete"]
        ];

        ProcessCommands(batchedCommands, 10);
        ProcessCommands(batchedCommands, 2);
        
    }

    public static void ProcessCommands(string[][] commands, int processLimit)
    {
        var processed = 0;

        outer: foreach (var batch in commands)
        {
            inner: foreach (var command in batch)
            {
                switch (command)
                {
                    case "skip": 
                        continue; // Next command.

                    case "abortBatch": 
                        break inner; // Next batch.

                    case "end": 
                        break outer;
                }

                Console.WriteLine($"Processing: {command}");
                processed++;

                if (processed == processLimit)
                    break outer;
            }

            Console.WriteLine("Batch ended");
        }

        Console.WriteLine($"Processed {processed} commands");
    }
}