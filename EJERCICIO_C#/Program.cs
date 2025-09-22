using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string tipo_facultad, tipo_carrera, tipo_colegio;
            int costo_ciclo, cant_credito;
            double prom_notas, descuento_pago, incremento_pago, pago_total, paga;

            Console.WriteLine("Ingrese el tipo de facultad: ");
            tipo_facultad = Console.ReadLine();
            Console.WriteLine("Ingrese tipo de carrera: ");
            tipo_carrera = Console.ReadLine();
            Console.WriteLine("Ingrese la cantidad de credito: ");
            cant_credito = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el promedio: ");
            prom_notas = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese tipo de colegio: ");
            tipo_colegio = Console.ReadLine();

            switch (tipo_facultad.ToLower())
            {
                case "medicina":

                    if (tipo_carrera == "medicina")
                    {
                        costo_ciclo = 22500;
                    }

                    else if (tipo_carrera == "enfermeria")
                    {
                        costo_ciclo = 15300;
                    }

                    else if (tipo_carrera == "psicologia")
                    {
                        costo_ciclo = 12000;
                    }
                    else
                    {
                        if (tipo_carrera == "nutricion")
                        {
                            costo_ciclo = 10000;
                        }
                    }

                    break;


                case "ingenieria":

                    if (tipo_carrera == "electronica")
                    {
                        costo_ciclo = 17000;
                    }

                    else if (tipo_carrera == "sistemas")
                    {
                        costo_ciclo = 17500;
                    }

                    else if (tipo_carrera == "industrial")
                    {
                        costo_ciclo = 17500;
                    }
                    else
                    {
                        if (tipo_carrera == "mecatronica")
                        {
                            costo_ciclo = 20300;
                        }
                    }

                    break;
                case "negocios":

                    if (tipo_carrera == "administracion")
                    {
                        costo_ciclo = 13500;
                    }

                    else if (tipo_carrera == "contabilidad")
                    {
                        costo_ciclo = 14000;
                    }

                    else
                    {
                        if (tipo_carrera == "marketing")
                        {
                            costo_ciclo = 16700;
                        }
                    }

                    break;

                case "educacion":

                    if (tipo_carrera == "inicial")
                    {
                        costo_ciclo = 17000;
                    }

                    else if (tipo_carrera == "primaria")
                    {
                        costo_ciclo = 17500;
                    }

                    else if (tipo_carrera == "secundaria")
                    {
                        costo_ciclo = 17500;
                    }
                    else
                    {
                        costo_ciclo = 0;
                    }

                    break;



            }

            

            if (cant_credito == 1 || cant_credito == 2 || cant_credito == 3 || cant_credito == 4 || cant_credito == 5 || cant_credito == 6 || cant_credito == 7 || cant_credito == 8 || cant_credito == 9 || cant_credito == 10 || cant_credito == 11 || cant_credito == 12)
            {
                paga = costo_ciclo * 0.75;
            }

            else if (cant_credito == 13 || cant_credito == 14 || cant_credito == 15 || cant_credito == 16 || cant_credito == 17 || cant_credito == 18 || cant_credito == 19 || cant_credito == 20 || cant_credito == 21 || cant_credito == 22 )
            {
                paga = costo_ciclo;
            }

            else if (cant_credito == 23 || cant_credito == 24 || cant_credito == 25 || cant_credito == 26 || cant_credito == 17 || cant_credito == 18 || cant_credito == 19 || cant_credito == 20 || cant_credito == 21 || cant_credito == 22)
            {
                paga = costo_ciclo * 0.15;
            }

            if (prom_notas >= 16)
            {
                paga_2 = costo_ciclo * 0.10;
            }

            else
            {
                if (prom_notas < 16)
                {
                    paga = 0;
                }
            }










        }
    }
}
