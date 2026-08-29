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
    public partial class FormBiometricUsers : RJForms.RJChildForm
    {
        private readonly ConfigData configData = new ConfigData();
        private readonly EmployeeData employeeData = new EmployeeData();
        private bool isInitializing = true;

        public FormBiometricUsers()
        {
            InitializeComponent();
        }

        private void FormBiometricUsers_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadBiometricUsersData();
        }

        private void LoadBiometricUsersData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = configData.GetBiometricUsers(search, status);
                dgvBiometricUsers.DataSource = null;
                dgvBiometricUsers.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios de biométricos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvBiometricUsers.Columns.Count == 0) return;

            // 1. PIN / ID RELOJ
            if (dgvBiometricUsers.Columns["BiometricPin"] != null)
            {
                dgvBiometricUsers.Columns["BiometricPin"].HeaderText = "PIN / ID RELOJ";
                dgvBiometricUsers.Columns["BiometricPin"].DisplayIndex = 0;
                dgvBiometricUsers.Columns["BiometricPin"].Width = 100;
                dgvBiometricUsers.Columns["BiometricPin"].Visible = true;
            }

            // 2. NOMBRE DEL USUARIO
            if (dgvBiometricUsers.Columns["FullName"] != null)
            {
                dgvBiometricUsers.Columns["FullName"].HeaderText = "NOMBRE COMPLETO";
                dgvBiometricUsers.Columns["FullName"].DisplayIndex = 1;
                dgvBiometricUsers.Columns["FullName"].FillWeight = 160;
                dgvBiometricUsers.Columns["FullName"].Visible = true;
            }

            // 3. DEPARTAMENTO
            if (dgvBiometricUsers.Columns["Department"] != null)
            {
                dgvBiometricUsers.Columns["Department"].HeaderText = "DEPARTAMENTO";
                dgvBiometricUsers.Columns["Department"].DisplayIndex = 2;
                dgvBiometricUsers.Columns["Department"].FillWeight = 130;
                dgvBiometricUsers.Columns["Department"].Visible = true;
            }

            // 4. PRIVILEGIO EN RELOJ
            if (dgvBiometricUsers.Columns["Privilege"] != null)
            {
                dgvBiometricUsers.Columns["Privilege"].HeaderText = "PRIVILEGIO";
                dgvBiometricUsers.Columns["Privilege"].DisplayIndex = 3;
                dgvBiometricUsers.Columns["Privilege"].FillWeight = 100;
                dgvBiometricUsers.Columns["Privilege"].Visible = true;
            }

            // 5. TARJETA / DPI
            if (dgvBiometricUsers.Columns["DocumentNumber"] != null)
            {
                dgvBiometricUsers.Columns["DocumentNumber"].HeaderText = "DPI / TARJETA";
                dgvBiometricUsers.Columns["DocumentNumber"].DisplayIndex = 4;
                dgvBiometricUsers.Columns["DocumentNumber"].FillWeight = 100;
                dgvBiometricUsers.Columns["DocumentNumber"].Visible = true;
            }

            // 6. ESTADO
            if (dgvBiometricUsers.Columns["ActiveText"] != null)
            {
                dgvBiometricUsers.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvBiometricUsers.Columns["ActiveText"].DisplayIndex = 5;
                dgvBiometricUsers.Columns["ActiveText"].Width = 90;
                dgvBiometricUsers.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades internas
            if (dgvBiometricUsers.Columns["Id"] != null) dgvBiometricUsers.Columns["Id"].Visible = false;
            if (dgvBiometricUsers.Columns["Position"] != null) dgvBiometricUsers.Columns["Position"].Visible = false;
            if (dgvBiometricUsers.Columns["IsEnabled"] != null) dgvBiometricUsers.Columns["IsEnabled"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Deshabilitados");

            bool isSelectedInactive = false;
            if (dgvBiometricUsers.CurrentRow != null && dgvBiometricUsers.CurrentRow.DataBoundItem is BiometricUser bioUser)
            {
                isSelectedInactive = !bioUser.IsEnabled;
            }

            if (isInactiveFilter || isSelectedInactive)
            {
                btnToggleActive.Text = "Habilitar";
                btnToggleActive.IconChar = IconChar.Check;
                btnToggleActive.BackColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.BorderColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(55, 159, 113);
                btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 149, 106);
                btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 139, 99);
            }
            else
            {
                btnToggleActive.Text = "Deshabilitar";
                btnToggleActive.IconChar = IconChar.TrashAlt;
                btnToggleActive.BackColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(234, 79, 82);
                btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 74, 77);
                btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(205, 69, 72);
            }
        }

        private void dgvBiometricUsers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBiometricUsersData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadBiometricUsersData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBiometricUsersData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBiometricUsersData();
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvBiometricUsers.CurrentRow == null || !(dgvBiometricUsers.CurrentRow.DataBoundItem is BiometricUser bioUser))
            {
                MessageBox.Show("Por favor seleccione un usuario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (bioUser.IsEnabled)
            {
                var confirm = MessageBox.Show($"¿Está seguro de deshabilitar al usuario '{bioUser.FullName}' (PIN: {bioUser.BiometricPin}) en los relojes biométricos?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (employeeData.SetActive(bioUser.Id, false))
                    {
                        MessageBox.Show("Usuario deshabilitado en biométricos exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo deshabilitar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                var confirm = MessageBox.Show($"¿Desea habilitar al usuario '{bioUser.FullName}' (PIN: {bioUser.BiometricPin}) en los relojes biométricos?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (employeeData.SetActive(bioUser.Id, true))
                    {
                        MessageBox.Show("Usuario habilitado en biométricos exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricUsersData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo habilitar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
