using Gestion_empleados.Servicios;

namespace Gestion_empleados
{
    public partial class App : Application
    {
        private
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
            /*  if (File.Exists(DAOService.rutaBD))
              {
                  await DAOService.EliminarTablas();
              }
            */

            //creacion e insercion de datos desde el DAO
            await DAOService.CrearTablas();
            await DAOService.InsertarDatosBase();
        }
    }
}