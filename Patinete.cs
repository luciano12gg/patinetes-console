

namespace Patin;

//inicializamos la clase patinete con sus propiedades y metodos

public class Patinete
{
    public string Codigo { get; private set; }
    public string Modelo { get; private set; }
    public  decimal PrecioMinuto { get; private set; }
    public int NivelBateria { get; private set; }
    public EstadoPatinete Estado {  get; private set; }

    // constructor de la clase patinete, el cual creara cada objeto con los de bateria al 100 y el estado libre
    public Patinete(string codigo, string modelo, decimal precio)
    {
        Codigo = codigo;
        Modelo = modelo;
        PrecioMinuto = precio;
        NivelBateria = 100;
        Estado = EstadoPatinete.Libre;
    }

    public void Alquilar()
    {
        //lamamos una excepcion si el patinete no esta libre
        if (Estado != EstadoPatinete.Libre) throw new Exception("Patinete no disponible");

        // mandamos un mensaje si la bateria es menor al 20
        if (NivelBateria < 20)
        {
            Console.WriteLine("El patinete no tiene suficiente bateria.");
            return;
        }
        //pasa el estado a ocupado
        Estado = EstadoPatinete.Ocupado;

    }

    public void Devolver(int minutos, bool averia)
    {
        // nos aseguramos de que el patinete este alquilado
        if (Estado != EstadoPatinete.Ocupado)
        {
            Console.WriteLine("El patiente no esta alquilado, no se puede devolver.");
            return;
        }

        // hacemos la logica para que le baje la bateria y cambie el estado dependiendo de si tiene averia o no

        int maxMinutos = NivelBateria * 5;
        if (minutos > maxMinutos)
        {
            Console.WriteLine("ERROR: El patinete no tiene bateria suficiente para tantos minutos.");
            Console.WriteLine($"Maximo de minutos: {maxMinutos}  minutos.");
            return;
        }

        int consumo = minutos / 5;
        NivelBateria -= consumo;

        if (NivelBateria < 0) NivelBateria = 0;

        if (averia) Estado = EstadoPatinete.Roto;
        else if (NivelBateria < 20) 
        {
            Estado = EstadoPatinete.Roto;
            Console.WriteLine("La bateria se encuentra por debajo del 20%, se va a enviar a reparacion");
        }
        else Estado = EstadoPatinete.Libre;


        // hacemos un llamamiento al tarificador para calcular el coste del viaje
        decimal coste = Tarificador.CalcularCosto(PrecioMinuto, minutos);
        Console.WriteLine($"coste del viaje ({minutos} minutos: {coste:F2} euros)");
    }

    public void ReporteAveria()
    {
        Estado = EstadoPatinete.Roto;
    }

    public void EnviarReparar()
    {

        // solo se puede enviar a reparar si solo se da alguno de los dos estados
        if (Estado == EstadoPatinete.Roto || Estado == EstadoPatinete.Libre)
        {
            Estado = EstadoPatinete.Reparacion;
        }
        else
        {
            Console.WriteLine("El patinete no se puede andar a reparar si no esta roto.");
        }
    }

    // pasamos a liberar el patinete y cambiar el estado a libre y la bateria a 100
    public void FinReparacion()
    {
        Estado = EstadoPatinete.Libre;
        NivelBateria = 100;
    }

    // esto es un metodo para mostarr la informacion de cada patienete, lo usareos para recorer las listas y que muestre la informacion de cada patinete
    public void MostrarInformacion()
    {
        Console.WriteLine($"[{Codigo}] modelo: {Modelo} | precio: {PrecioMinuto} | bateria: {NivelBateria} | estado: {Estado}");
    }
}


