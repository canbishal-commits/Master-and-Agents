using System;
using System.IO;
using System.IO.Pipes;
using System.Threading;

namespace Agent
{
    class Program
    {
        static void Main(string[] args)
        {
            string agentName = args[0];

            // Different start time
            Thread.Sleep(int.Parse(agentName) * 200);

            NamedPipeClientStream pipeClient =
                new NamedPipeClientStream(
                    ".",
                    "GuessPipe",
                    PipeDirection.InOut);

            pipeClient.Connect();

            StreamReader reader =
                new StreamReader(pipeClient);

            StreamWriter writer =
                new StreamWriter(pipeClient);

            writer.AutoFlush = true;

            int target =
                int.Parse(reader.ReadLine());

            Random random =
                new Random(
                    Guid.NewGuid().GetHashCode());

            while (true)
            {
                int guess =
                    random.Next(1, 1001);

                Console.WriteLine(
                    "Agent " +
                    agentName +
                    " guessed: " +
                    guess);

                if (guess == target)
                {
                    writer.WriteLine(
                        "Agent " +
                        agentName +
                        " guessed the number " +
                        target);

                    break;
                }

                Thread.Sleep(1);
            }

            Console.ReadLine();
        }
    }
}