using SarasaviLibrary.Services;
using SarasaviLibrary.Data;
using System.Data;
using System.Drawing.Drawing2D;

namespace SarasaviLibrary.UI;

public class MainForm : Form
{
    private readonly LibraryService _service;
    private readonly TabControl _pages = new();
    private readonly Panel _content = new();
    private readonly Label _pageTitle = new();
    private readonly Label _pageSubtitle = new();
    private readonly Label _status = new();
    private readonly Label _clock = new();

    private DataGridView _usersGrid = Grid();
    private DataGridView _booksGrid = Grid();
    private DataGridView _copiesGrid = Grid();
    private DataGridView _loansGrid = Grid();
    private DataGridView _reservationsGrid = Grid();
    private DataGridView _inquiryGrid = Grid();
    private DataGridView _notificationsGrid = Grid();

    private Label _dashUsers = ValueLabel();
    private Label _dashTitles = ValueLabel();
    private Label _dashCopies = ValueLabel();
    private Label _dashLoans = ValueLabel();
    private Label _dashReservations = ValueLabel();
    private Label _dashOverdue = ValueLabel();

    private readonly List<Button> _navButtons = new();
    private System.Windows.Forms.Timer? _timer;

    private static readonly Color Navy = Color.FromArgb(15, 23, 42);
    private static readonly Color Navy2 = Color.FromArgb(30, 41, 59);
    private static readonly Color Accent = Color.FromArgb(13, 148, 136);
    private static readonly Color AccentDark = Color.FromArgb(15, 118, 110);
    private static readonly Color PageBg = Color.FromArgb(246, 248, 251);
    private static readonly Color Border = Color.FromArgb(226, 232, 240);
    private static readonly Color Muted = Color.FromArgb(100, 116, 139);
    private static readonly Color Ink = Color.FromArgb(15, 23, 42);

    public MainForm(LibraryService service)
    {
        _service = service;

        Text = "Sarasavi Library";
        Width = 1440;
        Height = 900;
        MinimumSize = new Size(1180, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = PageBg;
        DoubleBuffered = true;

        BuildShell();
        BuildPages();
        ConfigureTimer();

        Shown += (_, _) =>
        {
            RefreshAll();
            SelectPage(0);
        };
    }

    private void BuildShell()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 245,
            BackColor = Navy,
            Padding = new Padding(16, 18, 16, 16)
        };

        var brand = new Panel { Dock = DockStyle.Top, Height = 76 };
        var logo = new Label
        {
            Text = "S",
            Size = new Size(46, 46),
            Location = new Point(2, 4),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };
        brand.Controls.Add(logo);
        brand.Controls.Add(new Label
        {
            Text = "SARASAVI",
            Location = new Point(58, 4),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13, FontStyle.Bold)
        });
        brand.Controls.Add(new Label
        {
            Text = "Library Management",
            Location = new Point(58, 31),
            AutoSize = true,
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 8.5f)
        });
        sidebar.Controls.Add(brand);

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 470,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        AddNav(nav, "▦", "Dashboard", 0);
        AddNav(nav, "♙", "Members", 1);
        AddNav(nav, "▤", "Books & Copies", 2);
        AddNav(nav, "↗", "Loan Desk", 3);
        AddNav(nav, "↙", "Returns", 4);
        AddNav(nav, "☆", "Reservations", 5);
        AddNav(nav, "⌕", "Catalogue Search", 6);
        AddNav(nav, "♢", "Notifications", 7);
        sidebar.Controls.Add(nav);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 70 };
        footer.Controls.Add(new Label
        {
            Text = "LIBRARY DESK",
            Location = new Point(4, 2),
            AutoSize = true,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8, FontStyle.Bold)
        });
        footer.Controls.Add(_clock);
        _clock.Location = new Point(4, 27);
        _clock.AutoSize = true;
        _clock.ForeColor = Color.FromArgb(203, 213, 225);
        _clock.Font = new Font("Segoe UI Semibold", 9);

        sidebar.Controls.Add(footer);

        var topbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.White,
            Padding = new Padding(28, 16, 28, 12)
        };

        _pageTitle.Text = "Dashboard";
        _pageTitle.Location = new Point(28, 14);
        _pageTitle.AutoSize = true;
        _pageTitle.ForeColor = Ink;
        _pageTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);

        _pageSubtitle.Text = "A clean overview of your library operations.";
        _pageSubtitle.Location = new Point(29, 52);
        _pageSubtitle.AutoSize = true;
        _pageSubtitle.ForeColor = Muted;

        var refresh = FlatButton("↻  Refresh", Accent, Color.White, 112);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.Location = new Point(Width - 190, 28);
        refresh.Click += (_, _) => Safe(RefreshAll, "Dashboard refreshed.");

        topbar.Controls.Add(_pageTitle);
        topbar.Controls.Add(_pageSubtitle);
        topbar.Controls.Add(refresh);
        topbar.Resize += (_, _) => refresh.Left = topbar.ClientSize.Width - refresh.Width - 28;

        _content.Dock = DockStyle.Fill;
        _content.BackColor = PageBg;
        _content.Padding = new Padding(0);

        _pages.Dock = DockStyle.Fill;
        _pages.Appearance = TabAppearance.FlatButtons;
        _pages.ItemSize = new Size(0, 1);
        _pages.SizeMode = TabSizeMode.Fixed;
        _pages.TabStop = false;
        _pages.DrawMode = TabDrawMode.OwnerDrawFixed;
        _pages.DrawItem += (_, e) => { /* hidden tabs */ };

        _status.Dock = DockStyle.Bottom;
        _status.Height = 30;
        _status.BackColor = Color.White;
        _status.ForeColor = Muted;
        _status.Text = "  Ready";
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.Padding = new Padding(10, 0, 0, 0);

        _content.Controls.Add(_pages);
        Controls.Add(_content);
        Controls.Add(topbar);
        Controls.Add(sidebar);
        Controls.Add(_status);
    }

    private void AddNav(FlowLayoutPanel nav, string icon, string text, int index)
    {
        var b = new Button
        {
            Text = $"{icon}   {text}",
            Width = 211,
            Height = 43,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(203, 213, 225),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI Semibold", 9.5f),
            Margin = new Padding(0, 3, 0, 3),
            Cursor = Cursors.Hand,
            Tag = index
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Navy2;
        b.Click += (_, _) => SelectPage(index);
        _navButtons.Add(b);
        nav.Controls.Add(b);
    }

    private void BuildPages()
    {
        _pages.TabPages.Add(Page("Dashboard", BuildDashboard()));
        _pages.TabPages.Add(Page("Members", BuildUsers()));
        _pages.TabPages.Add(Page("Books & Copies", BuildBooks()));
        _pages.TabPages.Add(Page("Loan Desk", BuildLoans()));
        _pages.TabPages.Add(Page("Returns", BuildReturns()));
        _pages.TabPages.Add(Page("Reservations", BuildReservations()));
        _pages.TabPages.Add(Page("Catalogue Search", BuildInquiry()));
        _pages.TabPages.Add(Page("Notifications", BuildNotifications()));
    }

    private TabPage Page(string title, Control content)
    {
        var page = new TabPage { Text = title, BackColor = PageBg, Padding = new Padding(28, 24, 28, 24) };
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);
        return page;
    }

    private Control BuildDashboard()
    {
        var root = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 150,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 0, 0, 10)
        };

        cards.Controls.Add(StatCard("Registered Members", _dashUsers, "Total user records", Accent));
        cards.Controls.Add(StatCard("Book Titles", _dashTitles, "Unique titles", Color.FromArgb(79, 70, 229)));
        cards.Controls.Add(StatCard("Book Copies", _dashCopies, "Physical copies", Color.FromArgb(2, 132, 199)));
        cards.Controls.Add(StatCard("Active Loans", _dashLoans, "Currently borrowed", Color.FromArgb(234, 88, 12)));
        cards.Controls.Add(StatCard("Reservations", _dashReservations, "Active reservations", Color.FromArgb(147, 51, 234)));
        cards.Controls.Add(StatCard("Overdue", _dashOverdue, "Needs attention", Color.FromArgb(220, 38, 38)));

        var quick = CardPanel("Quick actions");
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), AutoScroll = true };
        actions.Controls.Add(ActionButton("＋  Register Member", 1));
        actions.Controls.Add(ActionButton("＋  Add Book", 2));
        actions.Controls.Add(ActionButton("↗  Issue Book", 3));
        actions.Controls.Add(ActionButton("↙  Process Return", 4));
        actions.Controls.Add(ActionButton("⌕  Search Catalogue", 6));
        quick.Controls.Add(actions);

        var help = CardPanel("Library workflow");
        help.Height = 170;
        help.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "1  Register members and book titles\n\n2  Issue available copies from the Loan Desk\n\n3  Process returns and automatically handle reservations\n\n4  Use Catalogue Search to find titles, authors and physical copies",
            Padding = new Padding(18, 12, 18, 12),
            ForeColor = Muted,
            Font = new Font("Segoe UI", 10)
        });

        root.Controls.Add(help);
        root.Controls.Add(quick);
        root.Controls.Add(cards);
        return root;
    }

    private Button ActionButton(string text, int page)
    {
        var b = FlatButton(text, Color.White, Ink, 190);
        b.Height = 42;
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = Border;
        b.Click += (_, _) => SelectPage(page);
        return b;
    }

    private Control BuildUsers()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var name = Box(190); var sex = Combo("Male", "Female", "Other", 120);
        var nic = Box(150); var address = Box(230); var type = Combo("Member", "Visitor", 120);

        var form = EditorPanel();
        AddField(form, "Full name", name);
        AddField(form, "Sex", sex);
        AddField(form, "NIC", nic);
        AddField(form, "Address", address);
        AddField(form, "User type", type);

        var add = PrimaryButton("Add member");
        var update = SecondaryButton("Update selected");
        var delete = DangerButton("Delete");
        AddAction(form, add); AddAction(form, update); AddAction(form, delete);

        add.Click += (_, _) => Safe(() =>
        {
            _service.AddUser(name.Text, sex.Text, nic.Text, address.Text, type.Text);
            Clear(name, nic, address);
            RefreshUsers();
        }, "Member registered successfully.");

        update.Click += (_, _) => Safe(() =>
        {
            _service.UpdateUser(SelectedId(_usersGrid), name.Text, sex.Text, nic.Text, address.Text, type.Text);
            RefreshUsers();
        }, "Member updated.");

        delete.Click += (_, _) => Safe(() =>
        {
            if (Confirm("Delete the selected member?")) _service.DeleteUser(SelectedId(_usersGrid));
            RefreshUsers();
        }, "Member deleted.");

        _usersGrid.SelectionChanged += (_, _) => FillUserFields(name, sex, nic, address, type);

        root.Controls.Add(_usersGrid);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildBooks()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var cls = Box(55); var title = Box(210); var author = Box(180); var publisher = Box(170); var isbn = Box(150);
        var copies = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 1, Width = 70, Font = Font };
        var type = Combo("Borrowable", "Reference", 120);

        var form = EditorPanel(145);
        AddField(form, "Class", cls);
        AddField(form, "Title", title);
        AddField(form, "Author", author);
        AddField(form, "Publisher", publisher);
        AddField(form, "ISBN", isbn);
        AddField(form, "Copies", copies);
        AddField(form, "Copy type", type);

        var add = PrimaryButton("Register book");
        var addCopy = SecondaryButton("Add copy");
        var del = DangerButton("Delete title");
        AddAction(form, add); AddAction(form, addCopy); AddAction(form, del);

        add.Click += (_, _) => Safe(() =>
        {
            _service.AddBook(cls.Text, title.Text, author.Text, publisher.Text, isbn.Text, (int)copies.Value, type.Text);
            Clear(cls, title, author, publisher, isbn);
            copies.Value = 1;
            RefreshBooks();
        }, "Book title and copies registered.");

        addCopy.Click += (_, _) => Safe(() =>
        {
            _service.AddCopy(SelectedId(_booksGrid), type.Text);
            RefreshBooks();
        }, "Copy added successfully.");

        del.Click += (_, _) => Safe(() =>
        {
            if (Confirm("Delete the selected book title and its copies?")) _service.DeleteBook(SelectedId(_booksGrid));
            RefreshBooks();
        }, "Book title deleted.");

        _booksGrid.SelectionChanged += (_, _) =>
        {
            try
            {
                if (_booksGrid.CurrentRow != null)
                    _copiesGrid.DataSource = _service.GetCopies(SelectedId(_booksGrid));
            }
            catch { }
        };

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 285,
            BackColor = PageBg,
            FixedPanel = FixedPanel.None
        };
        split.Panel1.Padding = new Padding(0, 0, 0, 8);
        split.Panel2.Padding = new Padding(0, 8, 0, 0);
        split.Panel1.Controls.Add(_booksGrid);
        split.Panel2.Controls.Add(_copiesGrid);

        root.Controls.Add(split);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildLoans()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var userNo = Box(160); var accession = Box(170);
        var form = EditorPanel();
        AddField(form, "Member number", userNo);
        AddField(form, "Accession number", accession);
        var loan = PrimaryButton("Confirm loan");
        var refresh = SecondaryButton("Refresh");
        AddAction(form, loan); AddAction(form, refresh);

        loan.Click += (_, _) => Safe(() =>
        {
            _service.LoanBook(userNo.Text, accession.Text);
            Clear(userNo, accession);
            RefreshAll();
        }, "Loan confirmed. Standard due period is 14 days.");

        refresh.Click += (_, _) => RefreshLoans();

        root.Controls.Add(_loansGrid);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildReturns()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var accession = Box(190);
        var form = EditorPanel(105);
        AddField(form, "Accession number", accession);
        var ret = PrimaryButton("Accept return");
        AddAction(form, ret);

        var result = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            Padding = new Padding(18),
            ForeColor = AccentDark,
            BackColor = Color.FromArgb(236, 253, 245),
            Font = new Font("Segoe UI", 10),
            Text = "Return information will appear here."
        };

        ret.Click += (_, _) => Safe(() =>
        {
            result.Text = _service.ReturnBook(accession.Text);
            accession.Clear();
            RefreshAll();
        }, "Return processed successfully.");

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Top,
            Height = 60,
            Text = "Process a physical book return by scanning or entering its accession number.",
            ForeColor = Muted,
            Padding = new Padding(0, 4, 0, 0),
            Font = new Font("Segoe UI", 10)
        });
        root.Controls.Add(result);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildReservations()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var userNo = Box(160); var bookNo = Box(160);
        var form = EditorPanel();
        AddField(form, "Member number", userNo);
        AddField(form, "Book number", bookNo);
        var reserve = PrimaryButton("Create reservation");
        AddAction(form, reserve);

        reserve.Click += (_, _) => Safe(() =>
        {
            _service.ReserveBook(userNo.Text, bookNo.Text);
            Clear(userNo, bookNo);
            RefreshReservations();
        }, "Reservation created successfully.");

        root.Controls.Add(_reservationsGrid);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildInquiry()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var search = Box(430);
        var form = EditorPanel(95);
        AddField(form, "Search by book no., accession, title or author", search);
        var btn = PrimaryButton("Search catalogue");
        AddAction(form, btn);

        btn.Click += (_, _) => Safe(() => _inquiryGrid.DataSource = _service.Inquiry(search.Text), "Catalogue search complete.");
        search.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) btn.PerformClick(); };

        root.Controls.Add(_inquiryGrid);
        root.Controls.Add(form);
        return root;
    }

    private Control BuildNotifications()
    {
        var root = new Panel { Dock = DockStyle.Fill };
        var form = EditorPanel(85);
        var refresh = SecondaryButton("Refresh notifications");
        form.Controls.Add(refresh);
        refresh.Click += (_, _) => RefreshNotifications();

        root.Controls.Add(_notificationsGrid);
        root.Controls.Add(form);
        return root;
    }

    private void SelectPage(int index)
    {
        if (index < 0 || index >= _pages.TabPages.Count) return;
        _pages.SelectedIndex = index;
        var names = new[] { "Dashboard", "Members", "Books & Copies", "Loan Desk", "Returns", "Reservations", "Catalogue Search", "Notifications" };
        var subtitles = new[]
        {
            "A clean overview of your library operations.",
            "Register, update and manage library members.",
            "Manage titles, physical copies and availability.",
            "Issue books quickly and safely from the service desk.",
            "Process returns and automatically handle reservations.",
            "Track active reservations and collection requests.",
            "Find books, authors and individual physical copies.",
            "Review system notifications generated by library activity."
        };
        _pageTitle.Text = names[index];
        _pageSubtitle.Text = subtitles[index];

        for (var i = 0; i < _navButtons.Count; i++)
        {
            var selected = i == index;
            _navButtons[i].BackColor = selected ? Accent : Color.Transparent;
            _navButtons[i].ForeColor = selected ? Color.White : Color.FromArgb(203, 213, 225);
        }

        if (index == 0) RefreshDashboard();
        _status.Text = $"  {names[index]}";
    }

    private void RefreshAll()
    {
        try
        {
            RefreshUsers();
            RefreshBooks();
            RefreshLoans();
            RefreshReservations();
            RefreshNotifications();
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            _status.Text = "  " + ex.Message;
        }
    }

    private void RefreshUsers()
    {
        _usersGrid.DataSource = _service.GetUsers();
        ConfigureGrid(_usersGrid);
    }

    private void RefreshBooks()
    {
        _booksGrid.DataSource = _service.GetBooks();
        _copiesGrid.DataSource = _service.GetCopies();
        ConfigureGrid(_booksGrid);
        ConfigureGrid(_copiesGrid);
    }

    private void RefreshLoans()
    {
        _loansGrid.DataSource = _service.GetLoans();
        ConfigureGrid(_loansGrid);
        HighlightLoanRows();
    }

    private void RefreshReservations()
    {
        _reservationsGrid.DataSource = _service.GetReservations();
        ConfigureGrid(_reservationsGrid);
    }

    private void RefreshNotifications()
    {
        _notificationsGrid.DataSource = _service.GetNotifications();
        ConfigureGrid(_notificationsGrid);
    }

    private void RefreshDashboard()
    {
        var d = _service.GetDashboardCounts();
        _dashUsers.Text = d.users.ToString("N0");
        _dashTitles.Text = d.titles.ToString("N0");
        _dashCopies.Text = d.copies.ToString("N0");
        _dashLoans.Text = d.activeLoans.ToString("N0");
        _dashReservations.Text = d.reservations.ToString("N0");
        try { _dashOverdue.Text = Convert.ToInt32(GetScalar("SELECT COUNT(*) FROM Loans WHERE Status='Active' AND date(DueDate) < date('now')")).ToString("N0"); }
        catch { _dashOverdue.Text = "—"; }
    }

    private static object GetScalar(string sql)
    {
        using var c = Database.OpenConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar() ?? 0;
    }

    private void HighlightLoanRows()
    {
        if (!_loansGrid.Columns.Contains("DueDate")) return;
        foreach (DataGridViewRow row in _loansGrid.Rows)
        {
            if (row.Cells["Status"].Value?.ToString() == "Active" &&
                DateTime.TryParse(row.Cells["DueDate"].Value?.ToString(), out var due) &&
                due.Date < DateTime.Today)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }
    }

    private void FillUserFields(TextBox name, ComboBox sex, TextBox nic, TextBox address, ComboBox type)
    {
        if (_usersGrid.CurrentRow?.DataBoundItem is not DataRowView row) return;
        name.Text = row["Name"].ToString();
        sex.Text = row["Sex"].ToString();
        nic.Text = row["Nic"].ToString();
        address.Text = row["Address"].ToString();
        type.Text = row["UserType"].ToString();
    }

    private void Safe(Action action, string success)
    {
        try
        {
            action();
            _status.Text = "  ✓  " + success;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Sarasavi Library", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _status.Text = "  !  " + ex.Message;
        }
    }

    private bool Confirm(string message) =>
        MessageBox.Show(message, "Confirm action", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private static int SelectedId(DataGridView grid)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is null)
            throw new InvalidOperationException("Please select a record first.");
        return Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
    }

    private void ConfigureTimer()
    {
        _timer = new System.Windows.Forms.Timer { Interval = 1000 };
        _timer.Tick += (_, _) => _clock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  •  hh:mm:ss tt");
        _timer.Start();
    }

    private static FlowLayoutPanel EditorPanel(int height = 112) => new()
    {
        Dock = DockStyle.Top,
        Height = height,
        Padding = new Padding(0, 0, 0, 10),
        BackColor = PageBg,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = true,
        AutoScroll = true
    };

    private static Panel CardPanel(string title)
    {
        var p = new Panel
        {
            Dock = DockStyle.Top,
            Height = 130,
            BackColor = Color.White,
            Padding = new Padding(0, 38, 0, 0),
            Margin = new Padding(0, 10, 0, 10)
        };
        p.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            TextRenderer.DrawText(e.Graphics, title, new Font("Segoe UI Semibold", 11), new Point(16, 12), Ink);
        };
        return p;
    }

    private static Panel StatCard(string title, Label value, string subtitle, Color accent)
    {
        var p = new Panel
        {
            Width = 205,
            Height = 125,
            Margin = new Padding(0, 0, 14, 10),
            BackColor = Color.White
        };
        p.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            using var brush = new SolidBrush(accent);
            e.Graphics.FillRectangle(brush, 0, 0, 5, p.Height);
        };
        p.Controls.Add(value);
        value.Dock = DockStyle.None;
        value.Location = new Point(18, 36);
        value.Size = new Size(165, 40);
        value.TextAlign = ContentAlignment.MiddleLeft;
        value.ForeColor = Ink;
        p.Controls.Add(new Label
        {
            Text = title,
            Location = new Point(18, 10),
            AutoSize = true,
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 9)
        });
        p.Controls.Add(new Label
        {
            Text = subtitle,
            Location = new Point(18, 87),
            AutoSize = true,
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 8.5f)
        });
        return p;
    }

    private static TextBox Box(int width)
    {
        return new TextBox
        {
            Width = width,
            Height = 31,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.5f),
            BackColor = Color.White,
            ForeColor = Ink
        };
    }

    private static ComboBox Combo(string a, string b, int width) => Combo(width, a, b);
    private static ComboBox Combo(string a, string b, string c, int width) => Combo(width, a, b, c);

    private static ComboBox Combo(int width, params string[] items)
    {
        var box = new ComboBox
        {
            Width = width,
            Height = 31,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f)
        };
        box.Items.AddRange(items);
        if (box.Items.Count > 0) box.SelectedIndex = 0;
        return box;
    }

    private static Button FlatButton(string text, Color back, Color fore, int width)
    {
        var b = new Button
        {
            Text = text,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = fore,
            Font = new Font("Segoe UI Semibold", 9),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private static Button PrimaryButton(string text) => FlatButton(text, Accent, Color.White, 135);
    private static Button SecondaryButton(string text) => FlatButton(text, Color.White, Ink, 135);
    private static Button DangerButton(string text) => FlatButton(text, Color.FromArgb(254, 242, 242), Color.FromArgb(185, 28, 28), 100);

    private static void AddAction(Panel panel, Button button)
    {
        // Keep action buttons aligned with the input controls inside the
        // responsive FlowLayoutPanel instead of stacking at (0,0).
        button.Margin = new Padding(0, 23, 10, 0);
        panel.Controls.Add(button);
    }

    private static void AddField(Panel panel, string label, Control control)
    {
        var wrap = new Panel { Width = control.Width + 12, Height = 70, Margin = new Padding(0, 0, 10, 0) };
        wrap.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Location = new Point(0, 0),
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 8.5f)
        });
        control.Location = new Point(0, 23);
        wrap.Controls.Add(control);
        panel.Controls.Add(wrap);
    }

    private static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(241, 245, 249),
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 42,
            RowTemplate = { Height = 36 }
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(19, 78, 74);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 253, 255);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        return grid;
    }

    private static Label ValueLabel() => new()
    {
        Text = "0",
        Font = new Font("Segoe UI", 22, FontStyle.Bold),
        ForeColor = Ink
    };

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader);
        foreach (DataGridViewColumn c in grid.Columns)
        {
            if (c.Width > 280) c.Width = 280;
            c.FillWeight = Math.Max(40, Math.Min(160, c.Width));
        }
    }

    private static void Clear(params TextBox[] boxes)
    {
        foreach (var b in boxes) b.Clear();
    }
}
