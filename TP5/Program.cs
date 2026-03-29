namespace TP5
{
    internal class Program
    {
        class DataGeneric<T>
        {
            private T data;

            // Constructor
            public DataGeneric(T data)
            {
                this.data = data;
            }

            // Method untuk print data
            public void PrintData()
            {
                Console.WriteLine("Data yang tersimpan adalah: " + data);
            }
        }
        static void Main(string[] args)
        {
            // Ganti dengan NIM kamu
            string nim = "12345678";

            // Membuat object dari class generic
            DataGeneric<string> data = new DataGeneric<string>(nim);

            // Memanggil method PrintData
            data.PrintData();

            Console.ReadLine();
        }
    }
}
