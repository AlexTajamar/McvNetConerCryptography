using McvNetConerCryptography.Data;
using McvNetConerCryptography.Helpers;
using McvNetConerCryptography.Models;
using Microsoft.EntityFrameworkCore;

namespace McvNetConerCryptography.Repositories
{
    public class RepositoryUsuarios
    {
        private readonly UsuariosContext _context;

        public RepositoryUsuarios(UsuariosContext context)
        {
            _context = context;
        }

        private async Task<int> GetMaxIdUsuario()
        {
            int id = 0;
            if (_context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this._context.Usuarios.MaxAsync(x => x.IdUsuario) + 1;
            }
        }


        public async Task RegisterUserAsync(string nombre, string email, string imagen, string password)
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUsuario();
            user.Nombre = nombre;
            user.Imagen = "a";
            user.Email = email;
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this._context.Usuarios.AddAsync(user);
            await this._context.SaveChangesAsync();
        }

        //NECESITAMOS UN METODO PARA VALIDAR EL USUARIO
        //MEDIANTE SU LOGIN Y SU CONTRASEÑA
        //PARA LA VALIDACION DE USUARIOS DEBEMOS HACERLO 
        //MEDIANTE CAMPPOS UNCIOS COMO EL EMAIL, YA QUE EL NOMBRE DE USUARIO PUEDE REPETIRSE
        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            var consulta = from datos in this._context.Usuarios
                           where datos.Email == email 
                           select datos;
            Usuario user = await consulta.FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            else
            {
                string salt = user.Salt;
                //CIFRAMOS EL PASSWORD CON SU SALT A NIVEL DE BYTE
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //NECESITAMOS RECUPERAR LOS BYTES DEL PASSWORD DE LA BASE DE DATOS PARA COMPARARLOS CON LOS BYTES DEL PASSWORD CIFRADO
                byte[] passBytes = user.Password;
               bool response = HelperTools.CompareArrys(temp, passBytes);
                if (response)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
                        