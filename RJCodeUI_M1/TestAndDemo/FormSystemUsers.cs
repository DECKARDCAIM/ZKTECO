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
    public partial class FormSystemUsers : RJForms.RJChildForm
    {
        private readonly ConfigData configData = new ConfigData();
        private bool isInitializing = true;

        public FormSystemUsers()
        {
            InitializeComponent();
        }

        private void FormSystemUsers_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = configData.GetUsers(search, status);
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvUsers.Columns.Count == 0) return;

            // 1. ID
            if (dgvUsers.Columns["Id"] != null)
            {
                dgvUsers.Columns["Id"].HeaderText = "ID";
                dgvUsers.Columns["Id"].DisplayIndex = 0;
                dgvUsers.Columns["Id"].Width = 45;
                dgvUsers.Columns["Id"].Visible = true;
            }

            // 2. NOMBRE COMPLETO
            if (dgvUsers.Columns["FullName"] != null)
            {
                dgvUsers.Columns["FullName"].HeaderText = "NOMBRE COMPLETO";
                dgvUsers.Columns["FullName"].DisplayIndex = 1;
                dgvUsers.Columns["FullName"].FillWeight = 140;
                dgvUsers.Columns["FullName"].Visible = true;
            }

            // 3. LOGIN / USUARIO
            if (dgvUsers.Columns["Username"] != null)
            {
                dgvUsers.Columns["Username"].HeaderText = "LOGIN";
                dgvUsers.Columns["Username"].DisplayIndex = 2;
                dgvUsers.Columns["Username"].FillWeight = 90;
                dgvUsers.Columns["Username"].Visible = true;
            }

            // 4. EMAIL
            if (dgvUsers.Columns["Email"] != null)
            {
                dgvUsers.Columns["Email"].HeaderText = "CORREO ELECTRÓNICO";
                dgvUsers.Columns["Email"].DisplayIndex = 3;
                dgvUsers.Columns["Email"].FillWeight = 140;
                dgvUsers.Columns["Email"].Visible = true;
            }

            // 5. ROL
            if (dgvUsers.Columns["RoleName"] != null)
            {
                dgvUsers.Columns["RoleName"].HeaderText = "ROL";
                dgvUsers.Columns["RoleName"].DisplayIndex = 4;
                dgvUsers.Columns["RoleName"].FillWeight = 100;
                dgvUsers.Columns["RoleName"].Visible = true;
            }

            // 6. ÚLTIMO ACCESO
            if (dgvUsers.Columns["LastAccessText"] != null)
            {
                dgvUsers.Columns["LastAccessText"].HeaderText = "ÚLTIMO ACCESO";
                dgvUsers.Columns["LastAccessText"].DisplayIndex = 5;
                dgvUsers.Columns["LastAccessText"].FillWeight = 110;
                dgvUsers.Columns["LastAccessText"].Visible = true;
            }

            // 7. ESTADO
            if (dgvUsers.Columns["ActiveText"] != null)
            {
                dgvUsers.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvUsers.Columns["ActiveText"].DisplayIndex = 6;
                dgvUsers.Columns["ActiveText"].Width = 75;
                dgvUsers.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades internas
            if (dgvUsers.Columns["RoleId"] != null) dgvUsers.Columns["RoleId"].Visible = false;
            if (dgvUsers.Columns["DocumentType"] != null) dgvUsers.Columns["DocumentType"].Visible = false;
            if (dgvUsers.Columns["DocumentNumber"] != null) dgvUsers.Columns["DocumentNumber"].Visible = false;
            if (dgvUsers.Columns["Phone"] != null) dgvUsers.Columns["Phone"].Visible = false;
            if (dgvUsers.Columns["Address"] != null) dgvUsers.Columns["Address"].Visible = false;
            if (dgvUsers.Columns["LastAccess"] != null) dgvUsers.Columns["LastAccess"].Visible = false;
            if (dgvUsers.Columns["IsActive"] != null) dgvUsers.Columns["IsActive"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is SystemUser user)
            {
                isSelectedInactive = !user.IsActive;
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

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            var roles = configData.GetRoles(null, "Activos");

            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 420;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Usuario del Sistema";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 15, Text = "Nombre Completo:", Width = 360, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 35, Width = 360, Font = new Font("Verdana", 9.5f) };

                var lblUser = new Label() { Left = 25, Top = 70, Text = "Usuario (Login):", Width = 170, Font = new Font("Verdana", 9) };
                var txtUser = new TextBox() { Left = 25, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f) };

                var lblPass = new Label() { Left = 215, Top = 70, Text = "Contraseña:", Width = 170, Font = new Font("Verdana", 9) };
                var txtPass = new TextBox() { Left = 215, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f), PasswordChar = '•' };

                var lblEmail = new Label() { Left = 25, Top = 125, Text = "Correo Electrónico:", Width = 360, Font = new Font("Verdana", 9) };
                var txtEmail = new TextBox() { Left = 25, Top = 145, Width = 360, Font = new Font("Verdana", 9.5f) };

                var lblRole = new Label() { Left = 25, Top = 180, Text = "Rol del Sistema:", Width = 170, Font = new Font("Verdana", 9) };
                var cbRole = new ComboBox() { Left = 25, Top = 200, Width = 170, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (var r in roles)
                {
                    cbRole.Items.Add(new KeyValuePair<int, string>(r.Id, r.Name));
                }
                cbRole.DisplayMember = "Value";
                cbRole.ValueMember = "Key";
                if (cbRole.Items.Count > 0) cbRole.SelectedIndex = 0;

                var lblTel = new Label() { Left = 215, Top = 180, Text = "Teléfono:", Width = 170, Font = new Font("Verdana", 9) };
                var txtTel = new TextBox() { Left = 215, Top = 200, Width = 170, Font = new Font("Verdana", 9.5f) };

                var lblDoc = new Label() { Left = 25, Top = 235, Text = "DPI / Documento:", Width = 360, Font = new Font("Verdana", 9) };
                var txtDoc = new TextBox() { Left = 25, Top = 255, Width = 360, Font = new Font("Verdana", 9.5f) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 320, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 320, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblUser);
                prompt.Controls.Add(txtUser);
                prompt.Controls.Add(lblPass);
                prompt.Controls.Add(txtPass);
                prompt.Controls.Add(lblEmail);
                prompt.Controls.Add(txtEmail);
                prompt.Controls.Add(lblRole);
                prompt.Controls.Add(cbRole);
                prompt.Controls.Add(lblTel);
                prompt.Controls.Add(txtTel);
                prompt.Controls.Add(lblDoc);
                prompt.Controls.Add(txtDoc);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text) || string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
                    {
                        MessageBox.Show("Debe completar los campos obligatorios: Nombre, Usuario y Correo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int roleId = 1;
                    if (cbRole.SelectedItem is KeyValuePair<int, string> kvp)
                    {
                        roleId = kvp.Key;
                    }

                    var newUser = new SystemUser
                    {
                        FullName = txtN.Text.Trim(),
                        Username = txtUser.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        RoleId = roleId,
                        Phone = txtTel.Text.Trim(),
                        DocumentNumber = txtDoc.Text.Trim(),
                        IsActive = true
                    };

                    if (configData.InsertUser(newUser, txtPass.Text))
                    {
                        MessageBox.Show("Usuario registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || !(dgvUsers.CurrentRow.DataBoundItem is SystemUser user))
            {
                MessageBox.Show("Por favor seleccione un usuario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var roles = configData.GetRoles(null, "Activos");

            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 440;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Usuario del Sistema";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblId = new Label() { Left = 25, Top = 10, Text = "ID de Usuario:", Width = 360, Font = new Font("Verdana", 9) };
                var txtId = new TextBox() { Left = 25, Top = 30, Width = 360, Font = new Font("Verdana", 9.5f), Text = user.Id.ToString(), ReadOnly = true, BackColor = Color.FromArgb(228, 232, 236), ForeColor = Color.FromArgb(80, 80, 80) };

                var lblN = new Label() { Left = 25, Top = 60, Text = "Nombre Completo:", Width = 360, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 80, Width = 360, Font = new Font("Verdana", 9.5f), Text = user.FullName };

                var lblUser = new Label() { Left = 25, Top = 115, Text = "Usuario (Login):", Width = 170, Font = new Font("Verdana", 9) };
                var txtUser = new TextBox() { Left = 25, Top = 135, Width = 170, Font = new Font("Verdana", 9.5f), Text = user.Username };

                var lblPass = new Label() { Left = 215, Top = 115, Text = "Nueva Clave (opcional):", Width = 170, Font = new Font("Verdana", 9) };
                var txtPass = new TextBox() { Left = 215, Top = 135, Width = 170, Font = new Font("Verdana", 9.5f), PasswordChar = '•' };

                var lblEmail = new Label() { Left = 25, Top = 170, Text = "Correo Electrónico:", Width = 360, Font = new Font("Verdana", 9) };
                var txtEmail = new TextBox() { Left = 25, Top = 190, Width = 360, Font = new Font("Verdana", 9.5f), Text = user.Email };

                var lblRole = new Label() { Left = 25, Top = 225, Text = "Rol del Sistema:", Width = 170, Font = new Font("Verdana", 9) };
                var cbRole = new ComboBox() { Left = 25, Top = 245, Width = 170, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                int selectedIdx = -1;
                int count = 0;
                foreach (var r in roles)
                {
                    cbRole.Items.Add(new KeyValuePair<int, string>(r.Id, r.Name));
                    if (user.RoleId == r.Id) selectedIdx = count;
                    count++;
                }
                cbRole.DisplayMember = "Value";
                cbRole.ValueMember = "Key";
                if (selectedIdx >= 0) cbRole.SelectedIndex = selectedIdx;
                else if (cbRole.Items.Count > 0) cbRole.SelectedIndex = 0;

                var lblTel = new Label() { Left = 215, Top = 225, Text = "Teléfono:", Width = 170, Font = new Font("Verdana", 9) };
                var txtTel = new TextBox() { Left = 215, Top = 245, Width = 170, Font = new Font("Verdana", 9.5f), Text = user.Phone };

                var lblDoc = new Label() { Left = 25, Top = 280, Text = "DPI / Documento:", Width = 360, Font = new Font("Verdana", 9) };
                var txtDoc = new TextBox() { Left = 25, Top = 300, Width = 360, Font = new Font("Verdana", 9.5f), Text = user.DocumentNumber };

                var btnConfirm = new Button() { Text = "Guardar", Left = 185, Width = 95, Height = 34, Top = 350, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 290, Width = 95, Height = 34, Top = 350, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblId);
                prompt.Controls.Add(txtId);
                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblUser);
                prompt.Controls.Add(txtUser);
                prompt.Controls.Add(lblPass);
                prompt.Controls.Add(txtPass);
                prompt.Controls.Add(lblEmail);
                prompt.Controls.Add(txtEmail);
                prompt.Controls.Add(lblRole);
                prompt.Controls.Add(cbRole);
                prompt.Controls.Add(lblTel);
                prompt.Controls.Add(txtTel);
                prompt.Controls.Add(lblDoc);
                prompt.Controls.Add(txtDoc);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text) || string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
                    {
                        MessageBox.Show("Debe completar los campos obligatorios: Nombre, Usuario y Correo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int roleId = 1;
                    if (cbRole.SelectedItem is KeyValuePair<int, string> kvp)
                    {
                        roleId = kvp.Key;
                    }

                    user.FullName = txtN.Text.Trim();
                    user.Username = txtUser.Text.Trim();
                    user.Email = txtEmail.Text.Trim();
                    user.RoleId = roleId;
                    user.Phone = txtTel.Text.Trim();
                    user.DocumentNumber = txtDoc.Text.Trim();

                    if (configData.UpdateUser(user, !string.IsNullOrWhiteSpace(txtPass.Text) ? txtPass.Text : null))
                    {
                        MessageBox.Show("Usuario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || !(dgvUsers.CurrentRow.DataBoundItem is SystemUser user))
            {
                MessageBox.Show("Por favor seleccione un usuario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (user.IsActive)
            {
                var confirm = MessageBox.Show($"¿Está seguro de desactivar al usuario '{user.Username}' ({user.FullName})?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (configData.SetActiveUser(user.Id, false))
                    {
                        MessageBox.Show("Usuario desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                var confirm = MessageBox.Show($"¿Desea activar al usuario '{user.Username}' ({user.FullName})?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (configData.SetActiveUser(user.Id, true))
                    {
                        MessageBox.Show("Usuario activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
