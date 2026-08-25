namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libro[] libros = new Libro[100];

            int cantidadLibros = 0;
            
            int opcion = 0;

            while (opcion != 6)
            {
                Console.WriteLine("===== BIBLIOTECA =====");
                Console.WriteLine("1. Crear libro");
                Console.WriteLine("2. Borrar libro");
                Console.WriteLine("3. Imprimir lista de libros");
                Console.WriteLine("4. Prestar libro");
                Console.WriteLine("5. Devolver libro");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        crearLibro(libros, ref cantidadLibros);
                        break;

                    case 2:
                        BorrarLibro(libros, ref cantidadLibros);
                        break;

                    case 3:
                        ImprimirLibros(libros, cantidadLibros);
                        break;

                    case 4:
                        PrestarLibro(libros, cantidadLibros);
                        break;

                    case 5:
                        DevolverLibro(libros, cantidadLibros);
                        break;

                    case 6:
                        Console.WriteLine("--------------------------");
                        Console.WriteLine("Saliendo del programa...");
                        Console.WriteLine("--------------------------");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine();
            }
        }
        static void crearLibro(Libro[] libros, ref int cantidadLibros)

        {
            int codigo = Validaciones.LeerEntero("Ingrese el código: ");
            string nombre = Validaciones.LeerTexto("Ingrese el nombre: ");
            string autor = Validaciones.LeerTexto("Ingrese el autor: ");
            DateTime fecha = Validaciones.LeerFecha("Ingrese la fecha (dd/MM/yyyy): ");

            // Creamos el objeto Libro
            Libro nuevoLibro = new Libro(
                    codigo,
                    nombre,
                    autor,
                    fecha,
                    false);

            libros[cantidadLibros] = nuevoLibro;

            cantidadLibros++;

            Console.WriteLine("--------------------------");
            Console.WriteLine("Libro creado correctamente.");
            Console.WriteLine("--------------------------");

        }
        static void BorrarLibro(Libro[] libros, ref int cantidadLibros)

        {
            Console.Write("Ingrese el código del libro que desea borrar: ");
            int codigo = int.Parse(Console.ReadLine());

            // -1 indica que el libro aún no ha sido encontrado
            int posicion = -1;

            // Buscamos el libro dentro del arreglo
            for (int i = 0; i < cantidadLibros; i++)
            {
                if (libros[i].Codigo == codigo)
                {
                    posicion = i;
                    break;
                }
            }

            // Verificamos si encontramos el libro
            if (posicion == -1)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine("No se encontró un libro con ese código.");
                Console.WriteLine("--------------------------");
            }
            else
            {
                // Movemos los libros que están después una posición hacia la izquierda
                for (int i = posicion; i < cantidadLibros - 1; i++)
                {
                    libros[i] = libros[i + 1];
                }

                // Reducimos la cantidad de libros
                cantidadLibros--;

                Console.WriteLine("--------------------------");
                Console.WriteLine("Libro eliminado correctamente.");
                Console.WriteLine("--------------------------");
            }
        }
        static void ImprimirLibros(Libro[] libros, int cantidadLibros)

        {
            // Verificamos si no hay libros registrados
            if (cantidadLibros == 0)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine("No hay libros registrados.");
                Console.WriteLine("--------------------------");
                return;
            }

            // Recorremos todos los libros registrados
            for (int i = 0; i < cantidadLibros; i++)
            {
                Console.WriteLine("----- LIBRO " + (i + 1) + " -----");
                Console.WriteLine("Código: " + libros[i].Codigo);
                Console.WriteLine("Nombre: " + libros[i].Nombre);
                Console.WriteLine("Autor: " + libros[i].Autor);
                Console.WriteLine("Fecha: " + libros[i].Fecha.ToString("dd/MM/yyyy"));
                Console.WriteLine("Prestado: " + libros[i].Prestado);
                Console.WriteLine();
            }
        }
        static void PrestarLibro(Libro[] libros, int cantidadLibros)

        {
            // Pedimos el código del libro
            Console.Write("Ingrese el código del libro que desea prestar: ");
            int codigo = int.Parse(Console.ReadLine());

            // Buscamos el libro
            for (int i = 0; i < cantidadLibros; i++)
            {
                if (libros[i].Codigo == codigo)
                {
                    // Verificamos si el libro ya está prestado
                    if (libros[i].Prestado == true)
                    {
                        Console.WriteLine("--------------------------");
                        Console.WriteLine("El libro ya está prestado.");
                        Console.WriteLine("--------------------------");
                    }
                    else
                    {
                        // Cambiamos el estado a prestado
                        libros[i].Prestado = true;

                        Console.WriteLine("--------------------------");
                        Console.WriteLine("Libro prestado correctamente.");
                        Console.WriteLine("--------------------------");
                    }

                    return;
                }
            }

            // Si terminamos el recorrido y no encontramos el código
            Console.WriteLine("--------------------------");
            Console.WriteLine("No se encontró un libro con ese código.");
            Console.WriteLine("--------------------------");
        }
        static void DevolverLibro(Libro[] libros, int cantidadLibros)

        {
            // Pedimos el código del libro
            Console.Write("Ingrese el código del libro que desea devolver: ");
            int codigo = int.Parse(Console.ReadLine());

            // Buscamos el libro en el arreglo
            for (int i = 0; i < cantidadLibros; i++)
            {
                // Comprobamos si encontramos el código
                if (libros[i].Codigo == codigo)
                {
                    // Verificamos si el libro está prestado
                    if (libros[i].Prestado == false)
                    {
                        Console.WriteLine("--------------------------");
                        Console.WriteLine("El libro no está prestado.");
                        Console.WriteLine("--------------------------");
                    }
                    else
                    {
                        // Cambiamos el estado a disponible
                        libros[i].Prestado = false;

                        Console.WriteLine("--------------------------");
                        Console.WriteLine("Libro devuelto correctamente.");
                        Console.WriteLine("--------------------------");
                    }

                    return;
                }
            }

            // Si no encontramos el código
            Console.WriteLine("--------------------------");
            Console.WriteLine("No se encontró un libro con ese código.");
            Console.WriteLine("--------------------------");
        }

    }

}