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
    public partial class FormRoles : RJForms.RJChildForm
    {
        private readonly ConfigData configData = new ConfigData();
        private bool isInitializing = true;

        public FormRoles()
        {
            InitializeComponent();
        }

        private void FormRoles_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadRolesData();
        }

        private void LoadRolesData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = configData.GetRoles(search, status);
                dgvRoles.DataSource = null;
                dgvRoles.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar roles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvRoles.Columns.Count == 0) return;

            // 1. ID
            if (dgvRoles.Columns["Id"] != null)
            {
                dgvRoles.Columns["Id"].HeaderText = "ID";
                dgvRoles.Columns["Id"].DisplayIndex = 0;
                dgvRoles.Columns["Id"].Width = 50;
                dgvRoles.Columns["Id"].Visible = true;
            }

            // 2. NOMBRE DEL ROL
            if (dgvRoles.Columns["Name"] != null)
            {
                dgvRoles.Columns["Name"].HeaderText = "NOMBRE DEL ROL";
                dgvRoles.Columns["Name"].DisplayIndex = 1;
                dgvRoles.Columns["Name"].FillWeight = 130;
                dgvRoles.Columns["Name"].Visible = true;
            }

            // 3. DESCRIPCIÓN
            if (dgvRoles.Columns["Description"] != null)
            {
                dgvRoles.Columns["Description"].HeaderText = "DESCRIPCIÓN DE PERMISOS";
                dgvRoles.Columns["Description"].DisplayIndex = 2;
                dgvRoles.Columns["Description"].FillWeight = 200;
                dgvRoles.Columns["Description"].Visible = true;
            }

            // 4. TOTAL USUARIOS
            if (dgvRoles.Columns["TotalUsers"] != null)
            {
                dgvRoles.Columns["TotalUsers"].HeaderText = "TOTAL USUARIOS";
                dgvRoles.Columns["TotalUsers"].DisplayIndex = 3;
                dgvRoles.Columns["TotalUsers"].DefaultCellStyle.Format = "N0";
                dgvRoles.Columns["TotalUsers"].FillWeight = 85;
                dgvRoles.Columns["TotalUsers"].Visible = true;
            }

            // 5. ESTADO
            if (dgvRoles.Columns["ActiveText"] != null)
            {
                dgvRoles.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvRoles.Columns["ActiveText"].DisplayIndex = 4;
                dgvRoles.Columns["ActiveText"].Width = 80;
                dgvRoles.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades internas
            if (dgvRoles.Columns["IsActive"] != null) dgvRoles.Columns["IsActive"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (dgvRoles.CurrentRow != null && dgvRoles.CurrentRow.DataBoundItem is Role role)
            {
                isSelectedInactive = !role.IsActive;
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

        private void dgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRolesData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadRolesData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRolesData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRolesData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 280;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Rol del Sistema";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 15, Text = "Nombre del Rol:", Width = 360, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 35, Width = 360, Font = new Font("Verdana", 9.5f) };

                var lblDesc = new Label() { Left = 25, Top = 75, Text = "Descripción de Permisos:", Width = 360, Font = new Font("Verdana", 9) };
                var txtDesc = new TextBox() { Left = 25, Top = 95, Width = 360, Height = 60, Multiline = true, Font = new Font("Verdana", 9.5f) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 180, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 180, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblDesc);
                prompt.Controls.Add(txtDesc);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newRole = new Role
                    {
                        Name = txtN.Text.Trim(),
                        Description = txtDesc.Text.Trim(),
                        IsActive = true
                    };

                    if (configData.InsertRole(newRole))
                    {
                        MessageBox.Show("Rol registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRolesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null || !(dgvRoles.CurrentRow.DataBoundItem is Role role))
            {
                MessageBox.Show("Por favor seleccione un rol de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 320;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Rol del Sistema";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblId = new Label() { Left = 25, Top = 15, Text = "ID de Rol:", Width = 360, Font = new Font("Verdana", 9) };
                var txtId = new TextBox() { Left = 25, Top = 35, Width = 360, Font = new Font("Verdana", 9.5f), Text = role.Id.ToString(), ReadOnly = true, BackColor = Color.FromArgb(228, 232, 236), ForeColor = Color.FromArgb(80, 80, 80) };

                var lblN = new Label() { Left = 25, Top = 70, Text = "Nombre del Rol:", Width = 360, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 90, Width = 360, Font = new Font("Verdana", 9.5f), Text = role.Name };

                var lblDesc = new Label() { Left = 25, Top = 125, Text = "Descripción de Permisos:", Width = 360, Font = new Font("Verdana", 9) };
                var txtDesc = new TextBox() { Left = 25, Top = 145, Width = 360, Height = 60, Multiline = true, Font = new Font("Verdana", 9.5f), Text = role.Description };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 225, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 225, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblId);
                prompt.Controls.Add(txtId);
                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblDesc);
                prompt.Controls.Add(txtDesc);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    role.Name = txtN.Text.Trim();
                    role.Description = txtDesc.Text.Trim();

                    if (configData.UpdateRole(role))
                    {
                        MessageBox.Show("Rol actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRolesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null || !(dgvRoles.CurrentRow.DataBoundItem is Role role))
            {
                MessageBox.Show("Por favor seleccione un rol de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (role.IsActive)
            {
                var confirm = MessageBox.Show($"¿Está seguro de desactivar el rol '{role.Name}'?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (configData.SetActiveRole(role.Id, false))
                    {
                        MessageBox.Show("Rol desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRolesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                var confirm = MessageBox.Show($"¿Desea activar el rol '{role.Name}'?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (configData.SetActiveRole(role.Id, true))
                    {
                        MessageBox.Show("Rol activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRolesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
