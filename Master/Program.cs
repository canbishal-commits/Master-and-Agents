using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;

namespace Master
{
    class Program
    {
        static void Main()
        {
            Random random =
                new Random();

            int target =
                random.Next(1, 1001);

            Console.WriteLine(
                "Target Number: " +
                target);

            NamedPipeServerStream server1 =
                new NamedPipeServerStream(
                    "GuessPipe",
                    PipeDirection.InOut,
                    2);

            NamedPipeServerStream server2 =
                new NamedPipeServerStream(
                    "GuessPipe",
                    PipeDirection.InOut,
                    2);

            Stopwatch timer =
                Stopwatch.StartNew();

            ProcessStartInfo p1 =
                new ProcessStartInfo();

            p1.FileName = "Agent.exe";
            p1.Arguments = "1";

            ProcessStartInfo p2 =
                new ProcessStartInfo();

            p2.FileName = "Agent.exe";
            p2.Arguments = "2";

            Process.Start(p1);
            Process.Start(p2);

            server1.WaitForConnection();
            server2.WaitForConnection();

            StreamWriter w1 =
                new StreamWriter(server1);

            StreamWriter w2 =
                new StreamWriter(server2);

            w1.AutoFlush = true;
            w2.AutoFlush = true;

            w1.WriteLine(target);
            w2.WriteLine(target);

            StreamReader r1 =
                new StreamReader(server1);

            StreamReader r2 =
                new StreamReader(server2);

            bool winnerFound =
                false;

            while (!winnerFound)
            {
                if (server1.IsConnected)
                {
                    string msg1 =
                        r1.ReadLine();

                    if (!string.IsNullOrEmpty(msg1))
                    {
                        timer.Stop();

                        Console.WriteLine();
                        Console.WriteLine(msg1);

                        Console.WriteLine(
                            "Winner: Agent 1");

                        Console.WriteLine(
                            "Time: " +
                            timer.ElapsedMilliseconds +
                            " ms");

                        winnerFound = true;
                    }
                }

                if (server2.IsConnected)
                {
                    string msg2 =
                        r2.ReadLine();

                    if (!string.IsNullOrEmpty(msg2))
                    {
                        timer.Stop();

                        Console.WriteLine();
                        Console.WriteLine(msg2);

                        Console.WriteLine(
                            "Winner: Agent 2");

                        Console.WriteLine(
                            "Time: " +
                            timer.ElapsedMilliseconds +
                            " ms");

                        winnerFound = true;
                    }
                }
            }

            Console.ReadLine();
        }
    }
}