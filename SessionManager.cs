using LaboratorioAM.Data;
using LaboratorioAM.DTO;
using LaboratorioAM.Modelos;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM
{
    /// <summary>
    /// Clase para inicio de sesion
    /// </summary>
    public sealed class SessionManager
    {
        private static SessionManager _instance = null;
        private static readonly object _lock = new object();
        private RepositorioUsuarios _repUsr;


        /// <summary>
        /// Revisar si se inicio sesion
        /// </summary>
        public bool IsLoggedIn { get; private set; }

        /// <summary>
        /// Valida si el usuario logueado es admin o no
        /// </summary>
        public bool Admin { get; private set; }

        /// <summary>
        /// Nombre de usuario
        /// </summary>
        public string NombreUsuario { get; private set; }

        /// <summary>
        /// Id de usuario
        /// </summary>
        public int IdUsuario { get; private set; }

        /// <summary>
        /// Fecha y hora de inicio de sesion
        /// </summary>
        public DateTime LoginTime { get; private set; }

        /// <summary>
        /// Hora de inicio de sesion
        /// </summary>
        public DateTime SessionStartTime { get; private set; }

        /// <summary>
        /// Variable 1
        /// </summary>
        public int V1 { get; private set; }

        /// <summary>
        /// Variable 2
        /// </summary>
        public int V2 { get; private set; }

        /// <summary>
        /// Variable 2
        /// </summary>
        public int V3 { get; private set; }

        private SessionManager()
        {
            //Inicializar variables con valores por defecto
            InicializarVariables();
        }

        /// <summary>
        /// Generacion de la instancia
        /// </summary>
        public static SessionManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new SessionManager();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Inicio de sesion
        /// </summary>
        /// <param name="UserName">Nombre de usuario</param>
        /// <param name="isAdmin">Valor para determinar si el usuario es admin</param>
        public async Task LogInAsync(string UserName, string sPassword, bool isAdmin = false)
        {
             _repUsr = new RepositorioUsuarios();

            //Realizamos la consulta a la coleccion de usuarios
            dto_Usuarios dto_Usr = await _repUsr.InicioSesion(UserName, sPassword);

            if (dto_Usr.Nombre == "Error")
            {
                NombreUsuario = "Error";
                return;
            }
            else if (dto_Usr.Nombre == "Usuario no encontrado")
            {
                NombreUsuario = "UsrNotFound";
                return;
            }

            NombreUsuario = UserName;
            Admin = dto_Usr.UsrAdmin;
            IsLoggedIn = true;
            LoginTime = DateTime.Now;
            SessionStartTime = DateTime.Now;

            //Reiniciar varaibles con valor por default
            InicializarVariables();
        }

        /// <summary>
        /// Metodo de prueba para acceso rapido
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="sPassword"></param>
        /// <param name="isAdmin"></param>
        /// <returns></returns>
        public async Task LogInAsyncEsp(string UserName, string sPassword, bool isAdmin = false)
        {

            NombreUsuario = UserName;
            Admin = isAdmin;
            IsLoggedIn = true;
            LoginTime = DateTime.Now;
            SessionStartTime = DateTime.Now;

            //Reiniciar varaibles con valor por default
            InicializarVariables();
        }

        /// <summary>
        /// Cierre de sesion
        /// </summary>
        public void LogOut()
        {
            NombreUsuario = null;
            Admin = false;
            IsLoggedIn = false;
            LoginTime = DateTime.MinValue;
            SessionStartTime = DateTime.MinValue;

            //Reiniciar varaibles con valor por default
            InicializarVariables();
        }

        #region Generacion de variables generales para uso posterior

        private void InicializarVariables()
        {
            V1 = 1;
            V2 = 2;
            V3 = 3;
        }

        // Métodos adicionales para modificar las variables si es necesario
        public void UpdateV1(int newValue)
        {
            if (IsLoggedIn)
                V1 = newValue;
        }

        public void UpdateV2(int newValue)
        {
            if (IsLoggedIn)
                V2 = newValue;
        }

        public void UpdateV3(int newValue)
        {
            if (IsLoggedIn)
                V3 = newValue;
        }

        public void ResetVariablesToDefault()
        {
            if (IsLoggedIn)
                InicializarVariables();
        }

        #endregion

        /// <summary>
        /// Validar los permisos
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        public bool HasPermission(string permission)
        {
            if (!IsLoggedIn) return false;

            // Aquí puedes implementar lógica más compleja de permisos
            switch (permission.ToLower())
            {
                case "admin":
                    return Admin;
                case "user":
                    return IsLoggedIn;
                default:
                    return false;
            }
        }
    }

    /// <summary>
    /// Controlador de navegacion
    /// </summary>
    public static class NavigationController
    {
        private static Form FormularioActual;

        /// <summary>
        /// Navegar entre formularios
        /// </summary>
        /// <param name="IrFormulario">Formulario al cual se quiere acceder</param>
        public static void NavigateTo(Form IrFormulario)
        {
            if (FormularioActual != null)
            {
                FormularioActual.Hide();
            }

            FormularioActual = IrFormulario;
            FormularioActual.Show();
        }

        public static void CerrarAplicacion()
        {
            Application.Exit();
        }
    }

    /// <summary>
    /// Conexion a la base de datos
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(string? connectionString, string dbName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(dbName);
        }

        public IMongoCollection<T> GetCollection<T>(string name)
            => _database.GetCollection<T>(name);
    }

}
