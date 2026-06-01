namespace EspacioEmpleado;

public enum Cargos
{
    Auxiliar,
    Administrativo,
    Ingeniero,
    Especialista,
    Investigador
}

public class Empleado
{
 private string nombre;
 private string apellido;
 private DateTime fechaNacimiento;
 private char estadoCivil;
 private DateTime fechaIngreso;
 private double sueldo;
 private Cargos cargo;

public string Nombre
    {
        get => nombre;
        set => nombre=value;
    }
public string Apellido
    {
        get => apellido;
        set => apellido=value;
    }
public DateTime FechaNacimiento
    {
        get => fechaNacimiento;
        set => fechaNacimiento=value;
    }   
public char EstadoCivil
    {
        get => estadoCivil;
        set => estadoCivil=value;
    }    
public DateTime FechaIngreso
    {
        get => fechaIngreso;
        set => fechaIngreso=value;
    } 
public double Sueldo
    {
        get => sueldo;
        set => sueldo=value;
    }   
public Cargos Cargo
    {
        get => cargo;
        set => cargo=value;
    }
    public Empleado(string nombre, string apellido, DateTime fecNac, char estadoCivil, DateTime fecIng, double sueldo, Cargos cargo)
    {
        this.nombre = nombre;
        this.apellido = apellido;
        this.fechaNacimiento = fecNac;
        this.estadoCivil = estadoCivil;
        this.fechaIngreso = fecIng;
        this.sueldo = sueldo;
        this.cargo = cargo;
    }

    public int Antiguedad()
    {
        DateTime actual = DateTime.Today;
        int antiguedad = actual.Year - fechaIngreso.Year;
        return antiguedad;
    }
        public int Edad()
    {
        DateTime actual = DateTime.Today;
        int edad = actual.Year - fechaNacimiento.Year;
        return edad;
    }
    public int Jubilacion()
    {
        
        int edad=Edad();
        int tiempoJubilacion=65-edad;
        if(tiempoJubilacion > 65)
        {
            return 0;
        }
        return tiempoJubilacion;
    }
    public double Salario()
    {
        double poradicional;
        int antiguedad=Antiguedad();
        if(antiguedad<=20){
            poradicional=antiguedad*0.01;
        }
        else
        {
            poradicional=antiguedad*0.25;
        }
        double adicional=sueldo*poradicional;
        if (this.cargo == Cargos.Ingeniero || this.cargo == Cargos.Especialista)
        {
            adicional *=1.50; 
        }
        if (char.ToLower(this.estadoCivil) == 'c')
        {
            adicional += 150000;
        }
        return sueldo+adicional;
    }
}