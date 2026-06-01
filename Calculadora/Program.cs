using System.ComponentModel;
using EspacioCalculadora;
Calculadora calc = new Calculadora();

Console.WriteLine("Ingrese una opcion");
bool continuar=true;
while (continuar)
{
    Console.WriteLine($"Reasultado:{calc.Resultado}");
    Console.WriteLine("1.Sumar");
    Console.WriteLine("2.Restar");
    Console.WriteLine("3.Multiplicar");
    Console.WriteLine("4.Dividir");
    Console.WriteLine("5.Limpiar");
    Console.WriteLine("6.Terminar");
    Console.WriteLine("Ingrese la opcion");
    string opcion = Console.ReadLine();
    double num = 0;
    if(opcion == "1" || opcion== "2" || opcion=="3" || opcion== "4")
    {
        Console.WriteLine("Ingrese un numero:");
        num = double.Parse(Console.ReadLine());
    }

    switch (opcion)
    {
        case "1":
            calc.Sumar(num);
            break;  
        case "2":
            calc.Restar(num);
            break;
        case "3":
            calc.Multiplicar(num);
            break;   
        case "4":
            calc.Dividir(num);
            break;
        case "5":
            calc.Limpiar();
            break;
        case "6":
            continuar=false;
            break;         
    }
}