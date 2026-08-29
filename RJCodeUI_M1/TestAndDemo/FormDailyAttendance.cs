using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormDailyAttendance : RJForms.RJChildForm
    {
        private readonly ReportData reportData = new ReportData();
        private readonly MaintenanceData maintenanceData = new MaintenanceData();
        private bool isInitializing = true;
        private List<DailyAttendanceRecord> currentRecords = new List<DailyAttendanceRecord>();

        public FormDailyAttendance()
        {
            InitializeComponent();
        }

        private void FormDailyAttendance_Load(object sender, EventArgs e)
        {
            LoadDepartmentsCombo();
            cbStatus.SelectedIndex = 0;

            // Cargar con la fecha más reciente que tenga marcajes o hoy
            DateTime latest = reportData.GetLatestAvailableDate();
            dtpDate.Value = latest <= DateTime.Today ? latest : DateTime.Today;

            isInitializing = false;
            LoadAttendanceData();
        }

        private void LoadDepartmentsCombo()
        {
            try
            {
                var depts = maintenanceData.GetDepartments();
                cbDepartment.Items.Clear();
                cbDepartment.Items.Add("Todos los Departamentos");
                foreach (var d in depts)
                {
                    cbDepartment.Items.Add(d.Name);
                }
                cbDepartment.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading depts combo: " + ex.Message);
            }
        }

        private void LoadAttendanceData()
        {
            if (isInitializing) return;

            try
            {
                DateTime selectedDate = dtpDate.Value.Date;
                string search = txtSearch.Text?.Trim();
                string dept = cbDepartment.SelectedItem?.ToString();
                string status = cbStatus.SelectedItem?.ToString();

                currentRecords = reportData.GetDailyAttendance(selectedDate, search, dept, status);
                dgvDaily.DataSource = null;
                dgvDaily.DataSource = currentRecords;

                ConfigureGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar asistencias diarias: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvDaily.Columns.Count == 0) return;

            // 1. ID (ID DEL EMPLEADO)
            if (dgvDaily.Columns["EmployeeId"] != null)
            {
                dgvDaily.Columns["EmployeeId"].HeaderText = "ID";
                dgvDaily.Columns["EmployeeId"].DisplayIndex = 0;
                dgvDaily.Columns["EmployeeId"].Width = 45;
                dgvDaily.Columns["EmployeeId"].Visible = true;
            }

            // 2. NOMBRE COMPLETO
            if (dgvDaily.Columns["EmployeeName"] != null)
            {
                dgvDaily.Columns["EmployeeName"].HeaderText = "NOMBRE COMPLETO";
                dgvDaily.Columns["EmployeeName"].DisplayIndex = 1;
                dgvDaily.Columns["EmployeeName"].FillWeight = 160;
                dgvDaily.Columns["EmployeeName"].Visible = true;
            }

            // 3. DEPARTAMENTO
            if (dgvDaily.Columns["Department"] != null)
            {
                dgvDaily.Columns["Department"].HeaderText = "DEPARTAMENTO";
                dgvDaily.Columns["Department"].DisplayIndex = 2;
                dgvDaily.Columns["Department"].FillWeight = 120;
                dgvDaily.Columns["Department"].Visible = true;
            }

            // 4. ENTRADA
            if (dgvDaily.Columns["CheckInText"] != null)
            {
                dgvDaily.Columns["CheckInText"].HeaderText = "ENTRADA";
                dgvDaily.Columns["CheckInText"].DisplayIndex = 3;
                dgvDaily.Columns["CheckInText"].Width = 95;
                dgvDaily.Columns["CheckInText"].Visible = true;
            }

            // 5. SALIDA ALMUERZO
            if (dgvDaily.Columns["LunchOutText"] != null)
            {
                dgvDaily.Columns["LunchOutText"].HeaderText = "SAL. ALMUERZO";
                dgvDaily.Columns["LunchOutText"].DisplayIndex = 4;
                dgvDaily.Columns["LunchOutText"].Width = 100;
                dgvDaily.Columns["LunchOutText"].Visible = true;
            }

            // 6. REGRESO ALMUERZO
            if (dgvDaily.Columns["LunchInText"] != null)
            {
                dgvDaily.Columns["LunchInText"].HeaderText = "REG. ALMUERZO";
                dgvDaily.Columns["LunchInText"].DisplayIndex = 5;
                dgvDaily.Columns["LunchInText"].Width = 100;
                dgvDaily.Columns["LunchInText"].Visible = true;
            }

            // 7. SALIDA
            if (dgvDaily.Columns["CheckOutText"] != null)
            {
                dgvDaily.Columns["CheckOutText"].HeaderText = "SALIDA";
                dgvDaily.Columns["CheckOutText"].DisplayIndex = 6;
                dgvDaily.Columns["CheckOutText"].Width = 95;
                dgvDaily.Columns["CheckOutText"].Visible = true;
            }

            // 8. HORAS TRABAJADAS
            if (dgvDaily.Columns["WorkedHoursText"] != null)
            {
                dgvDaily.Columns["WorkedHoursText"].HeaderText = "HRS TRAB.";
                dgvDaily.Columns["WorkedHoursText"].DisplayIndex = 7;
                dgvDaily.Columns["WorkedHoursText"].Width = 80;
                dgvDaily.Columns["WorkedHoursText"].Visible = true;
            }

            // 9. ESTADO
            if (dgvDaily.Columns["Status"] != null)
            {
                dgvDaily.Columns["Status"].HeaderText = "ESTADO";
                dgvDaily.Columns["Status"].DisplayIndex = 8;
                dgvDaily.Columns["Status"].Width = 95;
                dgvDaily.Columns["Status"].Visible = true;
            }

            // Ocultar columnas internas y fecha
            if (dgvDaily.Columns["BiometricCode"] != null) dgvDaily.Columns["BiometricCode"].Visible = false;
            if (dgvDaily.Columns["DateText"] != null) dgvDaily.Columns["DateText"].Visible = false;
            if (dgvDaily.Columns["Date"] != null) dgvDaily.Columns["Date"].Visible = false;
            if (dgvDaily.Columns["CheckInTime"] != null) dgvDaily.Columns["CheckInTime"].Visible = false;
            if (dgvDaily.Columns["LunchOutTime"] != null) dgvDaily.Columns["LunchOutTime"].Visible = false;
            if (dgvDaily.Columns["LunchInTime"] != null) dgvDaily.Columns["LunchInTime"].Visible = false;
            if (dgvDaily.Columns["CheckOutTime"] != null) dgvDaily.Columns["CheckOutTime"].Visible = false;
            if (dgvDaily.Columns["TotalWorkedHours"] != null) dgvDaily.Columns["TotalWorkedHours"].Visible = false;
            if (dgvDaily.Columns["DeviceName"] != null) dgvDaily.Columns["DeviceName"].Visible = false;
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void cbDepartment_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAttendanceData();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (currentRecords == null || currentRecords.Count == 0)
            {
                MessageBox.Show("No hay registros para exportar en la fecha seleccionada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string dateStr = dtpDate.Value.ToString("yyyyMMdd");
                string fileName = $"Reporte_Asistencia_Diaria_{dateStr}_{DateTime.Now:HHmmss}.html";
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                GenerateHtmlReport(tempPath);

                System.Diagnostics.Process.Start(tempPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateHtmlReport(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='es'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine($"<title>Reporte de Asistencia Diaria - {dtpDate.Value:dd/MM/yyyy}</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 30px; background: #f4f6f9; color: #333; }");
            sb.AppendLine(".container { max-width: 1050px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 15px rgba(0,0,0,0.08); }");
            sb.AppendLine(".header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #5361D4; padding-bottom: 15px; margin-bottom: 20px; }");
            sb.AppendLine(".title h1 { color: #312A51; margin: 0 0 5px 0; font-size: 22px; }");
            sb.AppendLine(".title p { color: #7A77AA; margin: 0; font-size: 14px; }");
            sb.AppendLine(".kpi-container { display: flex; gap: 15px; margin-bottom: 25px; }");
            sb.AppendLine(".kpi-card { flex: 1; background: #f8f9fc; border: 1px solid #e1e6f0; border-radius: 8px; padding: 12px; text-align: center; }");
            sb.AppendLine(".kpi-card h3 { margin: 0; font-size: 20px; color: #312A51; }");
            sb.AppendLine(".kpi-card p { margin: 5px 0 0 0; font-size: 11px; color: #777; font-weight: bold; text-transform: uppercase; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 10px; font-size: 12.5px; }");
            sb.AppendLine("th { background: #5361D4; color: white; text-align: left; padding: 9px; font-weight: 600; font-size: 11.5px; }");
            sb.AppendLine("td { padding: 8px 9px; border-bottom: 1px solid #edf0f5; }");
            sb.AppendLine("tr:hover { background-color: #f9faff; }");
            sb.AppendLine(".badge { padding: 3px 8px; border-radius: 10px; font-size: 11px; font-weight: bold; display: inline-block; }");
            sb.AppendLine(".badge-ontime { background: #E8F8F0; color: #2E7D32; }");
            sb.AppendLine(".badge-late { background: #FFF4E5; color: #ED6C02; }");
            sb.AppendLine(".badge-incomplete { background: #FDE8E8; color: #D32F2F; }");
            sb.AppendLine(".badge-absent { background: #ECEFF1; color: #607D8B; }");
            sb.AppendLine(".btn-print { background: #5361D4; color: white; border: none; padding: 8px 16px; border-radius: 5px; font-size: 13px; font-weight: bold; cursor: pointer; float: right; margin-bottom: 15px; }");
            sb.AppendLine(".btn-print:hover { background: #404db5; }");
            sb.AppendLine("@media print { body { background: white; margin: 0; } .container { box-shadow: none; padding: 0; max-width: 100%; } .btn-print { display: none; } }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");

            sb.AppendLine("<button class='btn-print' onclick='window.print()'>🖨️ Imprimir Reporte</button>");
            sb.AppendLine("<div style='clear:both;'></div>");

            // Header
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<div class='title'>");
            sb.AppendLine("<h1>Sistema de Asistencias y Relojes Biométricos</h1>");
            sb.AppendLine($"<p>Reporte de Asistencia Diaria — <strong>{dtpDate.Value:dddd, dd 'de' MMMM 'de' yyyy}</strong></p>");
            sb.AppendLine("</div>");
            sb.AppendLine($"<div style='text-align:right; font-size:12px; color:#777;'>Generado:<br/><strong>{DateTime.Now:dd/MM/yyyy HH:mm}</strong></div>");
            sb.AppendLine("</div>");

            // KPIs
            int total = currentRecords.Count;
            int onTime = currentRecords.Count(r => r.Status == "A Tiempo");
            int late = currentRecords.Count(r => r.Status == "Retardo");
            int incomplete = currentRecords.Count(r => r.Status == "Incompleto");
            int absent = currentRecords.Count(r => r.Status == "Ausente");

            sb.AppendLine("<div class='kpi-container'>");
            sb.AppendLine($"<div class='kpi-card'><h3>{total}</h3><p>Total Personal</p></div>");
            sb.AppendLine($"<div class='kpi-card'><h3 style='color:#2E7D32;'>{onTime}</h3><p>A Tiempo</p></div>");
            sb.AppendLine($"<div class='kpi-card'><h3 style='color:#ED6C02;'>{late}</h3><p>Retardos</p></div>");
            sb.AppendLine($"<div class='kpi-card'><h3 style='color:#D32F2F;'>{incomplete}</h3><p>Incompletos</p></div>");
            sb.AppendLine($"<div class='kpi-card'><h3 style='color:#607D8B;'>{absent}</h3><p>Ausentes</p></div>");
            sb.AppendLine("</div>");

            // Table
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr>");
            sb.AppendLine("<th>ID</th><th>Nombre Completo</th><th>Departamento</th><th>Entrada</th><th>Sal. Almuerzo</th><th>Reg. Almuerzo</th><th>Salida</th><th>Horas</th><th>Estado</th>");
            sb.AppendLine("</tr></thead>");
            sb.AppendLine("<tbody>");

            foreach (var r in currentRecords)
            {
                string badgeClass = "badge-absent";
                if (r.Status == "A Tiempo") badgeClass = "badge-ontime";
                else if (r.Status == "Retardo") badgeClass = "badge-late";
                else if (r.Status == "Incompleto") badgeClass = "badge-incomplete";

                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r.EmployeeId}</td>");
                sb.AppendLine($"<td><strong>{r.EmployeeName}</strong></td>");
                sb.AppendLine($"<td>{r.Department}</td>");
                sb.AppendLine($"<td>{r.CheckInText}</td>");
                sb.AppendLine($"<td>{r.LunchOutText}</td>");
                sb.AppendLine($"<td>{r.LunchInText}</td>");
                sb.AppendLine($"<td>{r.CheckOutText}</td>");
                sb.AppendLine($"<td>{r.WorkedHoursText}</td>");
                sb.AppendLine($"<td><span class='badge {badgeClass}'>{r.Status}</span></td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine($"<p style='margin-top:25px; font-size:11px; color:#888; text-align:right;'>Sistema de Control de Asistencias | {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body></html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
