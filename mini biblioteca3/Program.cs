namespace mini_biblioteca3
{
    internal static class Program
    {


        internal static class Program
        {
            private const string ArchivoDatos = "biblioteca.json";

            static void Main()
            {
                var biblioteca = new Biblioteca();
                biblioteca.CargarDesdeArchivo(ArchivoDatos);

                while (true)
                {

                    Console.WriteLine("=== MINI BIBLIOTECA ===");
                    Console.WriteLine("1) Agregar libro");
                    Console.WriteLine("2) Buscar por título");
                    Console.WriteLine("3) Buscar por ISBN");
                    Console.WriteLine("4) Eliminar por ISBN");
                    Console.WriteLine("5) Listar todos");
                    Console.WriteLine("6) Guardar y salir");
                    Console.WriteLine("0) Salir sin guardar");
                    Console.Write("Seleccione una opción: ");
                    var opcion = Console.ReadLine()?.Trim();

                    try
                    {
                        switch (opcion)
                        {
                            case "1":
                                AgregarLibro(biblioteca);
                                break;
                            case "2":
                                BuscarPorTitulo(biblioteca);
                                break;
                            case "3":
                                BuscarPorISBN(biblioteca);
                                break;
                            case "4":
                                EliminarPorISBN(biblioteca);
                                break;
                            case "5":
                                ListarTodos(biblioteca);
                                break;
                            case "6":
                                biblioteca.GuardarEnArchivo(ArchivoDatos);
                                Console.WriteLine("Guardado. Saliendo...");
                                return;
                            case "0":
                                Console.WriteLine("Saliendo sin guardar...");
                                return;
                            default:
                                Console.WriteLine("Opción no válida.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }

                    Console.WriteLine("\nPulse una tecla para continuar...");

                }
            }

            private static void AgregarLibro(Biblioteca biblioteca)
            {
                Console.WriteLine("\n--- Agregar libro ---");
                Console.Write("Título: ");
                var titulo = Console.ReadLine() ?? string.Empty;
                Console.Write("Autor: ");
                var autor = Console.ReadLine() ?? string.Empty;
                Console.Write("ISBN (opcional): ");
                var isbn = Console.ReadLine() ?? string.Empty;
                Console.Write("Año (opcional): ");
                var anioText = Console.ReadLine();
                int.TryParse(anioText, out var anio);
                Console.Write("Editorial (opcional): ");
                var editorial = Console.ReadLine() ?? string.Empty;

                var libro = new Libro
                {
                    Titulo = titulo,
                    Autor = autor,
                    ISBN = isbn,
                    Anio = anio,
                    Editorial = editorial
                };

                biblioteca.Agregar(libro);
                Console.WriteLine("Libro agregado correctamente.");
            }

            private static void BuscarPorTitulo(Biblioteca biblioteca)
            {
                Console.WriteLine("\n--- Buscar por título ---");
                Console.Write("Término de búsqueda: ");
                var termino = Console.ReadLine() ?? string.Empty;
                var resultados = biblioteca.BuscarPorTitulo(termino);
                MostrarColeccion(resultados);
            }

            private static void BuscarPorISBN(Biblioteca biblioteca)
            {
                Console.WriteLine("\n--- Buscar por ISBN ---");
                Console.Write("ISBN: ");
                var isbn = Console.ReadLine() ?? string.Empty;
                var libro = biblioteca.BuscarPorISBN(isbn);
                if (libro == null)
                    Console.WriteLine("No se encontró ningún libro con ese ISBN.");
                else
                    Console.WriteLine("\n" + libro);
            }

            private static void EliminarPorISBN(Biblioteca biblioteca)
            {
                Console.WriteLine("\n--- Eliminar por ISBN ---");
                Console.Write("ISBN: ");
                var isbn = Console.ReadLine() ?? string.Empty;
                var ok = biblioteca.EliminarPorISBN(isbn);
                Console.WriteLine(ok ? "Libro eliminado." : "No se encontró el libro.");
            }

            private static void ListarTodos(Biblioteca biblioteca)
            {
                Console.WriteLine("\n--- Lista de libros ---");
                MostrarColeccion(biblioteca.Listar());
            }

            private static void MostrarColeccion(System.Collections.Generic.IEnumerable<Libro> coleccion)
            {
                var lista = new System.Collections.Generic.List<Libro>(coleccion);
                if (lista.Count == 0)
                {
                    Console.WriteLine("No hay libros.");
                    return;
                }

                for (int i = 0; i < lista.Count; i++)
                {
                    Console.WriteLine($"\n--- Libro #{i + 1} ---");
                    Console.WriteLine(lista[i]);
                }
            }
        }
    }

}