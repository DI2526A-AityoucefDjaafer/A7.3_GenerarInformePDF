using AitYouefDjaafer.Models;
using AitYouefDjaafer.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AitYouefDjaafer.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Libro> _listaLibros;
        [ObservableProperty]
        private ReporteServicio _reportService;

        public MainWindowVM()
        {
            // Inicializa el servicio de reporte
            ReportService = new ReporteServicio();

            // Únicamente crea la base de datos si no existe antes en "./BBDD/biblioteca.db",
            // siendo la ruta de origen donde está el ejecutable de la aplicación.
            // Se crea la BBDD en el servicio "DatosRepository".
            DatosRepository.CrearBBDD();

            ListaLibros = DatosRepository.ObtenerTodosLosLibros();
        }

        // Comando "ActualizarCommand" generado automáticamente.
        [RelayCommand]
        private void Actualizar()
        {
            // Actualiza la BBDD con la lista actual de libros.
            // y actualiza la lista de libros.
            ListaLibros = DatosRepository.ActualizarBBDD(ListaLibros);
        }

        // Comando "EliminarCommand" generado automáticamente.
        [RelayCommand]
        private void Eliminar()
        {
            // Elimina los libros marcados como "Baja" de la BBDD.
            // y actualiza la lista de libros.
            ListaLibros = DatosRepository.EliminarLibros(ListaLibros);
        }

        [RelayCommand]
        private void GenerarPDF()
        {
            ReportService.GenerateInvoice(ListaLibros);
        }
    }
}
