
namespace Patin;

class Progam
{
    static void Main(String[] args)
    {
        Console.WriteLine("===Bienvenido a la aplicacion de gestion de patinetes===");
        Console.WriteLine("==============Luciano Gomez Galvez==============");
        // se crea el objeto central, que gestiona los patinetes y almacena los datos
        Central central = new Central();
        // hacemos llamamiento al menu
        Menu(central);
    }

    static void Menu(Central central)
    {

        int msg;

        do
        {
            MenuMostrar();
            // EntradaTeclado saldra varias veces, basicamente se manda las entradas de teclado para comprovar que son correctas
            msg = EntradaTeclado.LeerEntero("Elije una opcion de las mostradas: ", 1, 6);
            //tenemos un switch moderno, el cual simplifica y mejora la legibilidad del codigo, que hace llamamiento a los diferentes metodos del programa
            //se registra el metodo que selecciones y al final se ejecuta, se guarda en una variable de tipo Action que es accion
            Action accion = msg switch
            {
                1 => () => RegistrarPatin(central),
                2 => () => central.VerDisponivilidad(),
                3 => () => AlquilarPatin(central),
                4 => () => DevolverPatin(central),
                5 => () => Mantenimiento(central),
                6 => () => Console.WriteLine("Saliendo de la aplicacion...."),
                _ => () => Console.WriteLine("opcion no valida")
            };

            accion();

            //si es incomdo, puedes quitar esto para que no se borre el codigo.
            if (msg != 6)
            {
                Console.WriteLine("Pulsa cualquier tecla para continuar: ");
                Console.ReadLine();
                Console.Clear();
            }
            
        } while (msg != 6);

    }

    // las distintas opciones que le saldran al usuario por pantalla
    static void MenuMostrar()
    {
        Console.WriteLine("=======MENU PATIN=======");
        Console.WriteLine("1. Registrar un patiente");
        Console.WriteLine("2. Lista de disponibles");
        Console.WriteLine("3. Alquilar");
        Console.WriteLine("4. Devolver");
        Console.WriteLine("5. Mantenimiento");
        Console.WriteLine("6. Salir");
        Console.WriteLine("===============================");
    }
    // metodo para registrar un patinete
    static void RegistrarPatin(Central central)
    {
        Console.WriteLine("======= Registro de patiente =======");

        string codigo = EntradaTeclado.TextoVacio("Ponga el codigo del patinete (Caracter unico): ");
        string modelo = EntradaTeclado.TextoVacio("Ponga el modelo del patinete: ");
        decimal preciominuto = EntradaTeclado.LeerDecimal("Ponga el precio por minuto del patinete: ", 0.01m);

        Patinete nuevo = new Patinete(codigo, modelo, preciominuto);
        // se registra el nuevo patinete en la central
        central.Registrar(nuevo);
    }
    // metodo para alquilar un patinete
    static void AlquilarPatin(Central central)
    {
        Console.WriteLine("======= Alquiler de patiente =======");

        // esto puedes quitarlo si te molesta, es para que el usuario vea los patinetes disponibles antes de alquilar uno
        Console.WriteLine("Patinetes disponibles: ");        
        central.VerDisponivilidad();

        string codigo = EntradaTeclado.TextoVacio("Introduce el codigo del patinete: ");
        //busca los dsitintos patinetes por su codigo
        Patinete?  p = central.Buscar(codigo);

        if (p == null)
        {
            Console.WriteLine("El patinete no existe.");
            return;
        }
        // se intenta alquilar el patinete, si no se a podido se muestra un mensaje de error y se recoge la excepcion
        try
        {
            p.Alquilar();
            Console.WriteLine("El patinete se ha alquilado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR. El patinete no ha podido ser alquilado. " + ex.Message);
        }
    }

    static void DevolverPatin(Central central)
    {
        Console.WriteLine("======= Devolucion del patiente =======");
        // esto puedes quitarlo si te molesta, es para que el usuario vea los patinetes disponibles antes de devolver uno
        Console.WriteLine("Patinetes ocupados: ");
        central.VerOcupados();


        string codigo = EntradaTeclado.TextoVacio("Introduce el codigo del patinete que estes usando: ");
        Patinete? p = central.Buscar(codigo);

        if (p == null)
        {
            Console.WriteLine("El patinete no ha sido encontrado.");
            return;
        }
        //pasamos los maximos y minimos para que no se pueda poner un numero negativo o excesivamente alto
        int minutos = EntradaTeclado.LeerEntero("minutos usados el patinete: ", 1, 1000);
        bool averia = EntradaTeclado.LeerSiNo("¿El patinete tiene alguna averia? (Si/No): ");

        p.Devolver(minutos, averia);
    }
    // metodo para el mantenimiento de los patinetes
    static void Mantenimiento(Central central)
    {
        //creamos un submenu para el mantenimiento
        Console.WriteLine("======= Menu Mantenimiento =======");
        Console.WriteLine("1. Enviar a reparar");
        Console.WriteLine("2. Finalizar reparación");
        Console.WriteLine("0. Volver al menu principal");
        Console.WriteLine("==================================");

        int opcion = EntradaTeclado.LeerEntero("Elije una opcion: ", 0, 2);

        if (opcion == 0) return;


        /* esto es igual que las otras dos opciones de mostrar menu para que sea mas sencillo para el usuario
        puedes quitarlo si te molesta, simplemnete que dependiendo de cual elijas, se mostrara una lista diferente */
        if (opcion == 1)
        {
            Console.WriteLine("Patinetes rotos (se pueden enviar a reparar):");
            central.VerRotos();
        }
        else
        {
            Console.WriteLine("Patinetes en reparación (se puede finalizar):");
            central.VerEnReparacion();
        }




        string codigo = EntradaTeclado.TextoVacio("Ponga el codigo del patinete: ");
        Patinete? p = central.Buscar(codigo);

        if (p == null)
        {
            Console.WriteLine("El patinete no existe o no esta en reparacion");
            return;
        }

        if (opcion == 1)p.EnviarReparar();
        
        else p.FinReparacion();

    }

}


