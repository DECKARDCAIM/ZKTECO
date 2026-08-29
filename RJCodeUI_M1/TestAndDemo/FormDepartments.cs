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
    public partial class FormDepartments : RJForms.RJChildForm
    {
        private readonly MaintenanceData maintenanceData = new MaintenanceData();
        private bool isInitializing = true;

        public FormDepartments()
        {
            InitializeComponent();
        }

        private void FormDepartments_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadDepartmentsData();
        }

        private void LoadDepartmentsData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = maintenanceData.GetDepartments(search, status);
                dgvDepartments.DataSource = null;
                dgvDepartments.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar departamentos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvDepartments.Columns.Count == 0) return;

            // 1. ID
            if (dgvDepartments.Columns["Id"] != null)
            {
                dgvDepartments.Columns["Id"].HeaderText = "ID";
                dgvDepartments.Columns["Id"].DisplayIndex = 0;
                dgvDepartments.Columns["Id"].Width = 60;
                dgvDepartments.Columns["Id"].Visible = true;
            }

            // 2. NOMBRE DEL DEPARTAMENTO
            if (dgvDepartments.Columns["Name"] != null)
            {
                dgvDepartments.Columns["Name"].HeaderText = "NOMBRE DEL DEPARTAMENTO";
                dgvDepartments.Columns["Name"].DisplayIndex = 1;
                dgvDepartments.Columns["Name"].FillWeight = 220;
                dgvDepartments.Columns["Name"].Visible = true;
            }

            // 3. TOTAL EMPLEADOS
            if (dgvDepartments.Columns["TotalEmployees"] != null)
            {
                dgvDepartments.Columns["TotalEmployees"].HeaderText = "TOTAL EMPLEADOS";
                dgvDepartments.Columns["TotalEmployees"].DisplayIndex = 2;
                dgvDepartments.Columns["TotalEmployees"].DefaultCellStyle.Format = "N0";
                dgvDepartments.Columns["TotalEmployees"].FillWeight = 85;
                dgvDepartments.Columns["TotalEmployees"].Visible = true;
            }

            // 4. ESTADO
            if (dgvDepartments.Columns["ActiveText"] != null)
            {
                dgvDepartments.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvDepartments.Columns["ActiveText"].DisplayIndex = 3;
                dgvDepartments.Columns["ActiveText"].Width = 85;
                dgvDepartments.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades no requeridas en la vista simplificada
            if (dgvDepartments.Columns["Code"] != null) dgvDepartments.Columns["Code"].Visible = false;
            if (dgvDepartments.Columns["ParentId"] != null) dgvDepartments.Columns["ParentId"].Visible = false;
            if (dgvDepartments.Columns["ParentName"] != null) dgvDepartments.Columns["ParentName"].Visible = false;
            if (dgvDepartments.Columns["IsActive"] != null) dgvDepartments.Columns["IsActive"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (dgvDepartments.CurrentRow != null && dgvDepartments.CurrentRow.DataBoundItem is Department dept)
            {
                isSelectedInactive = !dept.IsActive;
            }

            if (isInactiveFilter || isSelectedInactive)
            {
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
                btnToggleActive.Text = "Desactivar";
                btnToggleActive.IconChar = IconChar.TrashAlt;
                btnToggleActive.BackColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 74, 77);
                btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(205, 69, 72);
            }
        }

        private void dgvDepartments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDepartmentsData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadDepartmentsData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDepartmentsData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDepartmentsData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 220;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Departamento";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 20, Text = "Nombre del Departamento:", Width = 360, Font = new Font("Verdana", 9.5f) };
                var txtN = new TextBox() { Left = 25, Top = 45, Width = 360, Font = new Font("Verdana", 10f) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 115, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 115, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del departamento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newDept = new Department
                    {
                        Name = txtN.Text.Trim(),
                        ParentId = null,
                        IsActive = true
                    };

                    if (maintenanceData.InsertDepartment(newDept))
                    {
                        MessageBox.Show("Departamento registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartmentsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el departamento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null || !(dgvDepartments.CurrentRow.DataBoundItem is Department dept))
            {
                MessageBox.Show("Por favor seleccione un departamento de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 280;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Departamento";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblId = new Label() { Left = 25, Top = 15, Text = "ID de Departamento (Autoincremental):", Width = 360, Font = new Font("Verdana", 9f) };
                var txtId = new TextBox() { Left = 25, Top = 35, Width = 360, Font = new Font("Verdana", 9.5f), Text = dept.Id.ToString(), ReadOnly = true, BackColor = Color.FromArgb(228, 232, 236), ForeColor = Color.FromArgb(80, 80, 80) };

                var lblN = new Label() { Left = 25, Top = 75, Text = "Nombre del Departamento:", Width = 360, Font = new Font("Verdana", 9f) };
                var txtN = new TextBox() { Left = 25, Top = 95, Width = 360, Font = new Font("Verdana", 10f), Text = dept.Name };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 175, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 175, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblId);
                prompt.Controls.Add(txtId);
                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del departamento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    dept.Name = txtN.Text.Trim();

                    if (maintenanceData.UpdateDepartment(dept))
                    {
                        MessageBox.Show("Departamento actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartmentsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el departamento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null || !(dgvDepartments.CurrentRow.DataBoundItem is Department dept))
            {
                MessageBox.Show("Por favor seleccione un departamento de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dept.IsActive)
            {
                var confirm = MessageBox.Show($"¿Está seguro de desactivar el departamento '{dept.Name}'?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (maintenanceData.SetActiveDepartment(dept.Id, false))
                    {
                        MessageBox.Show("Departamento desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartmentsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el departamento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                var confirm = MessageBox.Show($"¿Desea activar el departamento '{dept.Name}'?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (maintenanceData.SetActiveDepartment(dept.Id, true))
                    {
                        MessageBox.Show("Departamento activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDepartmentsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el departamento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
