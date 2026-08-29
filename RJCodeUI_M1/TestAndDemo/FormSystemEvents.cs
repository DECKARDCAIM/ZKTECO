using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormSystemEvents : RJForms.RJChildForm
    {
        private readonly ConfigData configData = new ConfigData();
        private bool isInitializing = true;

        public FormSystemEvents()
        {
            InitializeComponent();
        }

        private void FormSystemEvents_Load(object sender, EventArgs e)
        {
            cbType.SelectedIndex = 0;
            isInitializing = false;
            LoadLogsData();
        }

        private void LoadLogsData()
        {
            if (isInitializing) return;

            try
            {
                string search = txtSearch.Text?.Trim();
                string type = cbType.SelectedItem?.ToString();

                var list = configData.GetLogs(search, type);
                dgvLogs.DataSource = null;
                dgvLogs.DataSource = list;

                ConfigureGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar eventos del sistema: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvLogs.Columns.Count == 0) return;

            // 1. ID
            if (dgvLogs.Columns["Id"] != null)
            {
                dgvLogs.Columns["Id"].HeaderText = "ID";
                dgvLogs.Columns["Id"].DisplayIndex = 0;
                dgvLogs.Columns["Id"].Width = 50;
                dgvLogs.Columns["Id"].Visible = true;
            }

            // 2. FECHA Y HORA
            if (dgvLogs.Columns["TimestampText"] != null)
            {
                dgvLogs.Columns["TimestampText"].HeaderText = "FECHA Y HORA";
                dgvLogs.Columns["TimestampText"].DisplayIndex = 1;
                dgvLogs.Columns["TimestampText"].FillWeight = 110;
                dgvLogs.Columns["TimestampText"].Visible = true;
            }

            // 3. TIPO
            if (dgvLogs.Columns["EventType"] != null)
            {
                dgvLogs.Columns["EventType"].HeaderText = "TIPO";
                dgvLogs.Columns["EventType"].DisplayIndex = 2;
                dgvLogs.Columns["EventType"].FillWeight = 75;
                dgvLogs.Columns["EventType"].Visible = true;
            }

            // 4. MÓDULO
            if (dgvLogs.Columns["Module"] != null)
            {
                dgvLogs.Columns["Module"].HeaderText = "MÓDULO";
                dgvLogs.Columns["Module"].DisplayIndex = 3;
                dgvLogs.Columns["Module"].FillWeight = 95;
                dgvLogs.Columns["Module"].Visible = true;
            }

            // 5. DETALLE DEL EVENTO
            if (dgvLogs.Columns["Message"] != null)
            {
                dgvLogs.Columns["Message"].HeaderText = "DETALLE DEL EVENTO";
                dgvLogs.Columns["Message"].DisplayIndex = 4;
                dgvLogs.Columns["Message"].FillWeight = 220;
                dgvLogs.Columns["Message"].Visible = true;
            }

            // Ocultar Timestamp raw
            if (dgvLogs.Columns["Timestamp"] != null) dgvLogs.Columns["Timestamp"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLogsData();
        }

        private void txtSearch_onTextChanged(object sender, EventArgs e)
        {
            LoadLogsData();
        }

        private void cbType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLogsData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLogsData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("¿Está seguro de vaciar el historial de eventos del sistema?",
                "Confirmar Limpieza", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                if (configData.ClearLogs())
                {
                    MessageBox.Show("Historial de eventos limpiado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLogsData();
                }
                else
                {
                    MessageBox.Show("No se pudo limpiar el historial.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
