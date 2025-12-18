

namespace Patin;

public class Central
{
    public List<Patinete> Flota { get; private set; }

    public Central()
    {
        Flota = new List<Patinete>();


        Patinete patinete1 = new Patinete("l111", "Mustang gt", 0.25m);
        Patinete patinete2 = new Patinete("a222", "Cupra", 0.20m);
        Patinete patinete3 = new Patinete("v012", "molotov", 0.30m);

        Flota.Add(patinete1);
        Flota.Add(patinete2);
        Flota.Add(patinete3);
    }

    public void Registrar(Patinete patinete)
    {
        // usamos el metodo Buscar que ya hemos creadomsa abajo.
        if(Buscar(patinete.Codigo) != null)
        {
            Console.WriteLine("ERROR: ya existe ese codigo.");
            return;
        }


        Flota.Add(patinete);
        Console.WriteLine("Patinete registrado correctamente.");
    }


    // recorremos las lista y mostramos los patinetes libres con bateria mayor a 20%
    public void VerDisponivilidad()
    {
        bool hayAlguno = false;

        foreach (Patinete p in Flota)
        {
            if (p.Estado == EstadoPatinete.Libre && p.NivelBateria > 20)
            {
                p.MostrarInformacion();
                hayAlguno = true;
            }
        }
        //aqui lo que pasa es que si no hay patinetes disponibles, se muestra un mensaje
        if (hayAlguno == false) Console.WriteLine("No tenemos patinetes disponibles.");
    }

    // buscamos patinetes por su codigo, si los contramos lo devolvemos y si no mandamos un null
    public Patinete? Buscar(string codigo)
    {
        foreach (Patinete p in Flota)
        {
            if (p.Codigo == codigo)
            {
                return p;
            }
        }
        return null;
    }



    /* apartir de aqui abajo, los puedes quitar a gusto, ya que son para que te muestre 
     las distintas opciones qu etienes segun la opcion que has elegido, porque le he aplucado 
    un Console.clear() en el progam.cs, asi no tienes que memorizar los patinetes y sus 
    dsitintos estados */


    // los tres metodos siguen la misma logica que el metodo VerDisponivilidad() pero cambiendo los estados
    public void VerOcupados()
    {
        bool hayAlguno = false;

        foreach (Patinete p in Flota)
        {
            if (p.Estado == EstadoPatinete.Ocupado)
            {
                p.MostrarInformacion();
                hayAlguno = true;
            }
        }

        if (!hayAlguno) Console.WriteLine("No hay patinetes ocupados.");
    }

    public void VerRotos()
    {
        bool hayAlguno = false;

        foreach (Patinete p in Flota)
        {
            if (p.Estado == EstadoPatinete.Roto)
            {
                p.MostrarInformacion();
                hayAlguno = true;
            }
        }

        if (!hayAlguno) Console.WriteLine("No hay patinetes rotos.");
    }

    public void VerEnReparacion()
    {
        bool hayAlguno = false;

        foreach (Patinete p in Flota)
        {
            if (p.Estado == EstadoPatinete.Reparacion)
            {
                p.MostrarInformacion();
                hayAlguno = true;
            }
        }

        if (!hayAlguno) Console.WriteLine("No hay patinetes en reparación.");
    }
}

