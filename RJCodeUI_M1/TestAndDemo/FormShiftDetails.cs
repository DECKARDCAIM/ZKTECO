using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormShiftDetails : RJForms.RJChildForm
    {
        private readonly MaintenanceData maintenanceData = new MaintenanceData();
        private bool isInitializing = true;

        public FormShiftDetails()
        {
            InitializeComponent();
        }

        private void FormShiftDetails_Load(object sender, EventArgs e)
        {
            isInitializing = false;
            LoadShiftDetailsData();
        }

        private void LoadShiftDetailsData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();

                var list = maintenanceData.GetShiftDetails(search);
                dgvShiftDetails.DataSource = null;
                dgvShiftDetails.DataSource = list;

                ConfigureGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de turnos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvShiftDetails.Columns.Count == 0) return;

            // 1. ID
            if (dgvShiftDetails.Columns["Id"] != null)
            {
                dgvShiftDetails.Columns["Id"].HeaderText = "ID";
                dgvShiftDetails.Columns["Id"].DisplayIndex = 0;
                dgvShiftDetails.Columns["Id"].Width = 45;
                dgvShiftDetails.Columns["Id"].Visible = true;
            }

            // 2. TURNO
            if (dgvShiftDetails.Columns["ShiftName"] != null)
            {
                dgvShiftDetails.Columns["ShiftName"].HeaderText = "TURNO";
                dgvShiftDetails.Columns["ShiftName"].DisplayIndex = 1;
                dgvShiftDetails.Columns["ShiftName"].FillWeight = 110;
                dgvShiftDetails.Columns["ShiftName"].Visible = true;
            }

            // 3. DÍA DE LA SEMANA
            if (dgvShiftDetails.Columns["DayName"] != null)
            {
                dgvShiftDetails.Columns["DayName"].HeaderText = "DÍA DE LA SEMANA";
                dgvShiftDetails.Columns["DayName"].DisplayIndex = 2;
                dgvShiftDetails.Columns["DayName"].FillWeight = 120;
                dgvShiftDetails.Columns["DayName"].Visible = true;
            }

            // 4. HORARIO ASIGNADO
            if (dgvShiftDetails.Columns["ScheduleName"] != null)
            {
                dgvShiftDetails.Columns["ScheduleName"].HeaderText = "HORARIO ASIGNADO";
                dgvShiftDetails.Columns["ScheduleName"].DisplayIndex = 3;
                dgvShiftDetails.Columns["ScheduleName"].FillWeight = 160;
                dgvShiftDetails.Columns["ScheduleName"].Visible = true;
            }

            // 5. HORA ENTRADA
            if (dgvShiftDetails.Columns["CheckInTime"] != null)
            {
                dgvShiftDetails.Columns["CheckInTime"].HeaderText = "HORA ENTRADA";
                dgvShiftDetails.Columns["CheckInTime"].DisplayIndex = 4;
                dgvShiftDetails.Columns["CheckInTime"].FillWeight = 95;
                dgvShiftDetails.Columns["CheckInTime"].Visible = true;
            }

            // 6. HORA SALIDA
            if (dgvShiftDetails.Columns["CheckOutTime"] != null)
            {
                dgvShiftDetails.Columns["CheckOutTime"].HeaderText = "HORA SALIDA";
                dgvShiftDetails.Columns["CheckOutTime"].DisplayIndex = 5;
                dgvShiftDetails.Columns["CheckOutTime"].FillWeight = 95;
                dgvShiftDetails.Columns["CheckOutTime"].Visible = true;
            }

            // Ocultar propiedades internas
            if (dgvShiftDetails.Columns["ShiftId"] != null) dgvShiftDetails.Columns["ShiftId"].Visible = false;
            if (dgvShiftDetails.Columns["DayIndex"] != null) dgvShiftDetails.Columns["DayIndex"].Visible = false;
            if (dgvShiftDetails.Columns["ScheduleId"] != null) dgvShiftDetails.Columns["ScheduleId"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadShiftDetailsData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadShiftDetailsData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadShiftDetailsData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            var schedules = maintenanceData.GetSchedules(null, "Activos");

            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 350;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Nuevo Detalle de Turno";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblDay = new Label() { Left = 25, Top = 15, Text = "Día de la Semana:", Width = 350, Font = new Font("Verdana", 9) };
                var cbDay = new ComboBox() { Left = 25, Top = 35, Width = 350, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                cbDay.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
                cbDay.SelectedIndex = 0;

                var lblSched = new Label() { Left = 25, Top = 75, Text = "Horario Asignado:", Width = 350, Font = new Font("Verdana", 9) };
                var cbSched = new ComboBox() { Left = 25, Top = 95, Width = 350, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (var s in schedules)
                {
                    cbSched.Items.Add(new KeyValuePair<int, string>(s.Id, $"{s.Name} ({s.CheckInTime} - {s.CheckOutTime})"));
                }
                cbSched.DisplayMember = "Value";
                cbSched.ValueMember = "Key";
                if (cbSched.Items.Count > 0) cbSched.SelectedIndex = 0;

                var lblIn = new Label() { Left = 25, Top = 135, Text = "Hora Entrada:", Width = 170, Font = new Font("Verdana", 9) };
                var txtIn = new TextBox() { Left = 25, Top = 155, Width = 170, Font = new Font("Verdana", 9.5f), Text = "07:00" };

                var lblOut = new Label() { Left = 205, Top = 135, Text = "Hora Salida:", Width = 170, Font = new Font("Verdana", 9) };
                var txtOut = new TextBox() { Left = 205, Top = 155, Width = 170, Font = new Font("Verdana", 9.5f), Text = "15:30" };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 245, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(55, 159, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 245, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblDay);
                prompt.Controls.Add(cbDay);
                prompt.Controls.Add(lblSched);
                prompt.Controls.Add(cbSched);
                prompt.Controls.Add(lblIn);
                prompt.Controls.Add(txtIn);
                prompt.Controls.Add(lblOut);
                prompt.Controls.Add(txtOut);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    int dayIdx = cbDay.SelectedIndex == 6 ? 0 : cbDay.SelectedIndex + 1;
                    int? schedId = null;
                    if (cbSched.SelectedItem is KeyValuePair<int, string> kvp)
                    {
                        schedId = kvp.Key;
                    }

                    var detail = new ShiftDetail
                    {
                        ShiftId = 1,
                        DayIndex = dayIdx,
                        ScheduleId = schedId,
                        CheckInTime = txtIn.Text.Trim(),
                        CheckOutTime = txtOut.Text.Trim()
                    };

                    if (maintenanceData.InsertShiftDetail(detail))
                    {
                        MessageBox.Show("Detalle de turno registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadShiftDetailsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el detalle de turno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvShiftDetails.CurrentRow == null || !(dgvShiftDetails.CurrentRow.DataBoundItem is ShiftDetail detail))
            {
                MessageBox.Show("Por favor seleccione un detalle de turno de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var schedules = maintenanceData.GetSchedules(null, "Activos");

            using (var prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 350;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Editar Detalle de Turno";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblDay = new Label() { Left = 25, Top = 15, Text = "Día de la Semana:", Width = 350, Font = new Font("Verdana", 9) };
                var cbDay = new ComboBox() { Left = 25, Top = 35, Width = 350, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                cbDay.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
                cbDay.SelectedIndex = detail.DayIndex == 0 ? 6 : detail.DayIndex - 1;

                var lblSched = new Label() { Left = 25, Top = 75, Text = "Horario Asignado:", Width = 350, Font = new Font("Verdana", 9) };
                var cbSched = new ComboBox() { Left = 25, Top = 95, Width = 350, Font = new Font("Verdana", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
                int selectedIdx = -1;
                int count = 0;
                foreach (var s in schedules)
                {
                    cbSched.Items.Add(new KeyValuePair<int, string>(s.Id, $"{s.Name} ({s.CheckInTime} - {s.CheckOutTime})"));
                    if (detail.ScheduleId.HasValue && detail.ScheduleId.Value == s.Id)
                    {
                        selectedIdx = count;
                    }
                    count++;
                }
                cbSched.DisplayMember = "Value";
                cbSched.ValueMember = "Key";
                if (selectedIdx >= 0) cbSched.SelectedIndex = selectedIdx;
                else if (cbSched.Items.Count > 0) cbSched.SelectedIndex = 0;

                var lblIn = new Label() { Left = 25, Top = 135, Text = "Hora Entrada:", Width = 170, Font = new Font("Verdana", 9) };
                var txtIn = new TextBox() { Left = 25, Top = 155, Width = 170, Font = new Font("Verdana", 9.5f), Text = detail.CheckInTime };

                var lblOut = new Label() { Left = 205, Top = 135, Text = "Hora Salida:", Width = 170, Font = new Font("Verdana", 9) };
                var txtOut = new TextBox() { Left = 205, Top = 155, Width = 170, Font = new Font("Verdana", 9.5f), Text = detail.CheckOutTime };

                var btnConfirm = new Button() { Text = "Guardar", Left = 175, Width = 95, Height = 34, Top = 245, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(83, 97, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 95, Height = 34, Top = 245, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(234, 79, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblDay);
                prompt.Controls.Add(cbDay);
                prompt.Controls.Add(lblSched);
                prompt.Controls.Add(cbSched);
                prompt.Controls.Add(lblIn);
                prompt.Controls.Add(txtIn);
                prompt.Controls.Add(lblOut);
                prompt.Controls.Add(txtOut);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    int dayIdx = cbDay.SelectedIndex == 6 ? 0 : cbDay.SelectedIndex + 1;
                    int? schedId = null;
                    if (cbSched.SelectedItem is KeyValuePair<int, string> kvp)
                    {
                        schedId = kvp.Key;
                    }

                    detail.DayIndex = dayIdx;
                    detail.ScheduleId = schedId;
                    detail.CheckInTime = txtIn.Text.Trim();
                    detail.CheckOutTime = txtOut.Text.Trim();

                    if (maintenanceData.UpdateShiftDetail(detail))
                    {
                        MessageBox.Show("Detalle de turno actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadShiftDetailsData();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el detalle de turno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvShiftDetails.CurrentRow == null || !(dgvShiftDetails.CurrentRow.DataBoundItem is ShiftDetail detail))
            {
                MessageBox.Show("Por favor seleccione un detalle de turno de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"¿Está seguro de eliminar el registro de '{detail.DayName}' ({detail.ScheduleName})?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (maintenanceData.DeleteShiftDetail(detail.Id))
                {
                    MessageBox.Show("Detalle de turno eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadShiftDetailsData();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el detalle de turno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
