using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<string, ToolStripMenuItem> _topMenus = new Dictionary<string, ToolStripMenuItem>();
        private readonly Dictionary<string, Control> _pages = new Dictionary<string, Control>();

        private Panel _headerPanel;
        private Label _lblTitle;
        private Label _lblHeaderMeta;
        private MenuStrip _menuStrip;
        private Panel _contentHost;

        public MainForm()
        {
            InitializeComponent();
            BuildShell();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateHeaderMeta();
            NavigateTo("RECEPTION_QUEUE");
        }

        private void BuildShell()
        {
            SuspendLayout();

            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = SystemColors.Control
            };

            _lblTitle = new Label
            {
                Dock = DockStyle.Left,
                Width = 420,
                Padding = new Padding(12, 0, 0, 0),
                Font = new Font("Malgun Gothic", 12F, FontStyle.Bold),
                Text = "하나의료재단 검진센터 운영 데모",
                TextAlign = ContentAlignment.MiddleLeft
            };

            _lblHeaderMeta = new Label
            {
                Dock = DockStyle.Right,
                Width = 430,
                Padding = new Padding(0, 0, 12, 0),
                Font = new Font("Malgun Gothic", 9F),
                TextAlign = ContentAlignment.MiddleRight
            };

            _headerPanel.Controls.Add(_lblHeaderMeta);
            _headerPanel.Controls.Add(_lblTitle);

            _menuStrip = new MenuStrip
            {
                Dock = DockStyle.Top,
                BackColor = Color.White,
                GripStyle = ToolStripGripStyle.Hidden,
                Font = new Font("Malgun Gothic", 9F),
                AutoSize = false,
                Height = 30,
                Padding = new Padding(8, 2, 0, 2),
                Renderer = new ToolStripProfessionalRenderer()
            };

            BuildMenus();

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(8)
            };

            RegisterPages();

            Controls.Add(_contentHost);
            Controls.Add(_menuStrip);
            Controls.Add(_headerPanel);

            ResumeLayout(true);
        }

        private void RegisterPages()
        {
            RegisterPage("RECEPTION_QUEUE", new ReceptionQueueControl());
            RegisterPage("RESULT_SEARCH", new ResultSearchControl());
            RegisterPage("RESULT_ENTRY", new PlaceholderControl("결과입력", "결과 입력 화면은 다음 스프린트에서 구현합니다."));
            RegisterPage("RESULT_STATUS", new PlaceholderControl("판정현황", "판정 현황 화면은 다음 스프린트에서 구현합니다."));
            RegisterPage("RECEPTION_QNA", new PlaceholderControl("문진확인", "문진 확인 화면은 다음 스프린트에서 연결합니다."));
            RegisterPage("RECEPTION_PATIENT", new PlaceholderControl("수검자확인", "수검자 확인 화면은 다음 스프린트에서 연결합니다."));
            RegisterPage("RESERVATION_SEARCH", new PlaceholderControl("예약조회", "예약 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("RESERVATION_CREATE", new PlaceholderControl("예약등록", "예약 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("RESERVATION_CHANGE", new PlaceholderControl("예약변경", "예약 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("CUSTOMER_SEARCH", new PlaceholderControl("고객조회", "고객관리 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("CUSTOMER_MEMO", new PlaceholderControl("고객메모", "고객관리 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("BILLING_STATUS", new PlaceholderControl("수납현황", "정산 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("BILLING_SEARCH", new PlaceholderControl("정산조회", "정산 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("STATS_CHECKUP", new PlaceholderControl("검진통계", "통계 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("STATS_RESERVATION", new PlaceholderControl("예약통계", "통계 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("SETTINGS_CODE", new PlaceholderControl("공통코드", "환경설정 화면은 후속 스프린트에서 연결합니다."));
            RegisterPage("SETTINGS_USER", new PlaceholderControl("사용자관리", "환경설정 화면은 후속 스프린트에서 연결합니다."));
        }

        private void RegisterPage(string pageKey, Control page)
        {
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            _pages[pageKey] = page;
            _contentHost.Controls.Add(page);
        }

        private void BuildMenus()
        {
            AddTopMenu("예약", "MENU_RESERVATION", new[]
            {
                CreateSubMenu("예약조회", "RESERVATION_SEARCH"),
                CreateSubMenu("예약등록", "RESERVATION_CREATE"),
                CreateSubMenu("예약변경", "RESERVATION_CHANGE")
            });

            AddTopMenu("접수", "MENU_RECEPTION", new[]
            {
                CreateSubMenu("접수대기", "RECEPTION_QUEUE"),
                CreateSubMenu("문진확인", "RECEPTION_QNA"),
                CreateSubMenu("수검자확인", "RECEPTION_PATIENT")
            });

            AddTopMenu("결과", "MENU_RESULT", new[]
            {
                CreateSubMenu("결과조회", "RESULT_SEARCH"),
                CreateSubMenu("결과입력", "RESULT_ENTRY"),
                CreateSubMenu("판정현황", "RESULT_STATUS")
            });

            AddTopMenu("고객관리", "MENU_CUSTOMER", new[]
            {
                CreateSubMenu("고객조회", "CUSTOMER_SEARCH"),
                CreateSubMenu("고객메모", "CUSTOMER_MEMO")
            });

            AddTopMenu("정산", "MENU_BILLING", new[]
            {
                CreateSubMenu("수납현황", "BILLING_STATUS"),
                CreateSubMenu("정산조회", "BILLING_SEARCH")
            });

            AddTopMenu("통계", "MENU_STATS", new[]
            {
                CreateSubMenu("검진통계", "STATS_CHECKUP"),
                CreateSubMenu("예약통계", "STATS_RESERVATION")
            });

            AddTopMenu("환경설정", "MENU_SETTINGS", new[]
            {
                CreateSubMenu("공통코드", "SETTINGS_CODE"),
                CreateSubMenu("사용자관리", "SETTINGS_USER")
            });
        }

        private ToolStripMenuItem CreateSubMenu(string text, string tag)
        {
            var item = new ToolStripMenuItem(text)
            {
                Tag = tag,
                AutoSize = false,
                Width = 144,
                Height = 28
            };
            item.Click += SubMenuItem_Click;
            return item;
        }

        private void AddTopMenu(string text, string tag, ToolStripMenuItem[] subMenus)
        {
            var menu = new ToolStripMenuItem(text)
            {
                Tag = tag,
                AutoSize = true,
                Margin = new Padding(8, 0, 8, 0)
            };

            menu.DropDownItems.AddRange(subMenus);
            menu.MouseEnter += TopMenu_MouseEnter;
            menu.DropDownClosed += TopMenu_DropDownClosed;

            _topMenus[tag] = menu;
            _menuStrip.Items.Add(menu);
        }

        private void UpdateHeaderMeta()
        {
            _lblHeaderMeta.Text = "운영자: demo | 센터: 하나 검진센터 | 기준일: " + DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void TopMenu_MouseEnter(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null)
            {
                return;
            }

            foreach (var menu in _topMenus.Values.Where(m => m != item))
            {
                menu.HideDropDown();
            }

            item.ShowDropDown();
            item.Select();
        }

        private void TopMenu_DropDownClosed(object sender, EventArgs e)
        {
            _menuStrip.Focus();
        }

        private void SubMenuItem_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null || item.Tag == null)
            {
                return;
            }

            NavigateTo(item.Tag.ToString());
        }

        private void NavigateTo(string pageKey)
        {
            foreach (var page in _pages.Values)
            {
                page.Visible = false;
            }

            Control pageToShow;
            if (_pages.TryGetValue(pageKey, out pageToShow))
            {
                pageToShow.Visible = true;
                pageToShow.BringToFront();
            }
        }
    }
}
