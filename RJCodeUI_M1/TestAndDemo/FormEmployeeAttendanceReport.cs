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
    public partial class FormEmployeeAttendanceReport : RJForms.RJChildForm
    {
        private readonly EmployeeData employeeData = new EmployeeData();
        private readonly MaintenanceData maintenanceData = new MaintenanceData();
        private readonly ReportData reportData = new ReportData();
        private bool isInitializing = true;
        private List<Employee> currentEmployees = new List<Employee>();

        public FormEmployeeAttendanceReport()
        {
            InitializeComponent();
        }

        private void FormEmployeeAttendanceReport_Load(object sender, EventArgs e)
        {
            LoadDepartmentsCombo();
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadEmployeesData();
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

        private void LoadEmployeesData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();
                string dept = cbDepartment.SelectedItem?.ToString();

                currentEmployees = employeeData.GetEmployees(search, status);

                if (!string.IsNullOrWhiteSpace(dept) && dept != "Todos los Departamentos" && dept != "Todos")
                {
                    currentEmployees = currentEmployees.Where(emp => string.Equals(emp.Department, dept, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                dgvEmployees.DataSource = null;
                dgvEmployees.DataSource = currentEmployees;

                ConfigureGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvEmployees.Columns.Count == 0) return;

            // 1. ID
            if (dgvEmployees.Columns["Id"] != null)
            {
                dgvEmployees.Columns["Id"].HeaderText = "ID";
                dgvEmployees.Columns["Id"].DisplayIndex = 0;
                dgvEmployees.Columns["Id"].Width = 45;
                dgvEmployees.Columns["Id"].Visible = true;
            }

            // 2. CÓDIGO BIOMÉTRICO
            if (dgvEmployees.Columns["BiometricCode"] != null)
            {
                dgvEmployees.Columns["BiometricCode"].HeaderText = "CÓDIGO BIOMÉTRICO";
                dgvEmployees.Columns["BiometricCode"].DisplayIndex = 1;
                dgvEmployees.Columns["BiometricCode"].Width = 120;
                dgvEmployees.Columns["BiometricCode"].Visible = true;
            }

            // 3. NOMBRE COMPLETO
            if (dgvEmployees.Columns["FullName"] != null)
            {
                dgvEmployees.Columns["FullName"].HeaderText = "NOMBRE COMPLETO";
                dgvEmployees.Columns["FullName"].DisplayIndex = 2;
                dgvEmployees.Columns["FullName"].FillWeight = 160;
                dgvEmployees.Columns["FullName"].Visible = true;
            }

            // 4. DPI / DOCUMENTO
            if (dgvEmployees.Columns["DocumentNumber"] != null)
            {
                dgvEmployees.Columns["DocumentNumber"].HeaderText = "DPI / DOCUMENTO";
                dgvEmployees.Columns["DocumentNumber"].DisplayIndex = 3;
                dgvEmployees.Columns["DocumentNumber"].FillWeight = 110;
                dgvEmployees.Columns["DocumentNumber"].Visible = true;
            }

            // 5. DEPARTAMENTO
            if (dgvEmployees.Columns["Department"] != null)
            {
                dgvEmployees.Columns["Department"].HeaderText = "DEPARTAMENTO";
                dgvEmployees.Columns["Department"].DisplayIndex = 4;
                dgvEmployees.Columns["Department"].FillWeight = 140;
                dgvEmployees.Columns["Department"].Visible = true;
            }

            // 6. PUESTO / CARGO
            if (dgvEmployees.Columns["Position"] != null)
            {
                dgvEmployees.Columns["Position"].HeaderText = "PUESTO / CARGO";
                dgvEmployees.Columns["Position"].DisplayIndex = 5;
                dgvEmployees.Columns["Position"].FillWeight = 130;
                dgvEmployees.Columns["Position"].Visible = true;
            }

            // 7. ESTADO
            if (dgvEmployees.Columns["ActiveText"] != null)
            {
                dgvEmployees.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvEmployees.Columns["ActiveText"].DisplayIndex = 6;
                dgvEmployees.Columns["ActiveText"].Width = 85;
                dgvEmployees.Columns["ActiveText"].Visible = true;
            }

            // Ocultar columna marcaciones
            if (dgvEmployees.Columns["TotalPunches"] != null) dgvEmployees.Columns["TotalPunches"].Visible = false;

            // Ocultar propiedades internas
            if (dgvEmployees.Columns["FirstName"] != null) dgvEmployees.Columns["FirstName"].Visible = false;
            if (dgvEmployees.Columns["LastName"] != null) dgvEmployees.Columns["LastName"].Visible = false;
            if (dgvEmployees.Columns["Email"] != null) dgvEmployees.Columns["Email"].Visible = false;
            if (dgvEmployees.Columns["Phone"] != null) dgvEmployees.Columns["Phone"].Visible = false;
            if (dgvEmployees.Columns["Gender"] != null) dgvEmployees.Columns["Gender"].Visible = false;
            if (dgvEmployees.Columns["Birthdate"] != null) dgvEmployees.Columns["Birthdate"].Visible = false;
            if (dgvEmployees.Columns["HireDate"] != null) dgvEmployees.Columns["HireDate"].Visible = false;
            if (dgvEmployees.Columns["IsEnabled"] != null) dgvEmployees.Columns["IsEnabled"].Visible = false;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportSelectedEmployeeReport();
        }

        private void dgvEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ExportSelectedEmployeeReport();
            }
        }

        private void ExportSelectedEmployeeReport()
        {
            if (dgvEmployees.CurrentRow == null || !(dgvEmployees.CurrentRow.DataBoundItem is Employee emp))
            {
                MessageBox.Show("Por favor seleccione un empleado de la lista para exportar su reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ventanita clásica modal
            using (var prompt = new Form())
            {
                prompt.Width = 400;
                prompt.Height = 250;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Exportar Reporte";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblStart = new Label() { Left = 25, Top = 20, Text = "Fecha Inicial / Desde:", Width = 330, Font = new Font("Verdana", 9) };
                var dtpStart = new DateTimePicker()
                {
                    Left = 25,
                    Top = 42,
                    Width = 330,
                    Font = new Font("Verdana", 9.5f),
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd/MM/yyyy",
                    Value = DateTime.Today.AddDays(-30)
                };

                var lblEnd = new Label() { Left = 25, Top = 80, Text = "Fecha Final / Hasta:", Width = 330, Font = new Font("Verdana", 9) };
                var dtpEnd = new DateTimePicker()
                {
                    Left = 25,
                    Top = 102,
                    Width = 330,
                    Font = new Font("Verdana", 9.5f),
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd/MM/yyyy",
                    Value = DateTime.Today
                };

                var btnConfirm = new Button()
                {
                    Text = "Exportar",
                    Left = 160,
                    Width = 95,
                    Height = 34,
                    Top = 150,
                    DialogResult = DialogResult.OK,
                    BackColor = Color.FromArgb(55, 159, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button()
                {
                    Text = "Cancelar",
                    Left = 265,
                    Width = 95,
                    Height = 34,
                    Top = 150,
                    DialogResult = DialogResult.Cancel,
                    BackColor = Color.FromArgb(234, 79, 82),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblStart);
                prompt.Controls.Add(dtpStart);
                prompt.Controls.Add(lblEnd);
                prompt.Controls.Add(dtpEnd);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    DateTime start = dtpStart.Value.Date;
                    DateTime end = dtpEnd.Value.Date;

                    if (start > end)
                    {
                        MessageBox.Show("La fecha inicial no puede ser posterior a la fecha final.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        var summary = reportData.GetEmployeeAttendanceSummary(emp.Id, start, end);

                        if (summary == null || summary.Punches.Count == 0)
                        {
                            MessageBox.Show("No se encontraron marcaciones para el colaborador en el rango seleccionado.", "Sin Registros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        string dateRangeText = $"{start:dd/MM/yyyy} al {end:dd/MM/yyyy}";
                        string fileName = $"Reporte_{emp.BiometricCode}_{emp.FullName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                        string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                        GenerateHtmlReport(emp, summary, dateRangeText, tempPath);

                        System.Diagnostics.Process.Start(tempPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void GenerateHtmlReport(Employee emp, EmployeeAttendanceSummary summary, string dateRangeText, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='es'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine($"<title>Reporte de Asistencia - {emp.FullName}</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 30px; background: #f4f6f9; color: #333; }");
            sb.AppendLine(".container { max-width: 980px; margin: 0 auto; background: white; padding: 35px; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.08); }");
            sb.AppendLine(".header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #5361D4; padding-bottom: 20px; margin-bottom: 25px; }");
            sb.AppendLine(".title h1 { color: #312A51; margin: 0 0 5px 0; font-size: 24px; }");
            sb.AppendLine(".title p { color: #7A77AA; margin: 0; font-size: 14px; }");
            sb.AppendLine(".employee-card { background: #f9faff; border: 1px solid #e1e6f0; border-radius: 10px; padding: 20px; margin-bottom: 25px; display: flex; justify-content: space-between; align-items: center; }");
            sb.AppendLine(".employee-details h2 { margin: 0 0 8px 0; color: #312A51; font-size: 20px; }");
            sb.AppendLine(".employee-details p { margin: 4px 0; font-size: 13.5px; color: #555; }");
            sb.AppendLine(".stats-grid { display: grid; grid-template-columns: repeat(5, 1fr); gap: 12px; margin-bottom: 25px; }");
            sb.AppendLine(".stat-box { background: white; border: 1px solid #e1e6f0; border-radius: 8px; padding: 15px; text-align: center; }");
            sb.AppendLine(".stat-box h3 { margin: 0; font-size: 22px; color: #312A51; }");
            sb.AppendLine(".stat-box p { margin: 5px 0 0 0; font-size: 11px; color: #777; text-transform: uppercase; font-weight: bold; }");
            sb.AppendLine(".chart-section { background: white; border: 1px solid #e1e6f0; border-radius: 8px; padding: 20px; margin-bottom: 25px; }");
            sb.AppendLine(".chart-bar { display: flex; align-items: center; margin-bottom: 8px; font-size: 12px; }");
            sb.AppendLine(".chart-bar-label { width: 90px; color: #555; font-weight: bold; }");
            sb.AppendLine(".chart-bar-fill { background: linear-gradient(90deg, #5361D4, #6855E6); height: 22px; border-radius: 4px; color: white; display: flex; align-items: center; justify-content: flex-end; padding-right: 8px; font-weight: bold; font-size: 11px; min-width: 25px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 13px; }");
            sb.AppendLine("th { background: #5361D4; color: white; text-align: left; padding: 10px; font-weight: 600; font-size: 12px; }");
            sb.AppendLine("td { padding: 9px 10px; border-bottom: 1px solid #edf0f5; }");
            sb.AppendLine("tr:hover { background-color: #f9faff; }");
            sb.AppendLine(".badge { padding: 4px 8px; border-radius: 12px; font-size: 11px; font-weight: bold; display: inline-block; }");
            sb.AppendLine(".badge-in { background: #E8F8F0; color: #2E7D32; }");
            sb.AppendLine(".badge-out { background: #FFF4E5; color: #ED6C02; }");
            sb.AppendLine(".badge-lunch { background: #F3E5F5; color: #7B1FA2; }");
            sb.AppendLine(".btn-print { background: #5361D4; color: white; border: none; padding: 10px 20px; border-radius: 6px; font-size: 14px; font-weight: bold; cursor: pointer; float: right; margin-bottom: 15px; }");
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
            sb.AppendLine($"<p>Reporte Detallado de Asistencias — Período: <strong>{dateRangeText}</strong></p>");
            sb.AppendLine("</div>");
            sb.AppendLine($"<div style='text-align:right; font-size:12px; color:#777;'>Fecha de Emisión:<br/><strong>{DateTime.Now:dd/MM/yyyy HH:mm}</strong></div>");
            sb.AppendLine("</div>");

            // Employee Card
            sb.AppendLine("<div class='employee-card'>");
            sb.AppendLine("<div class='employee-details'>");
            sb.AppendLine($"<h2>{emp.FullName}</h2>");
            sb.AppendLine($"<p><strong>PIN Biométrico:</strong> {emp.BiometricCode} &nbsp;|&nbsp; <strong>DPI / Documento:</strong> {emp.DocumentNumber}</p>");
            sb.AppendLine($"<p><strong>Departamento:</strong> {emp.Department} &nbsp;|&nbsp; <strong>Puesto / Cargo:</strong> {emp.Position}</p>");
            sb.AppendLine($"<p><strong>Estado:</strong> {(emp.IsEnabled ? "<span style='color:#2E7D32; font-weight:bold;'>Activo</span>" : "<span style='color:#D32F2F; font-weight:bold;'>Inactivo</span>")}</p>");
            sb.AppendLine("</div>");
            sb.AppendLine("</div>");

            // Stats Grid
            sb.AppendLine("<div class='stats-grid'>");
            sb.AppendLine($"<div class='stat-box'><h3>{summary.TotalPunches}</h3><p>Marcaciones</p></div>");
            sb.AppendLine($"<div class='stat-box'><h3>{summary.TotalDaysWorked}</h3><p>Días Asistidos</p></div>");
            sb.AppendLine($"<div class='stat-box'><h3 style='color:#2E7D32;'>{summary.OnTimeDays}</h3><p>A Tiempo</p></div>");
            sb.AppendLine($"<div class='stat-box'><h3 style='color:#ED6C02;'>{summary.LateDays}</h3><p>Retardos</p></div>");
            sb.AppendLine($"<div class='stat-box'><h3 style='color:#5361D4;'>{summary.PunctualityRate:F1}%</h3><p>Puntualidad</p></div>");
            sb.AppendLine("</div>");

            // Gráfica de barras mensual
            if (summary.MonthlyCounts.Count > 0)
            {
                int maxCount = summary.MonthlyCounts.Values.Max();
                if (maxCount == 0) maxCount = 1;

                sb.AppendLine("<div class='chart-section'>");
                sb.AppendLine("<h3 style='margin: 0 0 15px 0; color:#312A51; font-size:15px;'>📊 Marcaciones Registradas por Mes</h3>");

                foreach (var kvp in summary.MonthlyCounts)
                {
                    double pct = (double)kvp.Value / maxCount * 100.0;
                    if (pct < 8) pct = 8;
                    sb.AppendLine("<div class='chart-bar'>");
                    sb.AppendLine($"<div class='chart-bar-label'>{kvp.Key}</div>");
                    sb.AppendLine($"<div class='chart-bar-fill' style='width: {pct:F0}%;'>{kvp.Value}</div>");
                    sb.AppendLine("</div>");
                }
                sb.AppendLine("</div>");
            }

            // Table of Punches
            sb.AppendLine("<h3 style='margin: 25px 0 10px 0; color:#312A51; font-size:16px;'>📋 Listado Detallado de Marcajes</h3>");
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr>");
            sb.AppendLine("<th>ID</th><th>Fecha</th><th>Hora</th><th>Tipo de Marcaje</th><th>Método de Verificación</th><th>Terminal Biométrico</th><th>Temperatura</th>");
            sb.AppendLine("</tr></thead>");
            sb.AppendLine("<tbody>");

            foreach (var p in summary.Punches)
            {
                string badgeClass = "badge-in";
                if (p.PunchTypeText.Contains("Salida") && !p.PunchTypeText.Contains("Almuerzo")) badgeClass = "badge-out";
                else if (p.PunchTypeText.Contains("Almuerzo")) badgeClass = "badge-lunch";

                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{p.Id}</td>");
                sb.AppendLine($"<td><strong>{p.DateText}</strong></td>");
                sb.AppendLine($"<td>{p.TimeText}</td>");
                sb.AppendLine($"<td><span class='badge {badgeClass}'>{p.PunchTypeText}</span></td>");
                sb.AppendLine($"<td>{p.VerifyMethodText}</td>");
                sb.AppendLine($"<td>{p.DeviceName}</td>");
                sb.AppendLine($"<td>{p.TemperatureText}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine($"<p style='margin-top:30px; font-size:11px; color:#888; text-align:right;'>Sistema de Control de Asistencias | Generado el {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body></html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void cbDepartment_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }
    }
}
