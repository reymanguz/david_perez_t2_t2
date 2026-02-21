using System;
using System.Collections.Generic;

namespace RunningApp
{
    class Usuario
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public List<Entrenamiento> Entrenamientos { get; set; }

        public Usuario(string email, string password)
        {
            Email = email;
            Password = password;
            Entrenamientos = new List<Entrenamiento>();
        }
    }

    class Entrenamiento
    {
        public double Distancia { get; set; }
        public double Tiempo { get; set; }

        public Entrenamiento(double distancia, double tiempo)
        {
            Distancia = distancia;
            Tiempo = tiempo;
        }

        public double CalcularRitmo()
        {
            return Tiempo / Distancia;
        }
    }

    class Program
    {
        static List<Usuario> usuarios = new List<Usuario>();
        static Usuario usuarioLogeado = null;

        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                if (usuarioLogeado == null)
                {
                    Console.WriteLine("\n--- RUNNING APP ---");
                    Console.WriteLine("1. Registrar usuario");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Salir");
                    Console.Write("Seleccione opción: ");
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            RegistrarUsuario();
                            break;
                        case "2":
                            Login();
                            break;
                        case "3":
                            salir = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                else
                {
                    MenuUsuario();
                }
            }
        }

        static void RegistrarUsuario()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();

            foreach (Usuario u in usuarios)
            {
                if (u.Email == email)
                {
                    Console.WriteLine("Ese usuario ya existe.");
                    return;
                }
            }

            Console.Write("Password: ");
            string password = Console.ReadLine();

            usuarios.Add(new Usuario(email, password));
            Console.WriteLine("Usuario registrado correctamente.");
        }

        static void Login()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            foreach (Usuario u in usuarios)
            {
                if (u.Email == email && u.Password == password)
                {
                    usuarioLogeado = u;
                    Console.WriteLine("Login correcto.");
                    return;
                }
            }

            Console.WriteLine("Datos incorrectos.");
        }

        static void MenuUsuario()
        {
            Console.WriteLine($"\n--- Bienvenido {usuarioLogeado.Email} ---");
            Console.WriteLine("1. Registrar entrenamiento");
            Console.WriteLine("2. Listar entrenamientos");
            Console.WriteLine("3. Vaciar entrenamientos");
            Console.WriteLine("4. Cerrar sesión");
            Console.Write("Seleccione opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarEntrenamiento();
                    break;
                case "2":
                    ListarEntrenamientos();
                    break;
                case "3":
                    VaciarEntrenamientos();
                    break;
                case "4":
                    usuarioLogeado = null;
                    Console.WriteLine("Sesión cerrada.");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        static void RegistrarEntrenamiento()
        {
            Console.Write("Distancia (km): ");
            double distancia = Convert.ToDouble(Console.ReadLine());

            Console.Write("Tiempo (minutos): ");
            double tiempo = Convert.ToDouble(Console.ReadLine());

            usuarioLogeado.Entrenamientos.Add(new Entrenamiento(distancia, tiempo));
            Console.WriteLine("Entrenamiento registrado.");
        }

        static void ListarEntrenamientos()
        {
            if (usuarioLogeado.Entrenamientos.Count == 0)
            {
                Console.WriteLine("No hay entrenamientos.");
                return;
            }

            int contador = 1;

            foreach (Entrenamiento e in usuarioLogeado.Entrenamientos)
            {
                Console.WriteLine($"Entrenamiento {contador}: {e.Distancia} km en {e.Tiempo} min - Ritmo: {e.CalcularRitmo():F2} min/km");
                contador++;
            }
        }

        static void VaciarEntrenamientos()
        {
            usuarioLogeado.Entrenamientos.Clear();
            Console.WriteLine("Entrenamientos eliminados.");
        }
    }
}
