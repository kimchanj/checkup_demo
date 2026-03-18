using HealthCheckClient.Models;
using HealthCheckClient.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public partial class MainForm : Form
    {
        private readonly ApiClient _apiClient;
        private int _selectedId = 0;
        private List<CheckupItemDto> _currentItems = new List<CheckupItemDto>();
        private bool _isSelectingRow = false;

        public MainForm()
        {
            InitializeComponent();
            _apiClient = new ApiClient("http://localhost:8080");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeStatusCombos();
                ConfigureGrid();
                ClearDetail();

                cboStatus.SelectedValue = "";
                cboChangeStatus.SelectedValue = "WAIT";

                LoadCheckups();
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
            cboStatus.DisplayMember = "Name";
            cboStatus.ValueMember = "Code";
            cboStatus.DataSource = searchStatuses;

            cboChangeStatus.DataSource = null;
            cboChangeStatus.DisplayMember = "Name";
            cboChangeStatus.ValueMember = "Code";
            cboChangeStatus.DataSource = updateStatuses;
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

        private string GetSearchStatusCode()
        {
            var item = cboStatus.SelectedItem as StatusItem;
            if (item != null)
                return item.Code ?? "";

            return cboStatus.SelectedValue != null ? cboStatus.SelectedValue.ToString() : "";
        }

        private string GetChangeStatusCode()
        {
            var item = cboChangeStatus.SelectedItem as StatusItem;
            if (item != null)
                return item.Code ?? "";

            var value = cboChangeStatus.SelectedValue != null ? cboChangeStatus.SelectedValue.ToString() : "";

            if (value == "접수대기") return "WAIT";
            if (value == "접수완료") return "RECV";
            if (value == "검사진행중") return "ING";
            if (value == "검진완료") return "DONE";
            if (value == "취소") return "CANC";

            return value;
        }

        private void SetChangeStatusCode(string statusCode)
        {
            if (string.IsNullOrWhiteSpace(statusCode))
                return;

            foreach (var obj in cboChangeStatus.Items)
            {
                var item = obj as StatusItem;
                if (item != null && item.Code == statusCode)
                {
                    cboChangeStatus.SelectedItem = obj;
                    return;
                }
            }

            cboChangeStatus.SelectedValue = statusCode;
        }

        private void LoadCheckups()
        {
            try
            {
                var patientName = txtPatientName.Text != null ? txtPatientName.Text.Trim() : "";
                var statusCode = GetSearchStatusCode();

                var items = _apiClient.GetCheckups(patientName, statusCode);
                _currentItems = items ?? new List<CheckupItemDto>();

                gridCheckups.DataSource = null;
                gridCheckups.DataSource = _currentItems;

                lblMessage.Text = "조회 완료: " + _currentItems.Count + "건";

                if (_currentItems.Count > 0)
                {
                    SelectRowById(_currentItems[0].Id);
                }
                else
                {
                    ClearDetail();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("목록 조회 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectRowById(int id)
        {
            if (gridCheckups.Rows.Count == 0) return;

            _isSelectingRow = true;
            try
            {
                foreach (DataGridViewRow row in gridCheckups.Rows)
                {
                    var item = row.DataBoundItem as CheckupItemDto;
                    if (item != null && item.Id == id)
                    {
                        row.Selected = true;
                        gridCheckups.CurrentCell = row.Cells[0];
                        _selectedId = item.Id;
                        LoadDetail(item.Id, item);
                        return;
                    }
                }
            }
            finally
            {
                _isSelectingRow = false;
            }
        }

        private void BindDetailFromListItem(CheckupItemDto item)
        {
            if (item == null)
            {
                ClearDetail();
                return;
            }

            _selectedId = item.Id;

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
            lstExamItems.Items.Add("예약일시: " + (item.ReservationDate ?? ""));

            SetChangeStatusCode(item.StatusCode);
            lblMessage.Text = "선택 예약번호: " + item.ReservationNo;
        }

        private void LoadDetail(int id, CheckupItemDto fallbackItem)
        {
            try
            {
                var detail = _apiClient.GetCheckupDetail(id);

                if (detail == null)
                {
                    BindDetailFromListItem(fallbackItem);
                    return;
                }

                _selectedId = detail.Id;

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
                    lstExamItems.Items.Add("예약일시: " + (detail.ReservationDate ?? ""));
                    lstExamItems.Items.Add("검사항목 정보 없음");
                }

                SetChangeStatusCode(detail.StatusCode);
                lblMessage.Text = "선택 예약번호: " + detail.ReservationNo;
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

            if (cboChangeStatus.Items.Count > 0)
            {
                cboChangeStatus.SelectedIndex = 0;
            }
        }

        private void SaveStatus()
        {
            try
            {
                if (_selectedId <= 0)
                {
                    MessageBox.Show("먼저 목록에서 한 건을 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var statusCode = GetChangeStatusCode();

                if (string.IsNullOrWhiteSpace(statusCode))
                {
                    MessageBox.Show("변경할 상태를 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                lblMessage.Text = "상태 저장 요청: ID=" + _selectedId + ", STATUS=" + statusCode;

                var result = _apiClient.UpdateStatus(_selectedId, statusCode);

                lblMessage.Text = result != null ? result.message : "상태가 저장되었습니다.";
                MessageBox.Show(result != null ? result.message : "상태가 저장되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var selectedId = _selectedId;
                LoadCheckups();
                SelectRowById(selectedId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("상태 저장 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCheckups();
        }

        private void gridCheckups_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (_isSelectingRow) return;
                if (e.RowIndex < 0) return;
                if (e.RowIndex >= gridCheckups.Rows.Count) return;

                var row = gridCheckups.Rows[e.RowIndex];
                if (row == null) return;

                var item = row.DataBoundItem as CheckupItemDto;
                if (item == null) return;

                _selectedId = item.Id;
                LoadDetail(item.Id, item);
            }
            catch (Exception ex)
            {
                MessageBox.Show("행 선택 처리 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            SaveStatus();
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

        public override string ToString()
        {
            return Name;
        }
    }
}