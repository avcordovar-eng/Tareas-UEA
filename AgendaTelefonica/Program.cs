// Agenda telefónica - Práctica 1 de Estructura de Datos (UEA-L-UFB-032)

var agenda = new Agenda(50);
Categoria[] categorias = agenda.Categorias;
int opcion;

do
{
    Console.WriteLine("\n===== AGENDA TELEFÓNICA =====");
    Console.WriteLine("1. Registrar contacto");
    Console.WriteLine("2. Visualizar contactos");
    Console.WriteLine("3. Consultar por nombre");
    Console.WriteLine("4. Reporte de resumen");
    Console.WriteLine("0. Salir");
    opcion = LeerEntero("Opción: ", 0, 4);

    switch (opcion)
    {
        case 1: Registrar(); break;
        case 2: agenda.Visualizar(); break;
        case 3: agenda.Consultar(LeerTexto("Nombre a buscar: ")); break;
        case 4: agenda.Reporte(); break;
    }
} while (opcion != 0);

void Registrar()
{
    try
    {
        string nombres = LeerTexto("Nombres: ");
        string telefono = LeerTexto("Teléfono: ");
        string correo = LeerTexto("Correo: ");
        int edad = LeerEntero("Edad: ", 0, 120);
        for (int i = 0; i < categorias.Length; i++)
            Console.WriteLine($"{i + 1}. {categorias[i].Nombre}");
        int categoria = LeerEntero("Categoría: ", 1, categorias.Length) - 1;
        bool favorito = LeerSiNo("¿Es favorito? (S/N): ");

        agenda.Agregar(new Contacto(nombres, telefono, correo, edad, categorias[categoria], favorito));
        Console.WriteLine("Contacto registrado.");
    }
    catch (ArgumentException ex) { Console.WriteLine("Error: " + ex.Message); }
    catch (InvalidOperationException ex) { Console.WriteLine("Error: " + ex.Message); }
}

string LeerTexto(string mensaje)
{
    string texto;
    do
    {
        Console.Write(mensaje);
        texto = (Console.ReadLine() ?? "").Trim();
        if (texto == "") Console.WriteLine("Error: el dato no puede estar vacío.");
    } while (texto == "");
    return texto;
}

int LeerEntero(string mensaje, int minimo, int maximo)
{
    while (true)
    {
        try
        {
            int numero = int.Parse(LeerTexto(mensaje)); // conversión de string a int
            if (numero >= minimo && numero <= maximo) return numero;
            Console.WriteLine($"Error: ingrese un número entre {minimo} y {maximo}.");
        }
        catch (FormatException) { Console.WriteLine("Error: ingrese solo números enteros."); }
        catch (OverflowException) { Console.WriteLine("Error: el número es demasiado grande."); }
    }
}

bool LeerSiNo(string mensaje)
{
    while (true)
    {
        char respuesta = char.ToUpper(LeerTexto(mensaje)[0]); // conversión de string a char
        if (respuesta == 'S' || respuesta == 'N') return respuesta == 'S'; // de char a bool
        Console.WriteLine("Error: responda con S o N.");
    }
}

// Registro: agrupa el código y el nombre de una categoría
public readonly record struct Categoria(char Codigo, string Nombre);

public class Contacto
{
    // Atributos encapsulados: solo se leen desde fuera
    public string Nombres { get; }
    public string Telefono { get; }
    public string Correo { get; }
    public int Edad { get; }
    public Categoria Categoria { get; }
    public bool Favorito { get; }

    public Contacto(string nombres, string telefono, string correo, int edad,
                    Categoria categoria, bool favorito)
    {
        foreach (char c in nombres)
            if (!char.IsLetter(c) && c != ' ')
                throw new ArgumentException("el nombre solo admite letras y espacios.");

        if (telefono.Length < 9 || telefono.Length > 10 || telefono[0] != '0')
            throw new ArgumentException("el teléfono debe empezar con 0 y tener 9 o 10 dígitos.");
        foreach (char c in telefono)
            if (!char.IsDigit(c))
                throw new ArgumentException("el teléfono solo admite números.");

        int arroba = correo.IndexOf('@');
        if (arroba < 1 || arroba != correo.LastIndexOf('@') || correo.Contains(' ')
            || correo.LastIndexOf('.') < arroba + 2 || correo.EndsWith('.'))
            throw new ArgumentException("el correo no tiene un formato válido.");

        Nombres = nombres;
        Telefono = telefono;
        Correo = correo;
        Edad = edad;
        Categoria = categoria;
        Favorito = favorito;
    }
}

public class Agenda
{
    private readonly Categoria[] categorias =
    {
        new('F', "Familia"), new('T', "Trabajo"), new('O', "Otro")
    };
    private readonly Contacto[] contactos;   // vector
    private readonly int[,] resumen;         // matriz: categoría x (favorito, no favorito)
    private int cantidad = 0;

    // Devuelve una copia para proteger el vector original
    public Categoria[] Categorias => (Categoria[])categorias.Clone();

    public Agenda(int capacidad)
    {
        contactos = new Contacto[capacidad];
        resumen = new int[categorias.Length, 2];
    }

    public void Agregar(Contacto nuevo)
    {
        if (cantidad == contactos.Length)
            throw new InvalidOperationException("la agenda está llena.");
        for (int i = 0; i < cantidad; i++)
            if (contactos[i].Telefono == nuevo .Telefono)
                throw new InvalidOperationException("ese teléfono ya está registrado.");

        contactos[cantidad] = nuevo;
        cantidad++;

        int fila = Array.IndexOf(categorias, nuevo.Categoria);
        int columna = nuevo.Favorito ? 0 : 1;
        resumen[fila, columna]++;
    }

    public void Visualizar()
    {
        if (cantidad == 0) Console.WriteLine("No hay contactos registrados.");
        for (int i = 0; i < cantidad; i++)
            Mostrar(contactos[i]);
    }

    public void Consultar(string nombre)
    {
        int encontrados = 0;
        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Nombres.Contains(nombre, StringComparison.OrdinalIgnoreCase))
            {
                Mostrar(contactos[i]);
                encontrados++;
            }
        }
        if (encontrados == 0) Console.WriteLine("No se encontraron contactos.");
    }

    public void Reporte()
    {
        Console.WriteLine($"\n{"Categoría",-10}{"Favoritos",10}{"Otros",8}{"Total",8}");
        int totalFavoritos = 0;
        for (int i = 0; i < resumen.GetLength(0); i++)
        {
            Console.WriteLine($"{categorias[i].Nombre,-10}{resumen[i, 0],10}{resumen[i, 1],8}" +
                              $"{resumen[i, 0] + resumen[i, 1],8}");
            totalFavoritos += resumen[i, 0];
        }
        Console.WriteLine($"{"Total",-10}{totalFavoritos,10}{cantidad - totalFavoritos,8}{cantidad,8}");

        if (cantidad == 0) return;
        int sumaEdades = 0;
        for (int i = 0; i < cantidad; i++)
            sumaEdades += contactos[i].Edad;
        double promedio = (double)sumaEdades / cantidad; // conversión de int a double
        Console.WriteLine($"Edad promedio: {promedio:F1} años");
    }

    private void Mostrar(Contacto c)
    {
        string marca = c.Favorito ? "*" : " ";
        Console.WriteLine($"{marca} {c.Nombres} | {c.Telefono} | {c.Correo} | " +
                          $"{c.Edad} años | {c.Categoria.Nombre} ({c.Categoria.Codigo})");
    }
}
