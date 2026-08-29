using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un empleado / colaborador del sistema.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string BiometricCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string DocumentNumber { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public DateTime? Birthdate { get; set; }
        public DateTime? HireDate { get; set; }
        public bool IsEnabled { get; set; }
        public long TotalPunches { get; set; }

        public string ActiveText => IsEnabled ? "Activo" : "Inactivo";

        public Employee()
        {
            IsEnabled = true;
        }
    }
}
