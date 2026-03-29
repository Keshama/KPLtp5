using System;

namespace TP_MODUL5_103022400060
{

    public class HaloGeneric
    {
        public void SapaUser<T>(T X)
        {
            Console.WriteLine($"Halo user {X}");
        }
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

                HaloGeneric halo = new HaloGeneric();
                halo.SapaUser<string>("Keisya");

                DataGeneric<string> dataNIM = new DataGeneric<string>("13022400060");
                dataNIM.PrintData();

            }
        }
    }
}
