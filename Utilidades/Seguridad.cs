using System.Security.Cryptography;
using System.Text;

namespace KJC_ProFitManager.Utilidades
{
    public static class Seguridad
    {
        /// <summary>
        /// Genera el hash SHA256 de una cadena de texto (contraseña).
        /// </summary>
        /// <param name="password">La contraseña a cifrar.</param>
        /// <returns>El hash SHA256 en formato string (hexadecimal).</returns>
        public static string SHA256Hash(string password)
        {
            // El método es estático para ser llamado sin instanciar la clase.
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convierte la contraseña a bytes y calcula el hash
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convierte el array de bytes a una cadena hexadecimal
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2")); // "x2" para formato hexadecimal de dos dígitos

                return sb.ToString();
            }
        }
    }
}