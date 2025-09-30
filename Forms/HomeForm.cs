using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UniversityApp.Models;
namespace UniversityApp
{
    public class HomeForm : Form
    {
        private readonly Student _me;
        private TabControl _tabs = new TabControl(){ Dock = DockStyle.Fill };
        private Label _lblName = new Label(){ AutoSize = true };
        private Label _lblEmail = new Label(){ AutoSize = true };
        private Label _lblTrack = new Label(){ AutoSize = true };
        private PictureBox _avatar = new PictureBox(){ Width = 96, Height = 96, BorderStyle = BorderStyle.FixedSingle };
        private List<Message> _messages;
        private ListBox _lstMsgs = new ListBox(){ Dock = DockStyle.Fill };
        private Button _btnSortDate = new Button(){ Text="Sort by Date" };
        private Button _btnSortStar = new Button(){ Text="Sort by Starred" };
        private Button _btnSortImp = new Button(){ Text="Sort by Important" };
        private TextBox _txtSearch = new TextBox(){ PlaceholderText = "Search by name or student number" };
        private Button _btnSearch = new Button(){ Text="Search" };
        private ListBox _lstPeople = new ListBox(){ Dock = DockStyle.Fill };
        private Button _btnMsg = new Button(){ Text="Send Message" };
        private ListBox _lstCourses = new ListBox(){ Dock = DockStyle.Fill };
        public HomeForm(Student me)
        {
            _me = me;
            Text = $"University App - {_me.Name} ({_me.Role})";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(_tabs);
            InitPersonalTab();
            InitMessagesTab();
            InitSearchTab();
            InitMyCoursesTab();
        }
        private void InitPersonalTab()
        {
            var page = new TabPage("Personal Info");
            var layout = new TableLayoutPanel{ Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            var info = new FlowLayoutPanel{ Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
            _lblName.Text = $"Name: {_me.Name}  |  ID: {_me.Id}";
            _lblEmail.Text = $"Email: {_me.Email}";
            info.Controls.Add(_lblName);
            info.Controls.Add(_lblEmail);
            info.Controls.Add(_lblTrack);
            layout.Controls.Add(info, 0, 0);
            layout.Controls.Add(_avatar, 1, 0);
            page.Controls.Add(layout);
            _tabs.TabPages.Add(page);
        }
        private void InitMessagesTab()
        {
            _messages = DataStore.LoadMessages().Where(m => m.To == _me.Id).ToList();
            var page = new TabPage("Messages");
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 1, RowCount = 2 };
            var btns = new FlowLayoutPanel{ Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btns.Controls.AddRange(new Control[]{ _btnSortDate, _btnSortStar, _btnSortImp });
            panel.Controls.Add(btns, 0, 0);
            panel.Controls.Add(_lstMsgs, 0, 1);
            page.Controls.Add(panel);
            _tabs.TabPages.Add(page);
            _btnSortDate.Click += (s, e) => { _messages = _messages.OrderByDescending(m => m.SentAt).ToList(); RefreshMessages(); };
            _btnSortStar.Click += (s, e) => { _messages = _messages.OrderByDescending(m => m.Starred).ThenByDescending(m=>m.SentAt).ToList(); RefreshMessages(); };
            _btnSortImp.Click += (s, e) => { _messages = _messages.OrderByDescending(m => m.Important).ThenByDescending(m=>m.SentAt).ToList(); RefreshMessages(); };
            RefreshMessages();
        }
        private void RefreshMessages()
        {
            _lstMsgs.Items.Clear();
            var lines = new List<string>();
            foreach (var m in _messages)
            {
                var line = $"{m.SentAt:g} | {(m.Starred? "★":" ")} {(m.Important? "[IMP]":"")} From {m.From}: {m.Body}";
                lines.Add(line);
            }
            foreach (var l in lines) _lstMsgs.Items.Add(l);
        }
        private void InitSearchTab()
        {
            var page = new TabPage("People Search");
            var layout = new TableLayoutPanel{ Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 1, RowCount = 3 };
            var top = new FlowLayoutPanel{ Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            top.Controls.Add(_txtSearch);
            top.Controls.Add(_btnSearch);
            layout.Controls.Add(top, 0, 0);
            layout.Controls.Add(_lstPeople, 0, 1);
            layout.Controls.Add(_btnMsg, 0, 2);
            page.Controls.Add(layout);
            _tabs.TabPages.Add(page);
            _btnSearch.Click += (s, e) => DoSearch();
            _btnMsg.Click += (s, e) => SendMessageToSelected();
        }
        private void DoSearch()
        {
            var q = _txtSearch.Text.Trim().ToLower();
            var studs = DataStore.LoadStudents()
                        .Where(s => s.Id != _me.Id &&
                                    (s.Name.ToLower().Contains(q) || s.StudentNumber.ToLower().Contains(q)))
                        .ToList();
            _lstPeople.Items.Clear();
            foreach (var s in studs)
                _lstPeople.Items.Add($"{s.Name} | #{s.StudentNumber} | {s.Email}");
        }
        private void SendMessageToSelected()
        {
            if (_lstPeople.SelectedItem == null) return;
            var line = _lstPeople.SelectedItem.ToString() ?? "";
            var at = line.IndexOf("| #");
            if (at < 0) return;
            var stNum = line[at+3..].Split('|')[0].Trim();
            var students = DataStore.LoadStudents();
            var to = students.FirstOrDefault(s => s.StudentNumber == stNum);
            if (to == null) return;
            string body = Microsoft.VisualBasic.Interaction.InputBox("Message text:", "Send Message", "Hi!");
            if (string.IsNullOrWhiteSpace(body)) return;
            var msgs = DataStore.LoadMessages();
            msgs.Add(new Message{ From=_me.Id, To=to.Id, Body=body, SentAt=DateTime.Now });
            DataStore.SaveMessages(msgs);
            MessageBox.Show("Message sent.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void InitMyCoursesTab()
        {
            var page = new TabPage("My Courses");
            page.Controls.Add(_lstCourses);
            _tabs.TabPages.Add(page);
            var all = DataStore.LoadCourses();
            var mine = all.Where(c => _me.CurrentCourses.Contains(c.Code)).ToList();
            foreach (var c in mine)
                _lstCourses.Items.Add(c.ToString());
        }
    }
}