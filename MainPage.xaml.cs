
using Gestion_empleados.Modelo;
using Gestion_empleados.Servicios;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Controls.Platform;
using System.Threading.Tasks;

namespace Gestion_empleados
{
    public partial class MainPage : ContentPage
    {
        private List<string> listaCampos;
        private List<Entry> listaEntradas;

        private List<Empleado> listaEmpleados;
        private List<Departamento> listaDepartamentos;
        private List<string> listaLocalizaciones;


        public MainPage()
        {
            InitializeComponent();

            Inicializar();
            Listeners();
        }

        private async void OnClickedBuscar(object sender, EventArgs e)
        {
            //seleccion de la coleccion de atributos
            var seleccion = cvOpcionesBusqueda.SelectedItem;
            if (seleccion != null) cvAtributosEmpleados.ItemsSource = getFiltradoBuscador(seleccion);
            else
            {
                await DisplayAlert("NO SELECCIONADO", "Debe seleccionar el método de busqueda", "volver");
            }

        }


        private async void OnClickedGuardar(object sender, EventArgs e)
        {
            if (cvDepartamentos.SelectedItem != null)
            {
                //el idDpto depende de la seleccion del CollectionView de departamentos, porque se esta creando de 0

                var dpto = cvDepartamentos.SelectedItem as Departamento;

                if (dpto != null)
                {
                    var idDpto = dpto.id;
                    Empleado empleadoNuevo = await GetEmpleadoDeEntry(idDpto);

                    if (empleadoNuevo != null)
                    {
                        int id = await DAOService.CreateEmpleado(empleadoNuevo);
                        await DisplayAlert("CREADO", $"Empleado {id} creado", "vovler");
                        await ActualizarListaDesdeBD();
                        LimpiarCampos();
                    }
                    else await DisplayAlert("INCOMPLETO", "Debe rellenar todos los campos", "vovler");
                }
            }
            else await DisplayAlert("NO SELECCIONADO", "Debe seleccionar un departamento antes de poder crear un empleado", "vovler");

        }

        private async void OnClickedActualizar(object sender, EventArgs e)
        {
            if (cvAtributosEmpleados.SelectedItem != null && cvDepartamentos.SelectedItem != null)
            {
                var empSeleccinado = cvAtributosEmpleados.SelectedItem as Empleado;

                //la comprobacion de si los campos estan completos se hace en GetEmpleadoEntry()            
                Empleado emp = await GetEmpleadoDeEntry(empSeleccinado.idDepartamento);
                emp.id = empSeleccinado.id;

                if (emp != null)
                {
                    DAOService.ActualizarEmpleado(emp);
                    await ActualizarListaDesdeBD();
                    LimpiarCampos();
                    await DisplayAlert("ACTUALIZADO", $"Empleado {emp.id} actualizado", "vovler");
                }
                else await DisplayAlert("INCOMPLETO", "Debe rellenar todos los campos", "vovler");
            }
            else await DisplayAlert("NO SELECCIONADO", "Debe seleccionar un empleado y un departamento para poder modificarlo", "vovler");
        }

        private async void OnClickedBorrar(object sender, EventArgs e)
        {
            if (cvAtributosEmpleados.SelectedItem != null)
            {
                Empleado empleadoSeleccionado = cvAtributosEmpleados.SelectedItem as Empleado;

                int id = Convert.ToInt32(await DAOService.EliminarEmpleado(empleadoSeleccionado.id));
                await DisplayAlert("ELIMIINADO", $"Empleado {id} eliminado", "vovler");
                await ActualizarListaDesdeBD();
                LimpiarCampos();
            }
            else await DisplayAlert("NO SELECCIONADO", "Debe seleccionar un empleado para poder eliminarlo", "vovler");

        }

        private void onClickedLimpiar(object sender, EventArgs e)
        {
            LimpiarCampos();

        }


        //LISTENERS
        private void Listeners()
        {
            cvDepartamentos.SelectionChanged += (sender, e) =>
            {
                //obtiene el departamento actual 
                //devuelve una lista, por eso usar FirsOrDefault
                var dep = e.CurrentSelection.FirstOrDefault() as Departamento;

                if (dep != null)
                {
                    //obtiene, de la lista de ciudades, la que coincida con la localizacion del departamento actual
                    var ciudad = listaLocalizaciones.FirstOrDefault(l => l == dep.localizacion);

                    if (ciudad != null)
                    {
                        //asigna la ciduad de la lista
                        cvLocalizaciones.SelectedItem = ciudad;
                        //hace scroll si no es visible
                        cvLocalizaciones.ScrollTo(ciudad, animate: true);
                    }

                    //obtiene los empleados del departamento seleccionado
                    var listaTempEmpleados = listaEmpleados.Where(em => em.idDepartamento == dep.id);

                    if (listaTempEmpleados != null) cvAtributosEmpleados.ItemsSource = listaTempEmpleados;
                }
            };
        }
        private void Empleado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var empleado = e.CurrentSelection.FirstOrDefault() as Empleado;

            if (empleado != null) RellenarEntrysEmpleado(empleado);

        }


        //METODOS RELACIONADOS CON ENTRY
        //el id se define despues para asi poder usar el metodo para crear (sin id) y actualizar  (con id)
        private async Task<Empleado> GetEmpleadoDeEntry(int idDep)
        {
            try
            {
                //si todos los campos estan completos se devuevle el empleado
                if (ComprobarEntrysCompletos())
                {
                    return new Empleado
                    {
                        apellido = listaEntradas[0].Text.ToUpper(),
                        oficio = listaEntradas[1].Text.ToUpper(),
                        salario = Convert.ToDecimal(listaEntradas[2].Text),
                        comision = Convert.ToDouble(listaEntradas[3].Text),
                        fechaAlta = DateOnly.FromDateTime(dpFechaAlta.Date),
                        idDepartamento = idDep
                    };
                }
                else return null;
            }
            catch (Exception ex)
            {
                await DisplayAlert("ERROR", "El tipo de dato de alguno de los campos es incorrecto", "volver");
                return null;
            }
        }
        private bool ComprobarEntrysCompletos()
        {
            var esCorrecto = true;
            foreach (var entrada in listaEntradas)
            {
                if (string.IsNullOrEmpty(entrada.Text)) esCorrecto = false;
            }
            return esCorrecto;
        }
        private void RellenarEntrysEmpleado(Empleado e)
        {
            listaEntradas[0].Text = e.apellido.ToString();
            listaEntradas[1].Text = e.oficio.ToString();
            listaEntradas[2].Text = e.salario.ToString();
            listaEntradas[3].Text = e.comision.ToString();
            dpFechaAlta.Date = e.fechaAlta.ToDateTime(TimeOnly.MinValue);

        }


        //METODOS DE LIMPIEZA Y FILTRADO
        //filtra los empleados segun la opcion seleccionada del ListView de los atributos del empleado
        private List<Empleado> getFiltradoBuscador(object seleccion)
        {
            //texto del buscador
            string textoBuscador = etBuscador.Text?.Trim().ToUpper() ?? "";

            if (string.IsNullOrWhiteSpace(textoBuscador)) return listaEmpleados;

            //Filtramos comparando todo en Mayúsculas e ignorando tildes para que encuentre siempre los datos
            return seleccion.ToString() switch
            {
                "APELLIDO" => listaEmpleados.Where(e => e.apellido.ToUpper()
                .Contains(textoBuscador, StringComparison.InvariantCultureIgnoreCase)).ToList(),
                "OFICIO" => listaEmpleados.Where(e => e.oficio.ToUpper()
                .Contains(textoBuscador, StringComparison.InvariantCultureIgnoreCase)).ToList(),
                "SALARIO" => listaEmpleados.Where(e => e.salario.ToString().Contains(textoBuscador)).ToList(),
                "COMISION" => listaEmpleados.Where(e => e.comision.ToString().Contains(textoBuscador)).ToList(),
                "FECHA ALTA" => listaEmpleados.Where(e => e.fechaAlta.ToString().Contains(textoBuscador)).ToList(),
                _ => listaEmpleados

            };
        }
        private void LimpiarCampos()
        {
            foreach (var entrada in listaEntradas)
            {
                entrada.Text = string.Empty;

            }
            dpFechaAlta.Date = DateTime.Now;

            //elimina seleccion de listas
            cvDepartamentos.SelectedItem = null;
            cvLocalizaciones.SelectedItem = null;
            cvAtributosEmpleados.SelectedItem = null;
            cvOpcionesBusqueda.SelectedItem = null;
            etBuscador.Text = string.Empty;

            //asigna las listas por defecto
            cvDepartamentos.ItemsSource = listaDepartamentos;
            cvAtributosEmpleados.ItemsSource = listaEmpleados;

        }


        //METODOS QUE ACCEDEN A BD
        //metodo que se encarga de iniciar los datos de la BD 
        private async Task ActualizarListaDesdeBD()
        {
            //limpiamos la lista por si acaso
            listaEmpleados = new List<Empleado>();
            listaEmpleados = await DAOService.GetAllEmpleados();
        }
        private async Task IniciarDatosDeBD()
        {

            await ObtenerDatosDAO();

            //VERIFICA QUE LAS LISTAS ESTEN CARGADAS 

            // Asignar también la lista de empleados aquí
            if (listaEmpleados.Count > 0) cvAtributosEmpleados.ItemsSource = listaEmpleados;

            if (listaDepartamentos.Count > 0)
            {
                //obtener las localizaciones de lso departamentos pasa asi evitar reptidos y tener la lista de strings
                listaLocalizaciones = listaDepartamentos.Select(d => d.localizacion).Distinct().ToList();

                cvLocalizaciones.ItemsSource = listaLocalizaciones;
                cvDepartamentos.ItemsSource = listaDepartamentos;
            }
        }
        private async Task ObtenerDatosDAO()
        {
            //obtiene los datos del DAO 
            listaDepartamentos = await DAOService.GetAllDepartamentos();
            listaEmpleados = await DAOService.GetAllEmpleados();

        }


        //METODOS INICIALES
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            LimpiarCampos();

            //asegura que siempre este actualizado el contenido de las listas visuales
            await IniciarDatosDeBD();
        }
        private void Inicializar()
        {
            //lista de opciones de busqueda, es algo fijo por lo que puedo cargarlo directamente  
            listaCampos = new List<string> { "APELLIDO", "OFICIO", "SALARIO", "FECHA ALTA", "COMISION" };
            cvOpcionesBusqueda.ItemsSource = listaCampos;

            //lista de entrys
            listaEntradas = new List<Entry> { etApellidos, etOficio, etSalario, etComisiones };

            //listas que recibiran los datos del DAO
            listaEmpleados = new List<Empleado>();
            listaDepartamentos = new List<Departamento>();
            listaLocalizaciones = new List<string>();
        }

    }
}