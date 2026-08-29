using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormDashboard : RJForms.RJChildForm
    {
        private readonly DashboardData dashboardData = new DashboardData();
        private bool isInitializing = true;

        public FormDashboard()
        {
            InitializeComponent();
            InitializeDashboardControls();
        }

        private void InitializeDashboardControls()
        {
            try
            {
                // Cargar lista de departamentos para filtro
                var departments = dashboardData.GetDepartmentsForFilter();
                cbCategory.DataSource = departments;
                cbCategory.DisplayMember = "Name";
                cbCategory.SelectedIndex = 0;

                // Seleccionar período inicial (Todo el Historial)
                cbPeriod.SelectedIndex = 0;

                // Suscribir eventos de cambio de filtros
                cbPeriod.OnSelectedIndexChanged += Filters_SelectedIndexChanged;
                cbCategory.OnSelectedIndexChanged += Filters_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error initializing dashboard controls: " + ex.Message);
            }
            finally
            {
                isInitializing = false;
            }
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void Filters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                int periodIndex = cbPeriod.SelectedIndex >= 0 ? cbPeriod.SelectedIndex : 0;
                int departmentId = 0;

                if (cbCategory.SelectedItem is DepartmentFilterItem selectedDept)
                {
                    departmentId = selectedDept.Id;
                }

                // Obtener métricas desde PostgreSQL
                var metrics = dashboardData.GetDashboardMetrics(periodIndex, departmentId);

                // Actualizar Tarjetas KPI
                lblNumberSales.Text = metrics.TotalEmployees.ToString("N0");
                lblRevenue.Text = metrics.TotalPunches.ToString("N0");
                lblProfit.Text = metrics.MonthPunches.ToString("N0");
                lblCost.Text = metrics.TotalDevices.ToString("N0");
                lblNumberCustomers.Text = metrics.TotalDepartments.ToString("N0");

                // Actualizar Gráfico 1: Tendencia de Marcaciones (Área)
                chartRevenue.Series[0].Points.Clear();
                if (metrics.AttendanceTrendList != null && metrics.AttendanceTrendList.Count > 0)
                {
                    chartRevenue.Series[0].Points.DataBind(metrics.AttendanceTrendList, "Category", "Value", "");
                }

                // Actualizar Gráfico 2: Marcaciones por Biométrico (Dona)
                chartSalesByCategory.Series[0].Points.Clear();
                if (metrics.PunchesByDeviceList != null && metrics.PunchesByDeviceList.Count > 0)
                {
                    chartSalesByCategory.Series[0].Points.DataBind(metrics.PunchesByDeviceList, "Category", "Value", "");
                }

                // Actualizar Gráfico 3: Comparativa 2025 vs 2026 (Líneas Multiserie)
                chartNumberSales.Series[0].Points.Clear();
                chartNumberSales.Series[1].Points.Clear();
                if (metrics.YearComparisonList != null && metrics.YearComparisonList.Count > 0)
                {
                    chartNumberSales.Series[0].Points.DataBind(metrics.YearComparisonList, "MonthName", "Year2025", "");
                    chartNumberSales.Series[1].Points.DataBind(metrics.YearComparisonList, "MonthName", "Year2026", "");
                }

                // Actualizar Gráfico 4: Top Departamentos con Mayor Personal (Barras)
                chartTop5Products.Series[0].Points.Clear();
                if (metrics.TopDepartmentsList != null && metrics.TopDepartmentsList.Count > 0)
                {
                    chartTop5Products.Series[0].Points.DataBind(metrics.TopDepartmentsList, "Category", "Value", "");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading dashboard data: " + ex.Message);
            }
        }
    }
}
