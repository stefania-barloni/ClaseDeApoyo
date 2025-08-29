namespace ClaseDeApoyo.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Pedir 5 temperaturas en Celsius entre -10 y 30 grados
            for (int contadorTemp = 1; contadorTemp <= 5; contadorTemp++)
            {
                Console.WriteLine($"Nro. Temperatura: {contadorTemp}");
                Console.Write("INgrese una temperatura entre [-10 y 30]: ");
                var temperaturaCelsius=double.Parse(Console.ReadLine()!);

            }
        }
    }
}
