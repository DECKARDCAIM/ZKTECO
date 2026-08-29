using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormCustomer : RJForms.RJChildForm
    {
        private readonly EmployeeData employeeData = new EmployeeData();
        private bool isInitializing = true;

        public FormCustomer()
        {
            InitializeComponent();
        }

        private void FormCustomer_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadEmployeesData();
        }

        private void LoadEmployeesData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = employeeData.GetEmployees(search, status);
                rjDataGridView1.DataSource = null;
                rjDataGridView1.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (rjDataGridView1.Columns.Count == 0) return;

            // 1. ID
            if (rjDataGridView1.Columns["Id"] != null)
            {
                rjDataGridView1.Columns["Id"].HeaderText = "ID";
                rjDataGridView1.Columns["Id"].DisplayIndex = 0;
                rjDataGridView1.Columns["Id"].Width = 45;
                rjDataGridView1.Columns["Id"].Visible = true;
            }

            // 2. CÓDIGO BIOMÉTRICO
            if (rjDataGridView1.Columns["BiometricCode"] != null)
            {
                rjDataGridView1.Columns["BiometricCode"].HeaderText = "CÓDIGO BIOMÉTRICO";
                rjDataGridView1.Columns["BiometricCode"].DisplayIndex = 1;
                rjDataGridView1.Columns["BiometricCode"].Width = 110;
                rjDataGridView1.Columns["BiometricCode"].Visible = true;
            }

            // 3. NOMBRE COMPLETO
            if (rjDataGridView1.Columns["FullName"] != null)
            {
                rjDataGridView1.Columns["FullName"].HeaderText = "NOMBRE COMPLETO";
                rjDataGridView1.Columns["FullName"].DisplayIndex = 2;
                rjDataGridView1.Columns["FullName"].FillWeight = 150;
                rjDataGridView1.Columns["FullName"].Visible = true;
            }

            // 4. DPI / DOCUMENTO
            if (rjDataGridView1.Columns["DocumentNumber"] != null)
            {
                rjDataGridView1.Columns["DocumentNumber"].HeaderText = "DPI / DOCUMENTO";
                rjDataGridView1.Columns["DocumentNumber"].DisplayIndex = 3;
                rjDataGridView1.Columns["DocumentNumber"].FillWeight = 100;
                rjDataGridView1.Columns["DocumentNumber"].Visible = true;
            }

            // 5. DEPARTAMENTO
            if (rjDataGridView1.Columns["Department"] != null)
            {
                rjDataGridView1.Columns["Department"].HeaderText = "DEPARTAMENTO";
                rjDataGridView1.Columns["Department"].DisplayIndex = 4;
                rjDataGridView1.Columns["Department"].FillWeight = 130;
                rjDataGridView1.Columns["Department"].Visible = true;
            }

            // 6. PUESTO / CARGO
            if (rjDataGridView1.Columns["Position"] != null)
            {
                rjDataGridView1.Columns["Position"].HeaderText = "PUESTO / CARGO";
                rjDataGridView1.Columns["Position"].DisplayIndex = 5;
                rjDataGridView1.Columns["Position"].FillWeight = 110;
                rjDataGridView1.Columns["Position"].Visible = true;
            }

            // 7. MARCACIONES
            if (rjDataGridView1.Columns["TotalPunches"] != null)
            {
                rjDataGridView1.Columns["TotalPunches"].HeaderText = "MARCACIONES";
                rjDataGridView1.Columns["TotalPunches"].DisplayIndex = 6;
                rjDataGridView1.Columns["TotalPunches"].DefaultCellStyle.Format = "N0";
                rjDataGridView1.Columns["TotalPunches"].FillWeight = 95;
                rjDataGridView1.Columns["TotalPunches"].Visible = true;
            }

            // 8. ESTADO
            if (rjDataGridView1.Columns["ActiveText"] != null)
            {
                rjDataGridView1.Columns["ActiveText"].HeaderText = "ESTADO";
                rjDataGridView1.Columns["ActiveText"].DisplayIndex = 7;
                rjDataGridView1.Columns["ActiveText"].Width = 75;
                rjDataGridView1.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades internas no requeridas en la vista principal
            if (rjDataGridView1.Columns["FirstName"] != null) rjDataGridView1.Columns["FirstName"].Visible = false;
            if (rjDataGridView1.Columns["LastName"] != null) rjDataGridView1.Columns["LastName"].Visible = false;
            if (rjDataGridView1.Columns["Email"] != null) rjDataGridView1.Columns["Email"].Visible = false;
            if (rjDataGridView1.Columns["Phone"] != null) rjDataGridView1.Columns["Phone"].Visible = false;
            if (rjDataGridView1.Columns["Gender"] != null) rjDataGridView1.Columns["Gender"].Visible = false;
            if (rjDataGridView1.Columns["Birthdate"] != null) rjDataGridView1.Columns["Birthdate"].Visible = false;
            if (rjDataGridView1.Columns["HireDate"] != null) rjDataGridView1.Columns["HireDate"].Visible = false;
            if (rjDataGridView1.Columns["IsEnabled"] != null) rjDataGridView1.Columns["IsEnabled"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (rjDataGridView1.CurrentRow != null && rjDataGridView1.CurrentRow.DataBoundItem is Employee emp)
            {
                isSelectedInactive = !emp.IsEnabled;
            }

            if (isInactiveFilter || isSelectedInactive)
            {
                // Configurar botón para ACTIVAR (Verde RJ)
                btnToggleActive.Text = "Activar";
                btnToggleActive.IconChar = IconChar.Check;
                btnToggleActive.BackColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.BorderColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 149, 106);
                btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 139, 99);
            }
            else
            {
                // Configurar botón para DESACTIVAR (Rojo RJ)
                btnToggleActive.Text = "Desactivar";
                btnToggleActive.IconChar = IconChar.TrashAlt;
                btnToggleActive.BackColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 74, 77);
                btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(205, 69, 72);
            }
        }

        private void rjDataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployeesData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            using (var prompt = new Form())
            {
                prompt.Width = 440;
                prompt.Height = 420;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Empleado";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblCode = new Label() { Left = 25, Top = 15, Text = "Código Biométrico / ID Reloj:", Width = 370, Font = new Font("Verdana", 9) };
                var txtCode = new TextBox() { Left = 25, Top = 35, Width = 370, Font = new Font("Verdana", 9.5f) };

                var lblN = new Label() { Left = 25, Top = 70, Text = "Nombres:", Width = 180, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 90, Width = 180, Font = new Font("Verdana", 9.5f) };

                var lblA = new Label() { Left = 215, Top = 70, Text = "Apellidos:", Width = 180, Font = new Font("Verdana", 9) };
                var txtA = new TextBox() { Left = 215, Top = 90, Width = 180, Font = new Font("Verdana", 9.5f) };

                var lblDoc = new Label() { Left = 25, Top = 125, Text = "DPI / Documento:", Width = 180, Font = new Font("Verdana", 9) };
                var txtDoc = new TextBox() { Left = 25, Top = 145, Width = 180, Font = new Font("Verdana", 9.5f) };

                var lblTel = new Label() { Left = 215, Top = 125, Text = "Teléfono:", Width = 180, Font = new Font("Verdana", 9) };
                var txtTel = new TextBox() { Left = 215, Top = 145, Width = 180, Font = new Font("Verdana", 9.5f) };

                var lblDepto = new Label() { Left = 25, Top = 180, Text = "Departamento / Área:", Width = 370, Font = new Font("Verdana", 9) };
                var txtDepto = new TextBox() { Left = 25, Top = 200, Width = 370, Font = new Font("Verdana", 9.5f) };

                var lblCargo = new Label() { Left = 25, Top = 235, Text = "Puesto / Cargo:", Width = 370, Font = new Font("Verdana", 9) };
                var txtCargo = new TextBox() { Left = 25, Top = 255, Width = 370, Font = new Font("Verdana", 9.5f) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 195, Width = 95, Height = 34, Top = 315, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 300, Width = 95, Height = 34, Top = 315, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblCode);
                prompt.Controls.Add(txtCode);
                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblA);
                prompt.Controls.Add(txtA);
                prompt.Controls.Add(lblDoc);
                prompt.Controls.Add(txtDoc);
                prompt.Controls.Add(lblTel);
                prompt.Controls.Add(txtTel);
                prompt.Controls.Add(lblDepto);
                prompt.Controls.Add(txtDepto);
                prompt.Controls.Add(lblCargo);
                prompt.Controls.Add(txtCargo);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newEmp = new Employee
                    {
                        BiometricCode = txtCode.Text.Trim(),
                        FirstName = txtN.Text.Trim(),
                        LastName = txtA.Text.Trim(),
                        DocumentNumber = txtDoc.Text.Trim(),
                        Phone = txtTel.Text.Trim(),
                        Department = !string.IsNullOrWhiteSpace(txtDepto.Text) ? txtDepto.Text.Trim() : "General",
                        Position = !string.IsNullOrWhiteSpace(txtCargo.Text) ? txtCargo.Text.Trim() : "Personal",
                        IsEnabled = true
                    };

                    if (employeeData.Insert(newEmp))
                    {
                        MessageBox.Show("Empleado registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployeesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el empleado en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (rjDataGridView1.CurrentRow == null || !(rjDataGridView1.CurrentRow.DataBoundItem is Employee emp))
            {
                MessageBox.Show("Por favor seleccione un empleado de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var prompt = new Form())
            {
                prompt.Width = 440;
                prompt.Height = 420;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Empleado";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblCode = new Label() { Left = 25, Top = 15, Text = "Código Biométrico / ID Reloj:", Width = 370, Font = new Font("Verdana", 9) };
                var txtCode = new TextBox() { Left = 25, Top = 35, Width = 370, Font = new Font("Verdana", 9.5f), Text = emp.BiometricCode };

                var lblN = new Label() { Left = 25, Top = 70, Text = "Nombres:", Width = 180, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 90, Width = 180, Font = new Font("Verdana", 9.5f), Text = emp.FirstName };

                var lblA = new Label() { Left = 215, Top = 70, Text = "Apellidos:", Width = 180, Font = new Font("Verdana", 9) };
                var txtA = new TextBox() { Left = 215, Top = 90, Width = 180, Font = new Font("Verdana", 9.5f), Text = emp.LastName };

                var lblDoc = new Label() { Left = 25, Top = 125, Text = "DPI / Documento:", Width = 180, Font = new Font("Verdana", 9) };
                var txtDoc = new TextBox() { Left = 25, Top = 145, Width = 180, Font = new Font("Verdana", 9.5f), Text = emp.DocumentNumber };

                var lblTel = new Label() { Left = 215, Top = 125, Text = "Teléfono:", Width = 180, Font = new Font("Verdana", 9) };
                var txtTel = new TextBox() { Left = 215, Top = 145, Width = 180, Font = new Font("Verdana", 9.5f), Text = emp.Phone };

                var lblDepto = new Label() { Left = 25, Top = 180, Text = "Departamento / Área:", Width = 370, Font = new Font("Verdana", 9) };
                var txtDepto = new TextBox() { Left = 25, Top = 200, Width = 370, Font = new Font("Verdana", 9.5f), Text = emp.Department };

                var lblCargo = new Label() { Left = 25, Top = 235, Text = "Puesto / Cargo:", Width = 370, Font = new Font("Verdana", 9) };
                var txtCargo = new TextBox() { Left = 25, Top = 255, Width = 370, Font = new Font("Verdana", 9.5f), Text = emp.Position };

                var btnConfirm = new Button() { Text = "Guardar", Left = 195, Width = 95, Height = 34, Top = 315, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 300, Width = 95, Height = 34, Top = 315, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblCode);
                prompt.Controls.Add(txtCode);
                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblA);
                prompt.Controls.Add(txtA);
                prompt.Controls.Add(lblDoc);
                prompt.Controls.Add(txtDoc);
                prompt.Controls.Add(lblTel);
                prompt.Controls.Add(txtTel);
                prompt.Controls.Add(lblDepto);
                prompt.Controls.Add(txtDepto);
                prompt.Controls.Add(lblCargo);
                prompt.Controls.Add(txtCargo);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    emp.BiometricCode = txtCode.Text.Trim();
                    emp.FirstName = txtN.Text.Trim();
                    emp.LastName = txtA.Text.Trim();
                    emp.DocumentNumber = txtDoc.Text.Trim();
                    emp.Phone = txtTel.Text.Trim();
                    emp.Department = txtDepto.Text.Trim();
                    emp.Position = txtCargo.Text.Trim();

                    if (employeeData.Update(emp))
                    {
                        MessageBox.Show("Empleado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployeesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el empleado en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (rjDataGridView1.CurrentRow == null || !(rjDataGridView1.CurrentRow.DataBoundItem is Employee emp))
            {
                MessageBox.Show("Por favor seleccione un empleado de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (emp.IsEnabled)
            {
                // Confirmar Desactivación
                var confirm = MessageBox.Show($"¿Está seguro de desactivar al empleado '{emp.FullName}' (Código: {emp.BiometricCode})?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (employeeData.SetActive(emp.Id, false))
                    {
                        MessageBox.Show("Empleado desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployeesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // Confirmar Activación
                var confirm = MessageBox.Show($"¿Desea activar al empleado '{emp.FullName}' (Código: {emp.BiometricCode})?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (employeeData.SetActive(emp.Id, true))
                    {
                        MessageBox.Show("Empleado activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployeesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
