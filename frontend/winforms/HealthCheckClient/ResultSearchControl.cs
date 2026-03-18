using HealthCheckClient.Models;
using HealthCheckClient.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public class ResultSearchControl : UserControl
    {
        private readonly ApiClient _apiClient = new ApiClient("http://localhost:8080");

        private TextBox _txtPatientName;
        private ComboBox _cboStatus;
        private Button _btnSearch;
        private DataGridView _gridResults;
        private Label _lblGridCount;
        private TextBox _txtReservationNo;
        private TextBox _txtPatient;
        private TextBox _txtBirthDate;
        private TextBox _txtPhoneNo;
        private TextBox _txtExamType;
        private TextBox _txtDoctor;
        private TextBox _txtCurrentStatus;
        private ListBox _lstExamItems;
        private TextBox _txtMemo;

        private List<CheckupItemDto> _items = new List<CheckupItemDto>();

        public ResultSearchControl()
        {
            BuildUi();
            InitializeStatusCombos();
            ConfigureGrid();
            Load += ResultSearchControl_Load;
        }

        private void ResultSearchControl_Load(object sender, EventArgs e)
        {
            _cboStatus.SelectedValue = string.Empty;
            LoadResults();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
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
                Text = "결과조회",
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
                Text = "결과 조회 대상자를 선택하면 검사 항목과 메모를 확인합니다.",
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
                RowCount = 1
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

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
                Text = "결과 대상 목록",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28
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

            _gridResults = new DataGridView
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
            _gridResults.CellClick += gridResults_CellClick;

            group.Controls.Add(_gridResults);
            group.Controls.Add(panelTop);
            BuildColumns();

            return group;
        }

        private GroupBox BuildDetailGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "결과 상세",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10, 10, 10, 8)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            var info = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7
            };
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (var i = 0; i < 7; i++)
            {
                info.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            }

            _txtReservationNo = CreateReadOnlyTextBox();
            _txtPatient = CreateReadOnlyTextBox();
            _txtBirthDate = CreateReadOnlyTextBox();
            _txtPhoneNo = CreateReadOnlyTextBox();
            _txtExamType = CreateReadOnlyTextBox();
            _txtDoctor = CreateReadOnlyTextBox();
            _txtCurrentStatus = CreateReadOnlyTextBox();

            AddDetailField(info, 0, "예약번호", _txtReservationNo);
            AddDetailField(info, 1, "수검자명", _txtPatient);
            AddDetailField(info, 2, "생년월일", _txtBirthDate);
            AddDetailField(info, 3, "연락처", _txtPhoneNo);
            AddDetailField(info, 4, "검진유형", _txtExamType);
            AddDetailField(info, 5, "담당의", _txtDoctor);
            AddDetailField(info, 6, "현재상태", _txtCurrentStatus);

            var examGroup = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "검사 항목",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };
            _lstExamItems = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Malgun Gothic", 9F)
            };
            examGroup.Controls.Add(_lstExamItems);

            var memoGroup = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "결과 메모",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };
            _txtMemo = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };
            memoGroup.Controls.Add(_txtMemo);

            root.Controls.Add(info, 0, 0);
            root.Controls.Add(examGroup, 0, 1);
            root.Controls.Add(memoGroup, 0, 2);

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
                Font = new Font("Malgun Gothic", 9F)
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
            _gridResults.Columns.Clear();
            _gridResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationNo", HeaderText = "예약번호", Width = 130, ReadOnly = true });
            _gridResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PatientName", HeaderText = "수검자명", Width = 100, ReadOnly = true });
            _gridResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationDate", HeaderText = "예약일시", Width = 140, ReadOnly = true });
            _gridResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ExamType", HeaderText = "검진유형", Width = 100, ReadOnly = true });
            _gridResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusName", HeaderText = "상태", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
        }

        private void InitializeStatusCombos()
        {
            _cboStatus.DisplayMember = "Name";
            _cboStatus.ValueMember = "Code";
            _cboStatus.DataSource = new List<StatusItem>
            {
                new StatusItem(string.Empty, "전체"),
                new StatusItem("ING", "검사진행중"),
                new StatusItem("DONE", "검진완료"),
                new StatusItem("RECV", "접수완료")
            };
        }

        private void ConfigureGrid()
        {
            _gridResults.AutoGenerateColumns = false;
            _gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _gridResults.ColumnHeadersHeight = 30;
            _gridResults.RowTemplate.Height = 28;
            _gridResults.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            _gridResults.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            _gridResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
        }

        private string GetSearchStatusCode()
        {
            var item = _cboStatus.SelectedItem as StatusItem;
            return item != null ? item.Code ?? string.Empty : Convert.ToString(_cboStatus.SelectedValue) ?? string.Empty;
        }

        private void LoadResults()
        {
            try
            {
                var patientName = _txtPatientName.Text == null ? string.Empty : _txtPatientName.Text.Trim();
                var statusCode = GetSearchStatusCode();

                _items = _apiClient.GetCheckups(patientName, statusCode) ?? new List<CheckupItemDto>();
                _gridResults.DataSource = null;
                _gridResults.DataSource = _items;
                _lblGridCount.Text = "총 " + _items.Count + "건";

                if (_items.Count > 0)
                {
                    LoadDetail(_items[0].Id, _items[0]);
                    _gridResults.Rows[0].Selected = true;
                }
                else
                {
                    ClearDetail();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("결과 목록 조회 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDetail(int id, CheckupItemDto fallbackItem)
        {
            try
            {
                var detail = _apiClient.GetCheckupDetail(id);
                if (detail == null)
                {
                    BindFallback(fallbackItem);
                    return;
                }

                _txtReservationNo.Text = detail.ReservationNo ?? string.Empty;
                _txtPatient.Text = detail.PatientName ?? string.Empty;
                _txtBirthDate.Text = detail.BirthDate ?? string.Empty;
                _txtPhoneNo.Text = detail.PhoneNo ?? string.Empty;
                _txtExamType.Text = detail.ExamType ?? string.Empty;
                _txtDoctor.Text = detail.DoctorName ?? string.Empty;
                _txtCurrentStatus.Text = detail.StatusName ?? string.Empty;
                _txtMemo.Text = detail.Memo ?? string.Empty;

                _lstExamItems.Items.Clear();
                if (detail.ExamItems != null && detail.ExamItems.Count > 0)
                {
                    foreach (var examItem in detail.ExamItems)
                    {
                        _lstExamItems.Items.Add(examItem);
                    }
                }
                else
                {
                    _lstExamItems.Items.Add("검사 항목 정보가 없습니다.");
                }
            }
            catch
            {
                BindFallback(fallbackItem);
            }
        }

        private void BindFallback(CheckupItemDto item)
        {
            if (item == null)
            {
                ClearDetail();
                return;
            }

            _txtReservationNo.Text = item.ReservationNo ?? string.Empty;
            _txtPatient.Text = item.PatientName ?? string.Empty;
            _txtBirthDate.Text = item.BirthDate ?? string.Empty;
            _txtPhoneNo.Text = item.PhoneNo ?? string.Empty;
            _txtExamType.Text = item.ExamType ?? string.Empty;
            _txtDoctor.Text = item.DoctorName ?? string.Empty;
            _txtCurrentStatus.Text = item.StatusName ?? string.Empty;
            _txtMemo.Text = "예약일시: " + (item.ReservationDate ?? string.Empty);
            _lstExamItems.Items.Clear();
            _lstExamItems.Items.Add("상세 API 정보가 없습니다.");
        }

        private void ClearDetail()
        {
            _txtReservationNo.Text = string.Empty;
            _txtPatient.Text = string.Empty;
            _txtBirthDate.Text = string.Empty;
            _txtPhoneNo.Text = string.Empty;
            _txtExamType.Text = string.Empty;
            _txtDoctor.Text = string.Empty;
            _txtCurrentStatus.Text = string.Empty;
            _txtMemo.Text = string.Empty;
            _lstExamItems.Items.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadResults();
        }

        private void gridResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _gridResults.Rows.Count)
            {
                return;
            }

            var row = _gridResults.Rows[e.RowIndex];
            var item = row == null ? null : row.DataBoundItem as CheckupItemDto;
            if (item == null)
            {
                return;
            }

            LoadDetail(item.Id, item);
        }
    }
}
