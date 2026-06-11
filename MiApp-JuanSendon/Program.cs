using System;

class Dado
{
    private int valor;

    public Dado()
    {
        valor = 0;
    }

    public void Tirar()
    {
        Console.Write("Ingrese un valor para el dado (1-6): ");
        valor = int.Parse(Console.ReadLine());
    }

    public void Imprimir()
    {
        Console.WriteLine("Valor: " + valor);
    }

    public int RetornarValor()
    {
        return valor;
    }
}

class JuegoDeDados
{
    private Dado dado1;
    private Dado dado2;
    private Dado dado3;

    public JuegoDeDados()
    {
        dado1 = new Dado();
        dado2 = new Dado();
        dado3 = new Dado();
    }

    public void Jugar()
    {
        Console.WriteLine("Ingrese los valores de los tres dados:");

        dado1.Tirar();
        dado2.Tirar();
        dado3.Tirar();

        Console.WriteLine("\nResultados:");
        dado1.Imprimir();
        dado2.Imprimir();
        dado3.Imprimir();

        if (dado1.RetornarValor() == dado2.RetornarValor() &&
            dado2.RetornarValor() == dado3.RetornarValor())
        {
            Console.WriteLine("\nGanó");
        }
        else
        {
            Console.WriteLine("\nPerdió");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        JuegoDeDados juego = new JuegoDeDados();
        juego.Jugar();

        Console.ReadKey();
    }
}