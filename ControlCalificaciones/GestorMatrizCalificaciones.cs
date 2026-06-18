using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlCalificaciones
{
    public class GestorMatrizCalificaciones
    {
        private string[] nombresAlumnos;
        private string[] nombresMaterias;
        private double[,,] calificaciones; // [alumno, materia, parcial]
        private const int PARCIALES = 3;

        public GestorMatrizCalificaciones(string[] nombresAlumnos, string[] nombresMaterias)
        {
            this.nombresAlumnos = nombresAlumnos;
            this.nombresMaterias = nombresMaterias;
            this.calificaciones = new double[nombresAlumnos.Length, nombresMaterias.Length, PARCIALES];
        }

        public void AsignarCalificacion(int alumno, int materia, int parcial, double valor)
        {
            calificaciones[alumno, materia, parcial] = valor;
        }

        public int ObtenerNumParciales()
        {
            return PARCIALES;
        }

        public double PromedioAlumnoMateria(int alumno, int materia)
        {
            double suma = 0;
            for (int p = 0; p < PARCIALES; p++)
            {
                suma += calificaciones[alumno, materia, p];
            }
            return suma / PARCIALES;
        }

        public double PromedioGeneralAlumno(int alumno)
        {
            double suma = 0;
            int contador = 0;
            for (int m = 0; m < nombresMaterias.Length; m++)
            {
                for (int p = 0; p < PARCIALES; p++)
                {
                    suma += calificaciones[alumno, m, p];
                    contador++;
                }
            }
            return suma / contador;
        }

        public double PromedioMateria(int materia)
        {
            double suma = 0;
            int contador = 0;
            for (int a = 0; a < nombresAlumnos.Length; a++)
            {
                for (int p = 0; p < PARCIALES; p++)
                {
                    suma += calificaciones[a, materia, p];
                    contador++;
                }
            }
            return suma / contador;
        }

        public double PromedioParcial(int parcial)
        {
            double suma = 0;
            int contador = 0;
            for (int a = 0; a < nombresAlumnos.Length; a++)
            {
                for (int m = 0; m < nombresMaterias.Length; m++)
                {
                    suma += calificaciones[a, m, parcial];
                    contador++;
                }
            }
            return suma / contador;
        }

        public double ObtenerMaximoPromedioAlumno(out int indiceAlumno)
        {
            double max = PromedioGeneralAlumno(0);
            indiceAlumno = 0;
            for (int a = 1; a < nombresAlumnos.Length; a++)
            {
                double prom = PromedioGeneralAlumno(a);
                if (prom > max)
                {
                    max = prom;
                    indiceAlumno = a;
                }
            }
            return max;
        }

        public double ObtenerMinimoPromedioAlumno(out int indiceAlumno)
        {
            double min = PromedioGeneralAlumno(0);
            indiceAlumno = 0;
            for (int a = 1; a < nombresAlumnos.Length; a++)
            {
                double prom = PromedioGeneralAlumno(a);
                if (prom < min)
                {
                    min = prom;
                    indiceAlumno = a;
                }
            }
            return min;
        }

        public string GenerarReporteCompleto()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== DETALLE POR ALUMNO Y MATERIA ===");
            for (int a = 0; a < nombresAlumnos.Length; a++)
            {
                sb.AppendLine($"\nAlumno: {nombresAlumnos[a]}");
                for (int m = 0; m < nombresMaterias.Length; m++)
                {
                    sb.Append($"  {nombresMaterias[m]}: ");
                    for (int p = 0; p < PARCIALES; p++)
                    {
                        sb.Append($"P{p + 1}={calificaciones[a, m, p]:F1}  ");
                    }
                    sb.AppendLine($"-> Promedio materia: {PromedioAlumnoMateria(a, m):F2}");
                }
                sb.AppendLine($"  PROMEDIO GENERAL DEL ALUMNO: {PromedioGeneralAlumno(a):F2}");
            }

            sb.AppendLine("\n=== PROMEDIO DEL GRUPO POR MATERIA ===");
            for (int m = 0; m < nombresMaterias.Length; m++)
            {
                sb.AppendLine($"  {nombresMaterias[m]}: {PromedioMateria(m):F2}");
            }

            sb.AppendLine("\n=== PROMEDIO DEL GRUPO POR PARCIAL ===");
            for (int p = 0; p < PARCIALES; p++)
            {
                sb.AppendLine($"  Parcial {p + 1}: {PromedioParcial(p):F2}");
            }

            int indiceMax, indiceMin;
            double max = ObtenerMaximoPromedioAlumno(out indiceMax);
            double min = ObtenerMinimoPromedioAlumno(out indiceMin);

            sb.AppendLine("\n=== DESTACADOS ===");
            sb.AppendLine($"  Mejor promedio: {nombresAlumnos[indiceMax]} ({max:F2})");
            sb.AppendLine($"  Menor promedio: {nombresAlumnos[indiceMin]} ({min:F2})");

            return sb.ToString();
        }
    }
}
