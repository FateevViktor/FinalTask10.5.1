using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalTask10._5._1
{
    internal class Program
    {
        static ILogger Logger { get; set; }
        static ICalculation Calculation { get; set; }

        static void Main(string[] args)
        {
            Logger = new Logger();
            Calculation = new Calculation();
            var worker1 = new Worker1(Logger, Calculation);

            worker1.FillData();
            worker1.Summ();

            Console.ReadKey();
        }
    }
    public interface ILogger
    {
        void Event(string message);
        void Error(string message);
    }
    public class Logger : ILogger
    {
        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void Event(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
    public interface IWorker
    {
        void FillData();
        void Summ();
    }
    public interface ICalculation
    {
        int Summation(int x1, int x2);
    }
    public class Calculation : ICalculation
    {
        public int Summation(int x1, int x2)
        {
            return x1 + x2;
        }      
    }
}
