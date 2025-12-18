

namespace Patin;

// procedemos a hacer la clase de entrada de teclado para que el codgio principal quede mas limpio
public static class EntradaTeclado
{
    // cuando hacemos el llamamiento desde el menu principal lo mandamos aqui y empieza a funcionar 
    public static string TextoVacio(string msg)
    {
        string? texto = "";
        // bucle para comprobar que el texto no esta vacio
        do
        {
            Console.WriteLine(msg);
            texto = Console.ReadLine();
            if (texto == null || texto == "") Console.WriteLine("No puede dejarse vacio");

        } while (texto == null || texto == "");
        // devuelve el texto que se ha introducido y comprovado de que es un valor correcto
        return texto;
    }

    // igual que el anterior pero para enteros con un rango minimo y maximo
    public static int LeerEntero(string msg, int minimo, int maximo)
    {
        int valor = 0;
        string? entrada = "";
        bool correcto = false;
        // bucle para comprobar que el entero es correcto y esta dentro del rango
        do
        {
            Console.WriteLine(msg);
            entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out valor)) Console.WriteLine("Introduce un valor correcto.");
            else if (valor < minimo || valor > maximo) Console.WriteLine("El valor no esta dentro del rango.");
            else correcto = true;
        } while (!correcto);
        // devuelve el valor correcto y comprovado
        return valor;
    }

    // igual que el anterior pero para decimales con un minimo
    public static decimal LeerDecimal(string msg, decimal minimo)
    {
        decimal valor = 0;
        string? entrada = "";
        bool correcto = false;
        // bucle para comprobar que el decimal es correcto y mayor que el minimo
        do
        {
            Console.WriteLine(msg);
            entrada = Console.ReadLine();

            if (!decimal.TryParse(entrada, out valor)) Console.WriteLine("Introduce un valor correcto.");
            else if (valor < minimo) Console.WriteLine("el numero tiene que ser mayor que el minimo");
            else correcto = true;
        } while (!correcto);
        // devuelve el valor correcto y comprovado
        return valor;
    }

    // metodo para leer si o no y devolver un booleano
    public static bool LeerSiNo(string msg)
    {
        string? entrada = "";
        bool valido = false;
        bool resultado = false;

        // bucle para comprobar que la entrada es si o no
        do
        {
            Console.WriteLine(msg);
            entrada = Console.ReadLine();

            //comprobamos las distintas variantes de si y no y las variantes de mayusculas y minusculas y solo s
            if (entrada == "s" || entrada == "S" || entrada == "Si" || entrada == "si")
            {
                resultado = true;
                valido = true;
            }
            // comprobamos las distintas variantes de no y las variantes de mayusculas y minusculas y solo n
            else if (entrada == "n" || entrada == "N" || entrada == "No" || entrada == "no")
            {
                resultado = false;
                valido = true;
            }
            else Console.WriteLine("ponga si o no.");

        } while (!valido);
        return resultado;
    }
}
