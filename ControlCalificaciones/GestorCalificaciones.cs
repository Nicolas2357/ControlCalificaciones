using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlCalificaciones
{
    public class GestorCalificaciones
    {
        private string[] nombres;
        private double[] calificaciones;

        public GestorCalificaciones(string[] nombres, double[] calificaciones)
        {
            this.nombres = nombres;
            this.calificaciones = calificaciones;
        }

        // Elemento principal: Longitud del arreglo
        public int ObtenerLongitud()
        {
            return calificaciones.Length;
        }

        // Elemento principal: Suma de todos los elementos
        public double ObtenerSuma()
        {
            double suma = 0;
            for (int i = 0; i < calificaciones.Length; i++)
            {
                suma += calificaciones[i];
            }
            return suma;
        }

        // Elemento principal: Promedio
        public double ObtenerPromedio()
        {
            if (calificaciones.Length == 0) return 0;
            return ObtenerSuma() / calificaciones.Length;
        }

        // Elemento principal: Valor maximo (y el indice donde se encuentra)
        public double ObtenerMaximo(out int indice)
        {
            double max = calificaciones[0];
            indice = 0;
            for (int i = 1; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] > max)
                {
                    max = calificaciones[i];
                    indice = i;
                }
            }
            return max;
        }

        // Elemento principal: Valor minimo (y el indice donde se encuentra)
        public double ObtenerMinimo(out int indice)
        {
            double min = calificaciones[0];
            indice = 0;
            for (int i = 1; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] < min)
                {
                    min = calificaciones[i];
                    indice = i;
                }
            }
            return min;
        }

        // Elemento principal: Recorrido del arreglo (indice + valor)
        public string GenerarReporteRecorrido()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < calificaciones.Length; i++)
            {
                sb.AppendLine($"Indice [{i}] -> {nombres[i]}: {calificaciones[i]}");
            }
            return sb.ToString();
        }

        // Reporte completo con todos los elementos principales
        public string GenerarReporteCompleto()
        {
            int indiceMax, indiceMin;
            double max = ObtenerMaximo(out indiceMax);
            double min = ObtenerMinimo(out indiceMin);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ELEMENTOS PRINCIPALES DEL ARREGLO ===");
            sb.AppendLine($"Longitud del arreglo: {ObtenerLongitud()}");
            sb.AppendLine();
            sb.AppendLine("=== RECORRIDO ===");
            sb.Append(GenerarReporteRecorrido());
            sb.AppendLine();
            sb.AppendLine($"Suma total: {ObtenerSuma()}");
            sb.AppendLine($"Promedio: {ObtenerPromedio():F2}");
            sb.AppendLine($"Valor maximo: {max} (alumno: {nombres[indiceMax]}, indice [{indiceMax}])");
            sb.AppendLine($"Valor minimo: {min} (alumno: {nombres[indiceMin]}, indice [{indiceMin}])");

            return sb.ToString();
        }
    }
}