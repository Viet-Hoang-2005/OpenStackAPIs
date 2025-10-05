using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OpenStackAPIs.Network;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OpenStackAPIs
{
    public partial class ViewLog: Form
    {
        OpenStackAPIs mainForm;
        private readonly BindingList<LogEntry> Logs = new BindingList<LogEntry>();
        public ViewLog(OpenStackAPIs mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            
            dgvLog.AutoGenerateColumns = true;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void WriteLog(string action, string status, string detail)
        {
            Logs.Add(new LogEntry
            {
                Time = DateTime.Now,
                Action = action,
                Status = status,
                Detail = detail
            });

            dgvLog.DataSource = Logs;
            if (dgvLog.Rows.Count > 0)
            {
                dgvLog.FirstDisplayedScrollingRowIndex = dgvLog.Rows.Count - 1;
            }
        }

        private void ViewLog_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }
    }
}
