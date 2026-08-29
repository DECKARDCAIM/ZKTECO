using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un usuario registrado en los dispositivos biométricos.
    /// </summary>
    public class BiometricUser
    {
        public int Id { get; set; }
        public string BiometricPin { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public string Privilege { get; set; }
        public string DocumentNumber { get; set; }
        public bool IsEnabled { get; set; }

        public string ActiveText => IsEnabled ? "Habilitado" : "Deshabilitado";

        public BiometricUser()
        {
            Privilege = "Usuario Normal";
            IsEnabled = true;
        }
    }
}
