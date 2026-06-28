using SQLite;

namespace PM2Examen0042.Models
{
    public class Sitio
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descripcion { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string ImagenPath { get; set; } // ruta local de la foto
    }
}
