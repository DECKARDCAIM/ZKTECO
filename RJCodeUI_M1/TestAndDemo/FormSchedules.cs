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
    public partial class FormSchedules : RJForms.RJChildForm
    {
        private readonly MaintenanceData maintenanceData = new MaintenanceData();
        private bool isInitializing = true;

        public FormSchedules()
        {
            InitializeComponent();
        }

        private void FormSchedules_Load(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            isInitializing = false;
            LoadSchedulesData();
        }

        private void LoadSchedulesData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string status = cbStatus.SelectedItem?.ToString();

                var list = maintenanceData.GetSchedules(search, status);
                dgvSchedules.DataSource = null;
                dgvSchedules.DataSource = list;

                ConfigureGridColumns();
                UpdateActiveButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar horarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvSchedules.Columns.Count == 0) return;

            // 1. ID
            if (dgvSchedules.Columns["Id"] != null)
            {
                dgvSchedules.Columns["Id"].HeaderText = "ID";
                dgvSchedules.Columns["Id"].DisplayIndex = 0;
                dgvSchedules.Columns["Id"].Width = 45;
                dgvSchedules.Columns["Id"].Visible = true;
            }

            // 2. NOMBRE DEL HORARIO
            if (dgvSchedules.Columns["Name"] != null)
            {
                dgvSchedules.Columns["Name"].HeaderText = "NOMBRE DEL HORARIO";
                dgvSchedules.Columns["Name"].DisplayIndex = 1;
                dgvSchedules.Columns["Name"].FillWeight = 150;
                dgvSchedules.Columns["Name"].Visible = true;
            }

            // 3. HORA ENTRADA
            if (dgvSchedules.Columns["CheckInTime"] != null)
            {
                dgvSchedules.Columns["CheckInTime"].HeaderText = "HORA ENTRADA";
                dgvSchedules.Columns["CheckInTime"].DisplayIndex = 2;
                dgvSchedules.Columns["CheckInTime"].FillWeight = 90;
                dgvSchedules.Columns["CheckInTime"].Visible = true;
            }

            // 4. HORA SALIDA
            if (dgvSchedules.Columns["CheckOutTime"] != null)
            {
                dgvSchedules.Columns["CheckOutTime"].HeaderText = "HORA SALIDA";
                dgvSchedules.Columns["CheckOutTime"].DisplayIndex = 3;
                dgvSchedules.Columns["CheckOutTime"].FillWeight = 90;
                dgvSchedules.Columns["CheckOutTime"].Visible = true;
            }

            // 5. TOLERANCIA
            if (dgvSchedules.Columns["ToleranceMin"] != null)
            {
                dgvSchedules.Columns["ToleranceMin"].HeaderText = "TOLERANCIA (MIN)";
                dgvSchedules.Columns["ToleranceMin"].DisplayIndex = 4;
                dgvSchedules.Columns["ToleranceMin"].Width = 100;
                dgvSchedules.Columns["ToleranceMin"].Visible = true;
            }

            // 6. DURACIÓN
            if (dgvSchedules.Columns["DurationText"] != null)
            {
                dgvSchedules.Columns["DurationText"].HeaderText = "DURACIÓN";
                dgvSchedules.Columns["DurationText"].DisplayIndex = 5;
                dgvSchedules.Columns["DurationText"].FillWeight = 95;
                dgvSchedules.Columns["DurationText"].Visible = true;
            }

            // 7. TIPO HORARIO
            if (dgvSchedules.Columns["ScheduleType"] != null)
            {
                dgvSchedules.Columns["ScheduleType"].HeaderText = "TIPO HORARIO";
                dgvSchedules.Columns["ScheduleType"].DisplayIndex = 6;
                dgvSchedules.Columns["ScheduleType"].FillWeight = 95;
                dgvSchedules.Columns["ScheduleType"].Visible = true;
            }

            // 8. ESTADO
            if (dgvSchedules.Columns["ActiveText"] != null)
            {
                dgvSchedules.Columns["ActiveText"].HeaderText = "ESTADO";
                dgvSchedules.Columns["ActiveText"].DisplayIndex = 7;
                dgvSchedules.Columns["ActiveText"].Width = 75;
                dgvSchedules.Columns["ActiveText"].Visible = true;
            }

            // Ocultar propiedades internas
            if (dgvSchedules.Columns["DurationMin"] != null) dgvSchedules.Columns["DurationMin"].Visible = false;
            if (dgvSchedules.Columns["IsActive"] != null) dgvSchedules.Columns["IsActive"].Visible = false;
        }

        private void UpdateActiveButtonState()
        {
            string selectedStatus = cbStatus.SelectedItem?.ToString();
            bool isInactiveFilter = (selectedStatus == "Inactivos");

            bool isSelectedInactive = false;
            if (dgvSchedules.CurrentRow != null && dgvSchedules.CurrentRow.DataBoundItem is Schedule sched)
            {
                isSelectedInactive = !sched.IsActive;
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

        private void dgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActiveButtonState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSchedulesData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadSchedulesData();
        }

        private void cbStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedulesData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedulesData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 360;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Horario";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 15, Text = "Nombre del Horario:", Width = 350, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 35, Width = 350, Font = new Font("Verdana", 9.5f) };

                var lblIn = new Label() { Left = 25, Top = 70, Text = "Hora de Entrada (HH:mm):", Width = 170, Font = new Font("Verdana", 9) };
                var txtIn = new TextBox() { Left = 25, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f), Text = "07:00" };

                var lblOut = new Label() { Left = 205, Top = 70, Text = "Hora de Salida (HH:mm):", Width = 170, Font = new Font("Verdana", 9) };
                var txtOut = new TextBox() { Left = 205, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f), Text = "15:30" };

                var lblTol = new Label() { Left = 25, Top = 125, Text = "Tolerancia Entrada (min):", Width = 170, Font = new Font("Verdana", 9) };
                var txtTol = new TextBox() { Left = 25, Top = 145, Width = 170, Font = new Font("Verdana", 9.5f), Text = "15" };

                var lblDur = new Label() { Left = 205, Top = 125, Text = "Duración Jornada (min):", Width = 170, Font = new Font("Verdana", 9) };
                var txtDur = new TextBox() { Left = 205, Top = 145, Width = 170, Font = new Font("Verdana", 9.5f), Text = "480" };

                var lblType = new Label() { Left = 25, Top = 180, Text = "Tipo de Horario:", Width = 350, Font = new Font("Verdana", 9) };
                var txtType = new TextBox() { Left = 25, Top = 200, Width = 350, Font = new Font("Verdana", 9.5f), Text = "Regular" };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 260, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 260, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblIn);
                prompt.Controls.Add(txtIn);
                prompt.Controls.Add(lblOut);
                prompt.Controls.Add(txtOut);
                prompt.Controls.Add(lblTol);
                prompt.Controls.Add(txtTol);
                prompt.Controls.Add(lblDur);
                prompt.Controls.Add(txtDur);
                prompt.Controls.Add(lblType);
                prompt.Controls.Add(txtType);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del horario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int tol = 15;
                    int.TryParse(txtTol.Text, out tol);
                    int dur = 480;
                    int.TryParse(txtDur.Text, out dur);

                    var newSched = new Schedule
                    {
                        Name = txtN.Text.Trim(),
                        CheckInTime = txtIn.Text.Trim(),
                        CheckOutTime = txtOut.Text.Trim(),
                        ToleranceMin = tol,
                        DurationMin = dur,
                        ScheduleType = txtType.Text.Trim(),
                        IsActive = true
                    };

                    if (maintenanceData.InsertSchedule(newSched))
                    {
                        MessageBox.Show("Horario registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedulesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el horario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.CurrentRow == null || !(dgvSchedules.CurrentRow.DataBoundItem is Schedule sched))
            {
                MessageBox.Show("Por favor seleccione un horario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 360;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Horario";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblN = new Label() { Left = 25, Top = 15, Text = "Nombre del Horario:", Width = 350, Font = new Font("Verdana", 9) };
                var txtN = new TextBox() { Left = 25, Top = 35, Width = 350, Font = new Font("Verdana", 9.5f), Text = sched.Name };

                var lblIn = new Label() { Left = 25, Top = 70, Text = "Hora de Entrada (HH:mm):", Width = 170, Font = new Font("Verdana", 9) };
                var txtIn = new TextBox() { Left = 25, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f), Text = sched.CheckInTime };

                var lblOut = new Label() { Left = 205, Top = 70, Text = "Hora de Salida (HH:mm):", Width = 170, Font = new Font("Verdana", 9) };
                var txtOut = new TextBox() { Left = 205, Top = 90, Width = 170, Font = new Font("Verdana", 9.5f), Text = sched.CheckOutTime };

                var lblTol = new Label() { Left = 25, Top = 125, Text = "Tolerancia Entrada (min):", Width = 170, Font = new Font("Verdana", 9) };
                var txtTol = new TextBox() { Left = 25, Top = 145, Width = 170, Font = new Font("Verdana", 9.5f), Text = sched.ToleranceMin.ToString() };

                var lblDur = new Label() { Left = 205, Top = 125, Text = "Duración Jornada (min):", Width = 170, Font = new Font("Verdana", 9) };
                var txtDur = new TextBox() { Left = 205, Top = 145, Width = 170, Font = new Font("Verdana", 9.5f), Text = sched.DurationMin.ToString() };

                var lblType = new Label() { Left = 25, Top = 180, Text = "Tipo de Horario:", Width = 350, Font = new Font("Verdana", 9) };
                var txtType = new TextBox() { Left = 25, Top = 200, Width = 350, Font = new Font("Verdana", 9.5f), Text = sched.ScheduleType };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 260, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 260, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblN);
                prompt.Controls.Add(txtN);
                prompt.Controls.Add(lblIn);
                prompt.Controls.Add(txtIn);
                prompt.Controls.Add(lblOut);
                prompt.Controls.Add(txtOut);
                prompt.Controls.Add(lblTol);
                prompt.Controls.Add(txtTol);
                prompt.Controls.Add(lblDur);
                prompt.Controls.Add(txtDur);
                prompt.Controls.Add(lblType);
                prompt.Controls.Add(txtType);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtN.Text))
                    {
                        MessageBox.Show("Debe ingresar el nombre del horario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int tol = 15;
                    int.TryParse(txtTol.Text, out tol);
                    int dur = 480;
                    int.TryParse(txtDur.Text, out dur);

                    sched.Name = txtN.Text.Trim();
                    sched.CheckInTime = txtIn.Text.Trim();
                    sched.CheckOutTime = txtOut.Text.Trim();
                    sched.ToleranceMin = tol;
                    sched.DurationMin = dur;
                    sched.ScheduleType = txtType.Text.Trim();

                    if (maintenanceData.UpdateSchedule(sched))
                    {
                        MessageBox.Show("Horario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedulesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el horario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.CurrentRow == null || !(dgvSchedules.CurrentRow.DataBoundItem is Schedule sched))
            {
                MessageBox.Show("Por favor seleccione un horario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (sched.IsActive)
            {
                var confirm = MessageBox.Show($"¿Está seguro de desactivar el horario '{sched.Name}'?",
                    "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (maintenanceData.SetActiveSchedule(sched.Id, false))
                    {
                        MessageBox.Show("Horario desactivado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedulesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo desactivar el horario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                var confirm = MessageBox.Show($"¿Desea activar el horario '{sched.Name}'?",
                    "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (maintenanceData.SetActiveSchedule(sched.Id, true))
                    {
                        MessageBox.Show("Horario activado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedulesData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo activar el horario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
