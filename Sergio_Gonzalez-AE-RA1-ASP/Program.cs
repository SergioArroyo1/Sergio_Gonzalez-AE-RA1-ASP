using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public abstract class Contenido
{
    //propiedad automatica
    public string titulo {  get; set; }
    private double minutos;

    public double Minutos { get { return minutos; } set { minutos = value < 0 ? 0.0 : value; } }

    public Contenido(string titulo, double minutos)
    {
        this.titulo = titulo;
        Minutos = minutos;
    }

    public abstract double ObtenerTasaCompresion();

    public abstract string Describir();

    public abstract string Reproducir();

    public override string ToString()
    {
        return $"El titulo: {titulo}, y los minutos: {Minutos}";
    }
}


//clase heredera
public abstract class ContenidoVisual : Contenido
{

    private string ResolucionPantalla { get; set; }


    public ContenidoVisual(string titulo, double minutos, string resolucionPantalla) : base(titulo, minutos)
    {
        ResolucionPantalla = resolucionPantalla;
    }

    public override double ObtenerTasaCompresion()
    {
        if (ResolucionPantalla == "4K (2160p)")
        {

            return 0.6;

        }
        else
        {
            return 0.9;
        }
    }

    public override string Describir()
    {
        return $"{titulo},{Minutos} minutos ";
    }

    public override string Reproducir()
    {
        return $"Inicio Pelicula {titulo} ";
    }


    // clases herederas
    public abstract class ContenidoAuditivo : Contenido
    {

        public double Bitrate { get; set; }

        public ContenidoAuditivo(string titulo, double minutos, double bitrate) : base(titulo, minutos)
        {
            Bitrate = bitrate;

        }

        public override double ObtenerTasaCompresion()
        {
            return 1.0 - (Bitrate / 500);
        }

        public override string Describir()
        {
            return $"{titulo}, {Minutos} (minutos)";

        }
        public override string Reproducir()
        {
            return $"Inicion de cancion: {titulo}";
        }
    }


    class Pelicula : ContenidoVisual
    {
        public string Director { get; set; }

        public Pelicula(string titulo, double minutos, string resolucionPantalla, string director) : base(titulo, minutos, resolucionPantalla)
        {
            Director = director;
        }

        public override string Describir()
        {
            return $"PELICULA {base.Describir()}";
        }

        public override string Reproducir()
        {
            return base.Reproducir();
        }



        //clase heredera
        class Canciones : ContenidoAuditivo
        {

            public string Licencia { get; set; }

            public Canciones(string titulo, double minutos, double bitrate, string licencia) : base(titulo, minutos, bitrate)
            {
                Licencia = licencia;
            }

            public override string Describir()
            {
                return $"CANCION {base.Describir()}";

            }

            public override string Reproducir()
            {
                return $"BITRATE: {Bitrate} {base.Reproducir()}";
            }
        }

        class Programa
        {
            static void Main()
            {
                List<Contenido> contenido = new List<Contenido>();
                contenido.Add(new Canciones("Boheiman Rhapsdoy", 6, 320, "Protegida"));
                contenido.Add(new Canciones("The House of the Rising Sun", 5, 128, "Libre"));
                contenido.Add(new Pelicula("Interestellar", 169, "4K (2160)", "Cristopher Nolan"));
                contenido.Add(new Pelicula("Feast", 7, "480p", "Patrick Osborne"));


                while (true)
                {
                    Console.WriteLine("\nMenu");
                    Console.WriteLine("1.Ver catalogo");
                    Console.WriteLine("2. Reproducir un contenido de un catalogo");
                    Console.WriteLine("3 salir");
                    Console.Write("Elige una opcion: ");

                    if (!int.TryParse(Console.ReadLine(), out int opcion))
                    {
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        continue;
                    }

                    switch (opcion)
                    {
                        case 1:
                            Console.WriteLine("Ver catalogo:");
                            foreach (Contenido con in contenido)
                            {
                                Console.WriteLine(con.Describir());

                            }
                            break;

                        case 2:
                            Console.WriteLine("CATALOGO:");


                            foreach (Contenido con in contenido)
                            {
                                Console.WriteLine(con.Describir());

                            }
                            Console.WriteLine("Ingrese un tipo: ");
                            string tipo = Console.ReadLine();

                            if (tipo == "CANCION")
                            {

                                foreach (Contenido cancion in contenido)
                                {
                                    Console.WriteLine(cancion.Reproducir());
                                }
                            }
                            else if (tipo == "PELICULA")
                            {
                                foreach (Contenido pelicula in contenido)
                                {
                                    Console.WriteLine(pelicula.Reproducir());
                                }
                            }
                            break;
                        case 3:
                            Console.WriteLine("Salir del programa.");
                            return;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;









                    }



                }
            }
        }
    }
}


         
    
