using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un rol o perfil de acceso en el sistema.
    /// </summary>
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int TotalUsers { get; set; }
        public bool IsActive { get; set; }

        public string ActiveText => IsActive ? "Activo" : "Inactivo";

        public Role()
        {
            IsActive = true;
        }
    }
}
