using System;

class Program
{
    const int cant = 500; //es la cantidad max de clientes que se guardan
    static string[,] clientes = new string[cant, 2];
    static double[] ventas = new double[cant];
    static double mayor = 0;
    static double menor = 0;
    static double promedio = 0;
    static int filaMayor = -1; // esto es porque todavía no inicialicé nada
    static int filaMenor = -1;
    static string continuar = "";
    static int filaVacia = -1;
    static string duplicado = "";
    static string recuperado = "";
    static int cantidadClientes = 0;
    static double totalVentas = 0;
    public static void Main(string[] args)
    {
        do
        {
            filaVacia = AsignarFilasVacias();  //busca la 1era fila 
            SinLugar(); //avisa si no hay luhar
            duplicado = Busqueda(); //se busca un cliente repetido
            SiElDatoExiste(); //alta nueva o aviso de duplicado
            //dentro de este, si no existe pido el ingreso del cliente
            PedirImporte();
            DeseaContinuar();
        } while (continuar != "N");
        CalcularPomedio();
        SiNoHayCLientes();
        Resultados();

    }
    public static int AsignarFilasVacias()
    {
        for (int fila = 0; fila < cant; fila++) //si dejaba el && filaVacia == -1 se me bugeaba
        {
            if (clientes[fila, 0] == null) //osea (no tiene código cargado)
            {
                return fila; //devolvemos la primera fila vacía
            }
        }
        return -1; // si no hay vacías
    }
    public static void SinLugar()
    {
        if (filaVacia == -1) // no encontró espacio libre
        {
            Console.WriteLine("No hay lugar para más clientes");
        }
        else
        {
            PedirCodigoCliente(); //lo pido separado pa que quede mejor
        }
    }

    public static void PedirCodigoCliente()
    {
        duplicado = "";
        do
        {
            Console.WriteLine("Inserte código cliente: ");
            recuperado = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(recuperado))
            {
                Console.WriteLine("Debe ingresar algún dato válido.");
            }

        } while (String.IsNullOrWhiteSpace(recuperado));
    }
    public static string Busqueda()
    {
        for (int fila = 0; fila < cant; fila++)
        {
            if (clientes[fila, 0] == recuperado)
            {
                return recuperado; 
            }
        }
        return ""; //mirar esto
    }
    public static void SiElDatoExiste()
    {
        if (duplicado == recuperado)
        {
            Console.WriteLine("El cliente ya existe");
        }
        else
        {
            IngresoCliente();
        }
    }
    public static void IngresoCliente()
    {
        clientes[filaVacia, 0] = recuperado;
        String.IsNullOrEmpty(recuperado);
        do
        {
            Console.WriteLine("Inserte nombre cliente: ");
            clientes[filaVacia, 1] = Console.ReadLine();
            if (clientes[filaVacia, 1] == "")
            {
                Console.WriteLine("Debe ingresar algun dato");
            }
        } while (clientes[filaVacia, 1] == "");
    }
    public static void PedirImporte()
    {
        do
        {
            Console.WriteLine("Inserte importe: ");
            recuperado = Console.ReadLine();
            if (!double.TryParse(recuperado, out ventas[filaVacia]))
            {
                Console.WriteLine("Ingrese un importe válido (solo números con decimales).");
            }
            else if (ventas[filaVacia] <= 0)
            {
                Console.WriteLine("Las ventas deben ser mayores a 0.");
            }
        } while (ventas[filaVacia] <= 0);
    }
    public static void DeseaContinuar()
    {
        do
        {
            Console.WriteLine("Ingrese S para continuar y N para no continuar: ");
            continuar = Console.ReadLine().ToUpper();
            if (continuar != "S" && continuar != "N")
            {
                Console.WriteLine("Debe ingresar algun dato");
            }

        } while (continuar != "S" && continuar != "N");
    }

    public static void CalcularPomedio()
    {

        for (int fila = 0; fila < cant; fila++)
        {
            if (clientes[fila, 0] != null) // fila ocupada
            {
                if (cantidadClientes == 0)
                {
                    menor = mayor = ventas[fila];
                    filaMayor = filaMenor = fila;
                }
                else
                {
                    if (ventas[fila] > mayor)
                    {
                        mayor = ventas[fila];
                        filaMayor = fila;
                    }
                    if (ventas[fila] < menor)
                    {
                        menor = ventas[fila];
                        filaMenor = fila;
                    }
                }
                cantidadClientes++;   // aumenta contador de clientes
                totalVentas += ventas[fila]; // acumula ventas
            }
        }
    }
    public static void SiNoHayCLientes()
    {
        if (cantidadClientes == 0)
        {
            Console.WriteLine("\nNo se cargaron clientes.");
            return;
        }
    }
    public static void Resultados()
    { 
        promedio = totalVentas / cantidadClientes;

        Console.WriteLine($"Cliente con MÁS ventas: Código={clientes[filaMayor, 0]}, " + $"Razón Social={clientes[filaMayor, 1]}, Monto={mayor}");
        Console.WriteLine("\n");
        Console.WriteLine($"Cliente con MENOS ventas: Código={clientes[filaMenor, 0]}, " + $"Razón Social={clientes[filaMenor, 1]}, Monto={menor}");
        Console.WriteLine("\n");
        Console.WriteLine($"Promedio de ventas por cliente: {promedio}");
    }
}