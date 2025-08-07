
using System;
using System.Collections.Generic;

abstract class Empleado
{
    public string Nombre { get; set; }
    public int ID { get; set; }

    public Empleado(string nombre, int id)
    {
        Nombre = nombre;
        ID = id;
    }

    public abstract double CalcularPago();

    public virtual void Mostrar()
    {
        Console.WriteLine($"Empleado: {Nombre}, ID: {ID}, Pago Semanal: ${CalcularPago():F2}");
    }
}

class EmpleadoAsalariado : Empleado
{
    public double SueldoSemanal { get; set; }

    public EmpleadoAsalariado(string nombre, int id, double sueldo)
        : base(nombre, id)
    {
        SueldoSemanal = sueldo;
    }

    public override double CalcularPago() => SueldoSemanal;
}

class EmpleadoPorHora : Empleado
{
    public double HorasTrabajadas { get; set; }
    public double PagoPorHora { get; set; }

    public EmpleadoPorHora(string nombre, int id, double horas, double tarifa)
        : base(nombre, id)
    {
        HorasTrabajadas = horas;
        PagoPorHora = tarifa;
    }

    public override double CalcularPago()
    {
        return HorasTrabajadas <= 40
            ? HorasTrabajadas * PagoPorHora
            : (40 * PagoPorHora) + ((HorasTrabajadas - 40) * PagoPorHora * 1.5);
    }
}

class EmpleadoPorComision : Empleado
{
    public double Ventas { get; set; }
    public double PorcentajeComision { get; set; }

    public EmpleadoPorComision(string nombre, int id, double ventas, double porcentaje)
        : base(nombre, id)
    {
        Ventas = ventas;
        PorcentajeComision = porcentaje;
    }

    public override double CalcularPago() => Ventas * PorcentajeComision;
}

class EmpleadoAsalariadoConComision : EmpleadoPorComision
{
    public double SalarioBase { get; set; }

    public EmpleadoAsalariadoConComision(string nombre, int id, double baseSalario, double ventas, double porcentaje)
        : base(nombre, id, ventas, porcentaje)
    {
        SalarioBase = baseSalario;
    }

    public override double CalcularPago()
    {
        double bonificacion = SalarioBase * 0.10;
        return SalarioBase + bonificacion + base.CalcularPago();
    }
}

// The issue is caused by an extra closing brace `}` at the end of the file.
// This brace does not correspond to any open block and should be removed.

class Program
{
    static List<Empleado> empleados = new List<Empleado>();
    static int siguienteID = 1;

    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n=== MENÚ DE NÓMINA ===");
            Console.WriteLine("1. Agregar Empleado Asalariado");
            Console.WriteLine("2. Agregar Empleado por Hora");
            Console.WriteLine("3. Agregar Empleado por Comisión");
            Console.WriteLine("4. Agregar Empleado Asalariado con Comisión");
            Console.WriteLine("5. Mostrar pagos semanales");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarAsalariado(); break;
                case "2": AgregarPorHora(); break;
                case "3": AgregarPorComision(); break;
                case "4": AgregarAsalariadoConComision(); break;
                case "5": MostrarPagos(); break;
                case "6": continuar = false; break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }
    }

    static void AgregarAsalariado()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Sueldo semanal: ");
        double sueldo = double.Parse(Console.ReadLine());

        empleados.Add(new EmpleadoAsalariado(nombre, siguienteID++, sueldo));
        Console.WriteLine("Empleado agregado.");
    }

    static void AgregarPorHora()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Horas trabajadas: ");
        double horas = double.Parse(Console.ReadLine());
        Console.Write("Pago por hora: ");
        double tarifa = double.Parse(Console.ReadLine());

        empleados.Add(new EmpleadoPorHora(nombre, siguienteID++, horas, tarifa));
        Console.WriteLine("Empleado agregado.");
    }

    static void AgregarPorComision()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ventas realizadas: ");
        double ventas = double.Parse(Console.ReadLine());
        Console.Write("Porcentaje comisión (Ej: 0.05 para 5%): ");
        double porcentaje = double.Parse(Console.ReadLine());

        empleados.Add(new EmpleadoPorComision(nombre, siguienteID++, ventas, porcentaje));
        Console.WriteLine("Empleado agregado.");
    }

    static void AgregarAsalariadoConComision()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Salario base semanal: ");
        double baseSalario = double.Parse(Console.ReadLine());
        Console.Write("Ventas realizadas: ");
        double ventas = double.Parse(Console.ReadLine());
        Console.Write("Porcentaje comisión (Ej: 0.05 para 5%): ");
        double porcentaje = double.Parse(Console.ReadLine());

        empleados.Add(new EmpleadoAsalariadoConComision(nombre, siguienteID++, baseSalario, ventas, porcentaje));
        Console.WriteLine("Empleado agregado.");
    }

    static void MostrarPagos()
    {
        Console.WriteLine("\n--- Pagos Semanales ---");
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (Empleado emp in empleados)
        {
            emp.Mostrar();
        }
    }
}
