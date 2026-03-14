using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetadatosImagen
{
    // Clase para representar los metadatos de una imagen
    public class ImagenMeta
    {
        // Propiedades de la imagen
        public string Nombre { get; set; }   
        public string Formato { get; set; }  
        public string Tamano { get; set; }   

        // Constructor para inicializar los metadatos de la imagen
        public ImagenMeta(string nombre, string formato, string tamano)
        {
            Nombre = nombre;      
            Formato = formato;    
            Tamano = tamano;      
        }
    }
}