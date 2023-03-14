using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Digestor_Suplente_y_Colon
{
    public class CodeTimeChecker : IDisposable
    {
        public string Name;                       //Object Name
        Stopwatch MyStopWatch;                  //Stopwatch
        string ElapsedMilliseconds;             //Elapsed ms so far
        public List<string> ElapsedTimesList;   //List to store Acids

        public CodeTimeChecker(string Name_)
        {
            Name = Name_;
            MyStopWatch = new Stopwatch();       //Stopwatch instance
            ElapsedTimesList = new List<string>();  //List instance
        }

        /// <summary>
        /// Starts internal StopWatch
        /// </summary>
        public void Start()
        {
            MyStopWatch.Start();
        }
        /// <summary>
        /// Stops internal StopWatch
        /// </summary>
        public void Stop()
        {
            MyStopWatch.Stop();
        }
        /// <summary>
        /// Resets internal Stopwatch
        /// </summary>
        public void Reset()
        {
            MyStopWatch.Reset();
        }
        /// <summary>
        /// Gets current Elapsed time in ms
        /// </summary>
        /// <returns></returns>
        public string GetElapsedMilliseconds()
        {
            ElapsedMilliseconds = MyStopWatch.ElapsedMilliseconds.ToString();
            ElapsedTimesList.Add(ElapsedMilliseconds);
            return ElapsedMilliseconds;
        }
        /// <summary>
        /// Displays List of times
        /// </summary>
        public void DisplayList()
        {
            Console.WriteLine("TIMES {0}", Name);

            for (int i = 0; i < ElapsedTimesList.Count() - 1; i++)
            {
                Console.WriteLine(ElapsedTimesList.ElementAt(i));

            }
        }
        /// <summary>
        /// Stores times to file
        /// </summary>
        public void StoreTimesToFile()
        {
            string path;

            System.IO.Directory.CreateDirectory(Environment.CurrentDirectory + "\\" + this.Name);

            path = Environment.CurrentDirectory + "\\" + this.Name + "\\" + "Test " + DateTime.Now.ToString("M/d/yyyy").Replace("/", "_") + " " + DateTime.Now.ToString("HH:mm:ss tt").Replace(":", "_") + ".txt";


            try
            {
                DisplayList();

                StreamWriter writer = File.AppendText(path);

                for (int i = 0; i < ElapsedTimesList.Count() - 1; i++)
                {
                    writer.WriteLine(ElapsedTimesList.ElementAt(i));
                }

                writer.WriteLine();
                writer.Close();


            }
            catch
            {
                Console.WriteLine("Error");
            }

        }
        /// <summary>
        /// Disposes objects
        /// </summary>
        public void Dispose()
        {
            MyStopWatch = null;

        }

    }
}
