using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AitYouefDjaafer.Models
{
    public partial class Libro : ObservableObject
    {
        // Propiedad para controlar si damos de baja un libro.
        // Esta propiedad no está en la tabla "libros" de la BBDD.
        [ObservableProperty]
        private bool _baja;

        // Propiedad "Id" del libro.
        [ObservableProperty]
        private int _id;

        // Propiedad "Título" del libro.
        [ObservableProperty]
        private string _titulo;

        // Propiedad "Autor" del libro.
        [ObservableProperty]
        private string _autor;

        // Inicializa las propiedades del libro que van en mayúsculas; no se inicializan los campos privados.
        public Libro()
        {
            Baja = false;
            Id = 0;
            Titulo = string.Empty;
            Autor = string.Empty;
        }
    }
}
