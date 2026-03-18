using HealthCheckClient.Models;
using HealthCheckClient.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public class ReceptionQueueControl : UserControl
    {
        private readonly ApiClient _apiClient = new ApiClient("http://localhost:8080");

        private TextBox _txtPatientName;
        private ComboBox _cboStatus;
        private Button _btnSearch;
        private DataGridView _gridCheckups;
        private Label _lblGridCount;
        private TextBox _txtReservationNo;
        private TextBox _txtPatient;
        private TextBox _txtBirthDate;
        private TextBox _txtPhoneNo;
        private TextBox _txtExamType;
        private TextBox _txtDoctor;
        private TextBox _txtCurrentStatus;
        private TextBox _txtMemo;
        private Label _lblMessage;
        private ComboBox _cboChangeStatus;
        private Button _btnUpdateStatus;

        private int _selectedId;
        private bool _isSelectingRow;
        private List<CheckupItemDto> _items = new List<CheckupItemDto>();

        public ReceptionQueueControl()
        {
            BuildUi();
            InitializeStatusCombos();
            ConfigureGrid();
            Load += ReceptionQueueControl_Load;
        }

        private void ReceptionQueueControl_Load(object sender, EventArgs e)
        {
            _cboStatus.SelectedValue = string.Empty;
            _cboChangeStatus.SelectedValue = "WAIT";
            LoadCheckups();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(BuildSearchGroup(), 0, 0);
            root.Controls.Add(BuildBodyLayout(), 0, 1);

            Controls.Add(root);
        }

        private Control BuildSearchGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "접수대기 조회",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 7,
                RowCount = 1,
                Padding = new Padding(10, 10, 10, 8)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _txtPatientName = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 0, 8, 0)
            };

            _cboStatus = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 8, 0)
            };

            _btnSearch = new Button
            {
                Anchor = AnchorStyles.Left,
                Width = 88,
                Height = 28,
                Text = "조회",
                Margin = new Padding(0)
            };
            _btnSearch.Click += btnSearch_Click;

            var lblHint = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Malgun Gothic", 9F),
                ForeColor = SystemColors.GrayText,
                Text = "수검자명과 진행상태 기준으로 조회합니다.",
                TextAlign = ContentAlignment.MiddleRight
            };

            layout.Controls.Add(CreateLabel("수검자명"), 0, 0);
            layout.Controls.Add(_txtPatientName, 1, 0);
            layout.Controls.Add(CreateLabel("진행상태"), 2, 0);
            layout.Controls.Add(_cboStatus, 3, 0);
            layout.Controls.Add(_btnSearch, 4, 0);
            layout.Controls.Add(lblHint, 6, 0);

            group.Controls.Add(layout);
            return group;
        }

        private Control BuildBodyLayout()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var listGroup = BuildListGroup();
            listGroup.Margin = new Padding(0, 0, 6, 0);

            var detailGroup = BuildDetailGroup();
            detailGroup.Margin = new Padding(6, 0, 0, 0);

            layout.Controls.Add(listGroup, 0, 0);
            layout.Controls.Add(detailGroup, 1, 0);

            return layout;
        }

        private GroupBox BuildListGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "접수대기 목록",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28
            };

            var lblTitle = new Label
            {
                Dock = DockStyle.Left,
                Width = 220,
                Text = "예약/접수 현황",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Malgun Gothic", 9F)
            };

            _lblGridCount = new Label
            {
                Dock = DockStyle.Right,
                Width = 100,
                Text = "총 0건",
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Malgun Gothic", 9F)
            };

            panelTop.Controls.Add(_lblGridCount);
            panelTop.Controls.Add(lblTitle);

            _gridCheckups = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            _gridCheckups.CellClick += gridCheckups_CellClick;

            group.Controls.Add(_gridCheckups);
            group.Controls.Add(panelTop);
            BuildColumns();

            return group;
        }

        private GroupBox BuildDetailGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "접수 상세",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10, 10, 10, 8),
                Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 286F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                Margin = new Padding(0)
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (var i = 0; i < 7; i++)
            {
                fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            }
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));

            _txtReservationNo = CreateReadOnlyTextBox();
            _txtPatient = CreateReadOnlyTextBox();
            _txtBirthDate = CreateReadOnlyTextBox();
            _txtPhoneNo = CreateReadOnlyTextBox();
            _txtExamType = CreateReadOnlyTextBox();
            _txtDoctor = CreateReadOnlyTextBox();
            _txtCurrentStatus = CreateReadOnlyTextBox();
            _txtMemo = CreateReadOnlyTextBox();
            _txtMemo.Multiline = true;
            _txtMemo.ScrollBars = ScrollBars.Vertical;

            AddDetailField(fields, 0, "예약번호", _txtReservationNo);
            AddDetailField(fields, 1, "수검자명", _txtPatient);
            AddDetailField(fields, 2, "생년월일", _txtBirthDate);
            AddDetailField(fields, 3, "연락처", _txtPhoneNo);
            AddDetailField(fields, 4, "검진유형", _txtExamType);
            AddDetailField(fields, 5, "담당의", _txtDoctor);
            AddDetailField(fields, 6, "현재상태", _txtCurrentStatus);

            var memoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            var memoLabel = CreateLabel("유의사항 / 메모");
            memoLabel.Dock = DockStyle.Top;
            memoLabel.Height = 18;
            _txtMemo.Dock = DockStyle.Fill;
            memoPanel.Controls.Add(_txtMemo);
            memoPanel.Controls.Add(memoLabel);
            fields.Controls.Add(memoPanel, 0, 7);
            fields.SetColumnSpan(memoPanel, 2);

            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0)
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));

            _lblMessage = new Label
            {
                //Dock = DockStyle.Fill,
                Height = 28,
                ForeColor = SystemColors.GrayText,
                Text = "대상자를 선택하면 상세 정보가 표시됩니다.",
                TextAlign = ContentAlignment.MiddleLeft
            };

            _cboChangeStatus = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 6, 0),
                IntegralHeight = false
            };

            _btnUpdateStatus = new Button
            {
                //Dock = DockStyle.Fill,
                Text = "상태저장",
                Margin = new Padding(0),
                Height = 28,
                AutoSize = false
            };
            _btnUpdateStatus.Click += btnUpdateStatus_Click;

            bottom.Controls.Add(_lblMessage, 0, 0);
            bottom.SetColumnSpan(_lblMessage, 3);
            bottom.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 1);
            bottom.Controls.Add(_cboChangeStatus, 1, 1);
            bottom.Controls.Add(_btnUpdateStatus, 2, 1);

            root.Controls.Add(fields, 0, 0);
            root.Controls.Add(bottom, 0, 1);
            root.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 2);

            group.Controls.Add(root);
            return group;
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Malgun Gothic", 9F),
                Margin = new Padding(0)
            };
        }

        private TextBox CreateReadOnlyTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                Margin = new Padding(0, 2, 0, 2)
            };
        }

        private void AddDetailField(TableLayoutPanel layout, int rowIndex, string labelText, Control control)
        {
            layout.Controls.Add(CreateLabel(labelText), 0, rowIndex);
            layout.Controls.Add(control, 1, rowIndex);
        }

        private void BuildColumns()
        {
            _gridCheckups.Columns.Clear();
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationNo", HeaderText = "예약번호", Width = 130, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PatientName", HeaderText = "수검자명", Width = 110, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BirthDate", HeaderText = "생년월일", Width = 110, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhoneNo", HeaderText = "연락처", Width = 120, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationDate", HeaderText = "예약일시", Width = 145, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ExamType", HeaderText = "검진유형", Width = 100, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusName", HeaderText = "상태", Width = 90, ReadOnly = true });
            _gridCheckups.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DoctorName", HeaderText = "담당의", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
        }

        private void InitializeStatusCombos()
        {
            var searchStatuses = new List<StatusItem>
            {
                new StatusItem(string.Empty, "전체"),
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

            _cboStatus.DisplayMember = "Name";
            _cboStatus.ValueMember = "Code";
            _cboStatus.DataSource = searchStatuses;

            _cboChangeStatus.DisplayMember = "Name";
            _cboChangeStatus.ValueMember = "Code";
            _cboChangeStatus.DataSource = updateStatuses;
        }

        private void ConfigureGrid()
        {
            _gridCheckups.AutoGenerateColumns = false;
            _gridCheckups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _gridCheckups.ColumnHeadersHeight = 30;
            _gridCheckups.RowTemplate.Height = 28;
            _gridCheckups.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            _gridCheckups.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            _gridCheckups.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
        }

        private string GetSearchStatusCode()
        {
            var item = _cboStatus.SelectedItem as StatusItem;
            return item != null ? item.Code ?? string.Empty : Convert.ToString(_cboStatus.SelectedValue) ?? string.Empty;
        }

        private string GetChangeStatusCode()
        {
            var item = _cboChangeStatus.SelectedItem as StatusItem;
            return item != null ? item.Code ?? string.Empty : Convert.ToString(_cboChangeStatus.SelectedValue) ?? string.Empty;
        }

        private void SetChangeStatusCode(string statusCode)
        {
            if (string.IsNullOrWhiteSpace(statusCode))
            {
                return;
            }

            foreach (var obj in _cboChangeStatus.Items)
            {
                var item = obj as StatusItem;
                if (item != null && item.Code == statusCode)
                {
                    _cboChangeStatus.SelectedItem = obj;
                    return;
                }
            }

            _cboChangeStatus.SelectedValue = statusCode;
        }

        private void LoadCheckups()
        {
            try
            {
                var patientName = _txtPatientName.Text == null ? string.Empty : _txtPatientName.Text.Trim();
                var statusCode = GetSearchStatusCode();

                _items = _apiClient.GetCheckups(patientName, statusCode) ?? new List<CheckupItemDto>();
                _gridCheckups.DataSource = null;
                _gridCheckups.DataSource = _items;
                _lblGridCount.Text = "총 " + _items.Count + "건";
                _lblMessage.Text = "조회 완료: " + _items.Count + "건";

                if (_items.Count > 0)
                {
                    SelectRowById(_items[0].Id);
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
            if (_gridCheckups.Rows.Count == 0)
            {
                return;
            }

            _isSelectingRow = true;
            try
            {
                foreach (DataGridViewRow row in _gridCheckups.Rows)
                {
                    var item = row.DataBoundItem as CheckupItemDto;
                    if (item != null && item.Id == id)
                    {
                        row.Selected = true;
                        _gridCheckups.CurrentCell = row.Cells[0];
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
            _txtReservationNo.Text = item.ReservationNo ?? string.Empty;
            _txtPatient.Text = item.PatientName ?? string.Empty;
            _txtBirthDate.Text = item.BirthDate ?? string.Empty;
            _txtPhoneNo.Text = item.PhoneNo ?? string.Empty;
            _txtExamType.Text = item.ExamType ?? string.Empty;
            _txtDoctor.Text = item.DoctorName ?? string.Empty;
            _txtCurrentStatus.Text = item.StatusName ?? string.Empty;
            _txtMemo.Text = "예약일시: " + (item.ReservationDate ?? string.Empty);
            SetChangeStatusCode(item.StatusCode);
            _lblMessage.Text = "선택 예약번호: " + item.ReservationNo;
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
                _txtReservationNo.Text = detail.ReservationNo ?? string.Empty;
                _txtPatient.Text = detail.PatientName ?? string.Empty;
                _txtBirthDate.Text = detail.BirthDate ?? string.Empty;
                _txtPhoneNo.Text = detail.PhoneNo ?? string.Empty;
                _txtExamType.Text = detail.ExamType ?? string.Empty;
                _txtDoctor.Text = detail.DoctorName ?? string.Empty;
                _txtCurrentStatus.Text = detail.StatusName ?? string.Empty;
                _txtMemo.Text = string.IsNullOrWhiteSpace(detail.Memo)
                    ? "예약일시: " + (detail.ReservationDate ?? string.Empty)
                    : detail.Memo;

                SetChangeStatusCode(detail.StatusCode);
                _lblMessage.Text = "선택 예약번호: " + detail.ReservationNo;
            }
            catch
            {
                BindDetailFromListItem(fallbackItem);
            }
        }

        private void ClearDetail()
        {
            _selectedId = 0;
            _txtReservationNo.Text = string.Empty;
            _txtPatient.Text = string.Empty;
            _txtBirthDate.Text = string.Empty;
            _txtPhoneNo.Text = string.Empty;
            _txtExamType.Text = string.Empty;
            _txtDoctor.Text = string.Empty;
            _txtCurrentStatus.Text = string.Empty;
            _txtMemo.Text = string.Empty;
            _lblMessage.Text = "대상자를 선택하면 상세 정보가 표시됩니다.";

            if (_cboChangeStatus.Items.Count > 0)
            {
                _cboChangeStatus.SelectedIndex = 0;
            }
        }

        private void SaveStatus()
        {
            try
            {
                if (_selectedId <= 0)
                {
                    MessageBox.Show("먼저 목록에서 대상자를 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var statusCode = GetChangeStatusCode();
                if (string.IsNullOrWhiteSpace(statusCode))
                {
                    MessageBox.Show("변경할 상태를 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = _apiClient.UpdateStatus(_selectedId, statusCode);
                var message = result != null ? result.message : "상태가 저장되었습니다.";

                _lblMessage.Text = message;
                MessageBox.Show(message, "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                if (_isSelectingRow || e.RowIndex < 0 || e.RowIndex >= _gridCheckups.Rows.Count)
                {
                    return;
                }

                var row = _gridCheckups.Rows[e.RowIndex];
                var item = row == null ? null : row.DataBoundItem as CheckupItemDto;
                if (item == null)
                {
                    return;
                }

                _selectedId = item.Id;
                LoadDetail(item.Id, item);
            }
            catch (Exception ex)
            {
                MessageBox.Show("선택 처리 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
