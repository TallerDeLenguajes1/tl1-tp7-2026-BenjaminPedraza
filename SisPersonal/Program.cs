using EspacioEmpleado;

Empleado[] empleados = new Empleado[3];

empleados[0] = new Empleado("Pedro", "Pedraza", new DateTime(1965, 8, 12), 'C', new DateTime(2010, 5, 10), 650000, Cargos.Ingeniero);
empleados[1] = new Empleado("Analia", "Gimenez", new DateTime(1988, 3, 25), 'S', new DateTime(2020, 2, 15), 500000, Cargos.Administrativo);
empleados[2] = new Empleado("Carles", "Rodríguez", new DateTime(1970, 11, 2), 'C', new DateTime(1995, 1, 20), 700000, Cargos.Especialista);

double montoTotal=0;
foreach (Empleado empleado in empleados)
{
    montoTotal +=empleado.Salario(); 
}
Console.WriteLine($"Monto total:{montoTotal:C}");
Empleado empleadoCercaJubila= empleados[0];
for(int i = 0; i < empleados.Length; i++)
{
    if (empleados[i].Jubilacion() < empleadoCercaJubila.Jubilacion())
    {
        empleadoCercaJubila=empleados[i];
    }
}
Console.WriteLine("Empleado mas cerca de jubilarse");
Console.WriteLine($"Nombre:{empleadoCercaJubila.Nombre}");
Console.WriteLine($"Apellido:{empleadoCercaJubila.Apellido}");
Console.WriteLine($"Fecha de Nacimiento:{empleadoCercaJubila.FechaNacimiento}");
Console.WriteLine($"Estado Civil:{empleadoCercaJubila.EstadoCivil}");
Console.WriteLine($"Fecha de ingreso a la empresa:{empleadoCercaJubila.FechaIngreso}");
Console.WriteLine($"Sueldo Basico:{empleadoCercaJubila.Sueldo}");
Console.WriteLine($"Cargo:{empleadoCercaJubila.Cargo}");