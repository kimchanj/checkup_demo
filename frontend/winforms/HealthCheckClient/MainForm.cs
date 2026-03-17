using HealthCheckClient.Models;
using HealthCheckClient.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public partial class MainForm : Form
    {
        private readonly ApiClient _apiClient;
        private int _selectedId = 0;
        private List<CheckupItemDto> _currentItems = new List<CheckupItemDto>();

        public MainForm()
        {
            InitializeComponent();
            _apiClient = new ApiClient("http://localhost:8080");
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeStatusCombos();
                ConfigureGrid();
                ClearDetail();

                cboStatus.SelectedValue = "";
                cboChangeStatus.SelectedValue = "WAIT";

                await LoadCheckupsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("초기 로딩 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeStatusCombos()
        {
            var searchStatuses = new List<StatusItem>
            {
                new StatusItem("", "전체"),
                new StatusItem("WAIT", "접수대기"),
                new StatusItem("RECV", "접수완료"),
                new StatusItem("ING", "검사진행중"),
                new StatusItem("DONE", "검진완료"),
                new StatusItem("CANC", "취소")
            };

            var updateStatuses = new List<StatusItem>
            {
                new StatusItem("WAIT", "접수대기"),
                new StatusItem("RECV", "접수완료"),
                new StatusItem("ING", "검사진행중"),
                new StatusItem("DONE", "검진완료"),
                new StatusItem("CANC", "취소")
            };

            cboStatus.DataSource = null;
            cboStatus.DataSource = searchStatuses;
            cboStatus.DisplayMember = "Name";
            cboStatus.ValueMember = "Code";

            cboChangeStatus.DataSource = null;
            cboChangeStatus.DataSource = updateStatuses;
            cboChangeStatus.DisplayMember = "Name";
            cboChangeStatus.ValueMember = "Code";
        }

        private void ConfigureGrid()
        {
            gridCheckups.AutoGenerateColumns = false;
            gridCheckups.MultiSelect = false;
            gridCheckups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCheckups.ReadOnly = true;
            gridCheckups.AllowUserToAddRows = false;
            gridCheckups.AllowUserToDeleteRows = false;
            gridCheckups.RowHeadersVisible = false;
        }

        private async Task LoadCheckupsAsync()
        {
            try
            {
                var patientName = txtPatientName.Text?.Trim() ?? "";
                var statusCode = cboStatus.SelectedValue?.ToString() ?? "";

                var items = await _apiClient.GetCheckupsAsync(patientName, statusCode);
                _currentItems = items ?? new List<CheckupItemDto>();

                gridCheckups.DataSource = null;
                gridCheckups.DataSource = _currentItems;

                if (gridCheckups.Rows.Count > 0)
                {
                    gridCheckups.ClearSelection();
                }

                ClearDetail();
                lblMessage.Text = $"조회 완료: {_currentItems.Count}건";
            }
            catch (Exception ex)
            {
                MessageBox.Show("목록 조회 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDetailFromListItem(CheckupItemDto item)
        {
            if (item == null)
            {
                ClearDetail();
                return;
            }

            txtReservationNo.Text = item.ReservationNo ?? "";
            txtPatient.Text = item.PatientName ?? "";
            txtBirthDate.Text = item.BirthDate ?? "";
            txtPhoneNo.Text = item.PhoneNo ?? "";
            txtExamType.Text = item.ExamType ?? "";
            txtDoctor.Text = item.DoctorName ?? "";
            txtCurrentStatus.Text = item.StatusName ?? "";
            txtMemo.Text = "";

            lstExamItems.Items.Clear();
            lstExamItems.Items.Add("상세 API fallback 표시");
            lstExamItems.Items.Add($"예약일시: {item.ReservationDate ?? ""}");

            if (!string.IsNullOrWhiteSpace(item.StatusCode))
            {
                cboChangeStatus.SelectedValue = item.StatusCode;
            }

            lblMessage.Text = $"선택 예약번호: {item.ReservationNo}";
        }

        private async Task LoadDetailAsync(int id, CheckupItemDto fallbackItem)
        {
            try
            {
                var detail = await _apiClient.GetCheckupDetailAsync(id);

                if (detail == null)
                {
                    BindDetailFromListItem(fallbackItem);
                    return;
                }

                txtReservationNo.Text = detail.ReservationNo ?? "";
                txtPatient.Text = detail.PatientName ?? "";
                txtBirthDate.Text = detail.BirthDate ?? "";
                txtPhoneNo.Text = detail.PhoneNo ?? "";
                txtExamType.Text = detail.ExamType ?? "";
                txtDoctor.Text = detail.DoctorName ?? "";
                txtCurrentStatus.Text = detail.StatusName ?? "";
                txtMemo.Text = detail.Memo ?? "";

                lstExamItems.Items.Clear();

                if (detail.ExamItems != null && detail.ExamItems.Count > 0)
                {
                    foreach (var examItem in detail.ExamItems)
                    {
                        lstExamItems.Items.Add(examItem);
                    }
                }
                else
                {
                    lstExamItems.Items.Add($"예약일시: {detail.ReservationDate ?? ""}");
                    lstExamItems.Items.Add("검사항목 정보 없음");
                }

                if (!string.IsNullOrWhiteSpace(detail.StatusCode))
                {
                    cboChangeStatus.SelectedValue = detail.StatusCode;
                }

                lblMessage.Text = $"선택 예약번호: {detail.ReservationNo}";
            }
            catch
            {
                BindDetailFromListItem(fallbackItem);
            }
        }

        private void ClearDetail()
        {
            _selectedId = 0;

            txtReservationNo.Text = "";
            txtPatient.Text = "";
            txtBirthDate.Text = "";
            txtPhoneNo.Text = "";
            txtExamType.Text = "";
            txtDoctor.Text = "";
            txtCurrentStatus.Text = "";
            txtMemo.Text = "";
            lstExamItems.Items.Clear();
            lblMessage.Text = "";

            if (cboChangeStatus.Items.Count > 0)
            {
                cboChangeStatus.SelectedIndex = 0;
            }
        }

        private async Task SaveStatusAsync()
        {
            try
            {
                if (_selectedId <= 0)
                {
                    MessageBox.Show("먼저 목록에서 한 건을 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var statusCode = cboChangeStatus.SelectedValue?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(statusCode))
                {
                    MessageBox.Show("변경할 상태를 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = await _apiClient.UpdateStatusAsync(_selectedId, statusCode);

                lblMessage.Text = result?.Message ?? "상태가 저장되었습니다.";
                MessageBox.Show(result?.Message ?? "상태가 저장되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var selectedId = _selectedId;

                await LoadCheckupsAsync();

                foreach (DataGridViewRow row in gridCheckups.Rows)
                {
                    var item = row.DataBoundItem as CheckupItemDto;
                    if (item != null && item.Id == selectedId)
                    {
                        row.Selected = true;
                        gridCheckups.CurrentCell = row.Cells[0];
                        _selectedId = item.Id;
                        await LoadDetailAsync(item.Id, item);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("상태 저장 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadCheckupsAsync();
        }

        private async void gridCheckups_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                if (e.RowIndex >= gridCheckups.Rows.Count) return;

                var row = gridCheckups.Rows[e.RowIndex];
                if (row == null) return;

                var item = row.DataBoundItem as CheckupItemDto;
                if (item == null) return;

                _selectedId = item.Id;
                await LoadDetailAsync(item.Id, item);
            }
            catch (Exception ex)
            {
                MessageBox.Show("행 선택 처리 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            await SaveStatusAsync();
        }
    }

    public class StatusItem
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public StatusItem(string code, string name)
        {
            Code = code;
            Name = name;
        }
    }
}