interface Isaludo
{
    void Saludo();

}

class persona : Isaludo
{
    public string Nombre { get; set; }

    public void Saludo()
    {
        Console.WriteLine($"Hola, Mi nombre es {Nombre}");

    
    
    
    
    }








}

class program
{ 
    static void Main()
    {
        persona P = new persona();

        P.Nombre = "Ramon";
        P.Saludo();

        Console.ReadKey();


    
    
    
    }




}