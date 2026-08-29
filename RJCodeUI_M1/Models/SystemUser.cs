using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un usuario con acceso al sistema.
    /// </summary>
    public class SystemUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime? LastAccess { get; set; }
        public bool IsActive { get; set; }

        public string ActiveText => IsActive ? "Activo" : "Inactivo";
        public string LastAccessText => LastAccess.HasValue ? LastAccess.Value.ToString("dd/MM/yyyy HH:mm") : "Sin ingresos";

        public SystemUser()
        {
            RoleId = 1;
            RoleName = "Administrador";
            IsActive = true;
        }
    }
}
