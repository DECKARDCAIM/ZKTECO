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
    public partial class FormBiometrics : RJForms.RJChildForm
    {
        private readonly BiometricData biometricData = new BiometricData();
        private bool isInitializing = true;

        public FormBiometrics()
        {
            InitializeComponent();
        }

        private void FormBiometrics_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadBiometricsData();
        }

        private void LoadBiometricsData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = biometricData.GetBiometrics(search, status);
                dgvBiometrics.DataSource = null;
                dgvBiometrics.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar biométricos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvBiometrics.Columns.Count == 0) return;

            // 1. ID
            if (dgvBiometrics.Columns["Id"] != null)
            {
                dgvBiometrics.Columns["Id"].HeaderText = "ID";
                dgvBiometrics.Columns["Id"].DisplayIndex = 0;
                dgvBiometrics.Columns["Id"].Width = 45;
                dgvBiometrics.Columns["Id"].Visible = true;
            }

            // 2. NOMBRE DEL DISPOSITIVO
            if (dgvBiometrics.Columns["Name"] != null)
            {
                dgvBiometrics.Columns["Name"].HeaderText = "NOMBRE DEL DISPOSITIVO";
                dgvBiometrics.Columns["Name"].DisplayIndex = 1;
                dgvBiometrics.Columns["Name"].FillWeight = 140;
                dgvBiometrics.Columns["Name"].Visible = true;
            }

            // 3. DIRECCIÓN IP
            if (dgvBiometrics.Columns["IpAddress"] != null)
            {
                dgvBiometrics.Columns["IpAddress"].HeaderText = "DIRECCIÓN IP";
                dgvBiometrics.Columns["IpAddress"].DisplayIndex = 2;
                dgvBiometrics.Columns["IpAddress"].FillWeight = 100;
                dgvBiometrics.Columns["IpAddress"].Visible = true;
            }

            // 4. PUERTO
            if (dgvBiometrics.Columns["Port"] != null)
            {
                dgvBiometrics.Columns["Port"].HeaderText = "PUERTO";
                dgvBiometrics.Columns["Port"].DisplayIndex = 3;
                dgvBiometrics.Columns["Port"].Width = 65;
                dgvBiometrics.Columns["Port"].Visible = true;
            }

            // 5. UBICACIÓN
            if (dgvBiometrics.Columns["Location"] != null)
            {
                dgvBiometrics.Columns["Location"].HeaderText = "UBICACIÓN";
                dgvBiometrics.Columns["Location"].DisplayIndex = 4;
                dgvBiometrics.Columns["Location"].FillWeight = 120;
                dgvBiometrics.Columns["Location"].Visible = true;
            }

            // 6. CONEXIÓN
            if (dgvBiometrics.Columns["ConnectionStatus"] != null)
            {
                dgvBiometrics.Columns["ConnectionStatus"].HeaderText = "CONEXIÓN";
                dgvBiometrics.Columns["ConnectionStatus"].DisplayIndex = 5;
                dgvBiometrics.Columns["ConnectionStatus"].FillWeight = 90;
                dgvBiometrics.Columns["ConnectionStatus"].Visible = true;
            }

            // 7. MARCACIONES
            if (dgvBiometrics.Columns["TotalPunches"] != null)
            {
                dgvBiometrics.Columns["TotalPunches"].HeaderText = "MARCACIONES";
                dgvBiometrics.Columns["TotalPunches"].DisplayIndex = 6;
                dgvBiometrics.Columns["TotalPunches"].DefaultCellStyle.Format = "N0";
                dgvBiometrics.Columns["TotalPunches"].FillWeight = 95;
                dgvBiometrics.Columns["TotalPunches"].Visible = true;
            }

            // 8. ESTADO
            if (dgvBiometrics.Columns["ActiveText"] != null)
            {
                dgvBiometrics.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvBiometrics.Columns["ActiveText"].DisplayIndex = 7;
                dgvBiometrics.Columns["ActiveText"].Width = 75;
                dgvBiometrics.Columns["ActiveText"].Visible = true;
            }

            // Ocultar Modelo, Número de Serie y propiedades internas
            if (dgvBiometrics.Columns["Model"] != null) dgvBiometrics.Columns["Model"].Visible = false;
            if (dgvBiometrics.Columns["SerialNumber"] != null) dgvBiometrics.Columns["SerialNumber"].Visible = false;
            if (dgvBiometrics.Columns["CommKey"] != null) dgvBiometrics.Columns["CommKey"].Visible = false;
            if (dgvBiometrics.Columns["LastSync"] != null) dgvBiometrics.Columns["LastSync"].Visible = false;
            if (dgvBiometrics.Columns["IsActive"] != null) dgvBiometrics.Columns["IsActive"].Visible = false;
            if (dgvBiometrics.Columns["LastSyncText"] != null) dgvBiometrics.Columns["LastSyncText"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (dgvBiometrics.CurrentRow != null && dgvBiometrics.CurrentRow.DataBoundItem is BiometricDevice device)
            {
                isSelectedInactive = !device.IsActive;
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

        private void dgvBiometrics_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBiometricsData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadBiometricsData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBiometricsData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBiometricsData();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (dgvBiometrics.CurrentRow == null || !(dgvBiometrics.CurrentRow.DataBoundItem is BiometricDevice device))
            {
                MessageBox.Show("Por favor seleccione un dispositivo biométrico de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            bool isConnected = biometricData.TestConnection(device.Id, device.IpAddress, device.Port);
            Cursor.Current = Cursors.Default;

            if (isConnected)
            {
                MessageBox.Show($"¡Conexión exitosa con el terminal '{device.Name}' ({device.IpAddress}:{device.Port})!",
                    "Conexión Establecida", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No se pudo conectar con el terminal '{device.Name}' en {device.IpAddress}:{device.Port}.\nVerifique que el dispositivo esté encendido y accesible en la red.",
                    "Fallo de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LoadBiometricsData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            // Diálogo modal para registrar nuevo biométrico con los campos solicitados
            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 330;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Dispositivo Biométrico";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 20, Text = "Nombre del Reloj:", Width = 350, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 42, Width = 350, Font = new Font("Verdana", 9.5f) };

                var lblIp = new Label() { Left = 25, Top = 78, Text = "Dirección IP:", Width = 220, Font = new Font("Verdana", 9) };
                var txtIp = new TextBox() { Left = 25, Top = 100, Width = 220, Font = new Font("Verdana", 9.5f), Text = "192.168.1." };

                var lblPort = new Label() { Left = 260, Top = 78, Text = "Puerto:", Width = 115, Font = new Font("Verdana", 9) };
                var txtPort = new TextBox() { Left = 260, Top = 100, Width = 115, Font = new Font("Verdana", 9.5f), Text = "4370" };

                var lblLoc = new Label() { Left = 25, Top = 138, Text = "Ubicación:", Width = 350, Font = new Font("Verdana", 9) };
                var txtLoc = new TextBox() { Left = 25, Top = 160, Width = 350, Font = new Font("Verdana", 9.5f) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 225, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 225, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblIp);
                prompt.Controls.Add(txtIp);
                prompt.Controls.Add(lblPort);
                prompt.Controls.Add(txtPort);
                prompt.Controls.Add(lblLoc);
                prompt.Controls.Add(txtLoc);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text) || string.IsNullOrWhiteSpace(txtIp.Text))
                    {
                        MessageBox.Show("Debe ingresar el Nombre del Reloj y su Dirección IP.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int port = 4370;
                    int.TryParse(txtPort.Text, out port);

                    var newDev = new BiometricDevice
                    {
                        Name = txtN.Text.Trim(),
                        IpAddress = txtIp.Text.Trim(),
                        Port = port > 0 ? port : 4370,
                        Location = !string.IsNullOrWhiteSpace(txtLoc.Text) ? txtLoc.Text.Trim() : txtN.Text.Trim(),
                        Model = "ZKTeco Terminal",
                        SerialNumber = "ZK-" + txtIp.Text.Trim().Replace(".", "") + "-" + DateTime.Now.ToString("HHmmss"),
                        CommKey = 0,
                        IsActive = true,
                        ConnectionStatus = "Desconectado"
                    };

                    if (biometricData.Insert(newDev))
                    {
                        MessageBox.Show("Dispositivo biométrico registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el dispositivo biométrico en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBiometrics.CurrentRow == null || !(dgvBiometrics.CurrentRow.DataBoundItem is BiometricDevice device))
            {
                MessageBox.Show("Por favor seleccione un dispositivo biométrico de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Diálogo modal para editar con Modelo y Número de Serie bloqueados
            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 440;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Dispositivo Biométrico";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 15, Text = "Nombre del Reloj:", Width = 350, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 35, Width = 350, Font = new Font("Verdana", 9.5f), Text = device.Name };

                var lblIp = new Label() { Left = 25, Top = 70, Text = "Dirección IP:", Width = 220, Font = new Font("Verdana", 9) };
                var txtIp = new TextBox() { Left = 25, Top = 90, Width = 220, Font = new Font("Verdana", 9.5f), Text = device.IpAddress };

                var lblPort = new Label() { Left = 260, Top = 70, Text = "Puerto:", Width = 115, Font = new Font("Verdana", 9) };
                var txtPort = new TextBox() { Left = 260, Top = 90, Width = 115, Font = new Font("Verdana", 9.5f), Text = device.Port.ToString() };

                var lblLoc = new Label() { Left = 25, Top = 125, Text = "Ubicación:", Width = 350, Font = new Font("Verdana", 9) };
                var txtLoc = new TextBox() { Left = 25, Top = 145, Width = 350, Font = new Font("Verdana", 9.5f), Text = device.Location };

                // Campos bloqueados (Modelo y Número de Serie)
                var lblMod = new Label() { Left = 25, Top = 180, Text = "Modelo (Detectado / Bloqueado):", Width = 350, Font = new Font("Verdana", 9, FontStyle.Italic), ForeColor = Color.Gray };
                var txtMod = new TextBox() { Left = 25, Top = 200, Width = 350, Font = new Font("Verdana", 9.5f), Text = !string.IsNullOrWhiteSpace(device.Model) ? device.Model : "No detectado", ReadOnly = true, BackColor = Color.FromArgb(230, 233, 238) };

                var lblSn = new Label() { Left = 25, Top = 235, Text = "Número de Serie (Detectado / Bloqueado):", Width = 350, Font = new Font("Verdana", 9, FontStyle.Italic), ForeColor = Color.Gray };
                var txtSn = new TextBox() { Left = 25, Top = 255, Width = 350, Font = new Font("Verdana", 9.5f), Text = !string.IsNullOrWhiteSpace(device.SerialNumber) ? device.SerialNumber : "No detectado", ReadOnly = true, BackColor = Color.FromArgb(230, 233, 238) };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 330, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 330, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblIp);
                prompt.Controls.Add(txtIp);
                prompt.Controls.Add(lblPort);
                prompt.Controls.Add(txtPort);
                prompt.Controls.Add(lblLoc);
                prompt.Controls.Add(txtLoc);
                prompt.Controls.Add(lblMod);
                prompt.Controls.Add(txtMod);
                prompt.Controls.Add(lblSn);
                prompt.Controls.Add(txtSn);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text) || string.IsNullOrWhiteSpace(txtIp.Text))
                    {
                        MessageBox.Show("Debe ingresar el Nombre del Reloj y su Dirección IP.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int port = 4370;
                    int.TryParse(txtPort.Text, out port);

                    device.Name = txtN.Text.Trim();
                    device.IpAddress = txtIp.Text.Trim();
                    device.Port = port > 0 ? port : 4370;
                    device.Location = txtLoc.Text.Trim();

                    if (biometricData.Update(device))
                    {
                        MessageBox.Show("Dispositivo biométrico actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el dispositivo biométrico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvBiometrics.CurrentRow == null || !(dgvBiometrics.CurrentRow.DataBoundItem is BiometricDevice device))
            {
                MessageBox.Show("Por favor seleccione un dispositivo biométrico de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (device.IsActive)
            {
                // Confirmar Desactivación
                var confirm = MessageBox.Show($"¿Está seguro de desactivar el dispositivo '{device.Name}' ({device.IpAddress})?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (biometricData.SetActive(device.Id, false))
                    {
                        MessageBox.Show("Dispositivo biométrico desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el dispositivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // Confirmar Activación
                var confirm = MessageBox.Show($"¿Desea activar el dispositivo '{device.Name}' ({device.IpAddress})?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (biometricData.SetActive(device.Id, true))
                    {
                        MessageBox.Show("Dispositivo biométrico activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBiometricsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el dispositivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
