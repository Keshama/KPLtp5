using System;

namespace TP_MODUL5_103022400060 
{
    public class DataGeneric<T>
    {
        public T Data { get; set; }
        public DataGeneric(T data)
        {
            this.Data = data;
        }
        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {Data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DataGeneric<string> dataNIM = new DataGeneric<string>("13022400060");
            dataNIM.PrintData();
        }
    }
}
