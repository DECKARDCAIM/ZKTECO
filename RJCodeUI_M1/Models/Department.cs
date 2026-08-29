using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un departamento o área de la institución.
    /// </summary>
    public class Department
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? ParentId { get; set; }
        public string ParentName { get; set; }
        public int TotalEmployees { get; set; }
        public bool IsActive { get; set; }

        public string ActiveText => IsActive ? "Activo" : "Inactivo";

        public Department()
        {
            IsActive = true;
        }
    }
}
