using System;
using System.Collections.Generic;

namespace IglesiaBetesda
{
    // Clase Persona
    class Persona
    {
        public string Nombre { get; set; }

        public Persona(string nombre)
        {
            Nombre = nombre;
        }
    }

    // Clase Asiento
    class Asiento
    {
        public int Numero { get; set; }
        public Persona Ocupante { get; set; }

        public bool EstaLibre()
        {
            return Ocupante == null;
        }
    }

    // Clase Auditorio
    class Auditorio
    {
        public List<Asiento> Asientos { get; set; }

        public Auditorio(int capacidad)
        {
            Asientos = new List<Asiento>();
            for (int i = 1; i <= capacidad; i++)
            {
                Asientos.Add(new Asiento { Numero = i });
            }
        }

        public bool AsignarAsiento(Persona persona)
        {
            foreach (var asiento in Asientos)
            {
                if (asiento.EstaLibre())
                {
                    asiento.Ocupante = persona;
                    return true;
                }
            }
            return false;
        }

        public void MostrarAsientos()
        {
            foreach (var asiento in Asientos)
            {
                if (asiento.Ocupante != null)
                    Console.WriteLine($"Asiento {asiento.Numero}: {asiento.Ocupante.Nombre}");
            }
        }
    }

    // Clase Culto
    class Culto
    {
        public string Dia { get; set; }
        public string Hora { get; set; }
        public Auditorio Auditorio { get; set; }
        public Queue<Persona> ColaEspera { get; set; }

        public Culto(string dia, int capacidad)
        {
            Dia = dia;
            Hora = "6:00 pm";
            Auditorio = new Auditorio(capacidad);
            ColaEspera = new Queue<Persona>();
        }

        public void IngresarPersona(Persona persona)
        {
            if (!Auditorio.AsignarAsiento(persona))
            {
                ColaEspera.Enqueue(persona);
            }
        }

        public void Reporte()
        {
            Console.WriteLine($"\nCulto día {Dia} - {Hora}");
            Console.WriteLine("Personas con asiento:");
            Auditorio.MostrarAsientos();

            Console.WriteLine("\nPersonas en cola de espera:");
            foreach (var p in ColaEspera)
            {
                Console.WriteLine(p.Nombre);
            }
        }
    }

    // Clase Iglesia
    class Iglesia
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IGLESIA CRISTIANA BETESDA");
            Console.WriteLine("Sistema de Gestión de Cultos\n");

            // Definición de cultos
            Culto martes = new Culto("Martes", 20);
            Culto jueves = new Culto("Jueves", 20);
            Culto domingo = new Culto("Domingo", 45);

            // Personas simuladas
            string[] asistentes = {
                "Juan Pérez","María López","Carlos Ruiz","Ana Torres","Luis Gómez",
                "Pedro Castillo","Rosa Mendoza","José Herrera","Lucía Flores","Miguel Ortiz",
                "Daniela Ríos","Andrés Ponce","Verónica Vega","Sofía León","Mateo Cruz",
                "Paola Silva","David Mora","Elena Ramos","Samuel Díaz","Rebeca Paz",
                "Jonathan Valle","Noemí Cedeño","Isaac Molina","Karen Castillo","Josué Andrade",
                "Fernando Luna","Gabriela Núñez","Esteban Paredes","Patricia Molina","Cristian Vera",
                "Marcos Salazar","Natalia Peña","Joel Espinoza","Ruth Benítez","Kevin Alvarado",
                "Mónica Cárdenas","Óscar Freire","Belén Quintero","Héctor Zambrano","Valeria Mena",
                "Elias Romero","Diana Cabrera","Ángel Suárez","Paúl Lema","Camila Viteri",
                "Mauricio Tapia","Lorena Espinosa","René Arroyo","Vanessa Rosales","Bryan Molina"
            };

            // Simulación de ingreso (domingo - mayor afluencia)
            foreach (var nombre in asistentes)
            {
                domingo.IngresarPersona(new Persona(nombre));
            }

            // Mostrar reporte
            domingo.Reporte();

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}