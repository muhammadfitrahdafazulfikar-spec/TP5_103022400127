namespace TP5
{
    internal class Program
    {
        class DataGeneric<T>
        {
            private T data;

            // constructor
            public DataGeneric(T data)
            {
                this.data = data;
            }

            // method untuk print data
            public void PrintData()
            {
                Console.WriteLine("Data yang tersimpan adalah: " + data);
            }
        }
        static void Main(string[] args)
        {
            string nim = "103022400127";

            // membuat object dari class generic
            DataGeneric<string> data = new DataGeneric<string>(nim);

            // memanggil method PrintData
            data.PrintData();

            Console.ReadLine();
        }
    }
}
