using System;

namespace EsavDoc.Validar.RegistroBD
{
    class Program
    {
        static void Main(string[] args)
        {
            RegistroBD db = new RegistroBD();
            Console.Title = $"REGISTRADOR - DB";
            db.Inicio();
            Console.Read();
        }
    }
}
