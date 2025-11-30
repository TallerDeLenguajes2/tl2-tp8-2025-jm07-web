using System.Security.Cryptography.X509Certificates;
using tl2_tp8_2025_jm07_web.Models; 

namespace tl2_tp8_2025_jm07_web.Interfaces;

public interface IUserRepository
{
    // Retorna el objeto Usuario si las credenciales son válidas, sino null
    Usuario GetUsuario(string nombreDeUsuario,string contrasenia);
}