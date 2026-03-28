using System;

public class main
{
    public static void Main(string[] agrs)
    {
        int i=0;
        List<string> lista = new List<string>();
        while (true)
        {
            Console.WriteLine("adicione uma nova lista de compra");
            string read = Console.ReadLine();
           
            lista.Add(read);
            //("ola");

            Console.WriteLine("sua lista de compra é :\n");
           foreach(var s in lista)
            {
                Console.WriteLine(s);

            }
        }
    }

}