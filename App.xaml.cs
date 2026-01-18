using Gestion_empleados.Servicios;

namespace Gestion_empleados
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        //SOLO SE CREAN 1 VEZ
        private async Task IniciarBBDD()
        {
            //creacion e insercion de datos desde el DAO
            await DAOGestion.CrearTablas();
            await DAOGestion.InsertarDatosBase();
        }
    }
}