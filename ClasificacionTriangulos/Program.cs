using System;

class Program
{
    static void Main()
    {
        double a, b, c;
        bool aux = true;

        while (aux)
        {
            Console.WriteLine("----------------VERIFICADOR DE TRIANGULOS----------------\n\n");

            Console.Write("INGRESE EL LADO A DEL TRIANGULO: ");
            try
            {
                a = Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: El valor ingresado no es un número válido.");
                continue;
            }

            Console.Write("\nINGRESE EL LADO B DEL TRIANGULO: ");
            try
            {
                b = Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: El valor ingresado no es un número válido.");
                continue;
            }

            Console.Write("\nINGRESE EL LADO C DEL TRIANGULO: ");
            try
            {
                c = Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: El valor ingresado no es un número válido.");
                continue;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Error: Los lados del triángulo deben ser números positivos.");
                continue;
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("Error: Los lados ingresados no forman un triángulo válido.");
                continue;
            }

            if (a == b && b == c)
            {
                Console.WriteLine("EL TRIANGULO ES EQUILATERO\n\n");
            }
            else if (a != c && b != c && a != b)
            {
                Console.WriteLine("EL TRIANGULO ES ESCALENO\n\n");
            }
            else
            {
                Console.WriteLine("EL TRIANGULO ES ISOSCELES\r\n");
            }

            Console.WriteLine("¿DESEA CONTINUAR? (S/N): ");
            string respuesta = Console.ReadLine().ToUpper();
            if (respuesta != "S")
            {
                aux = false;
                Console.WriteLine("PROGRAMA FINALIZADO");
            }
            else
            {
                Console.Clear();
            }
        }
    }
}