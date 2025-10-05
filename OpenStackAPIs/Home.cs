using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenStackAPIs
{
    public partial class Home: UserControl
    {
        OpenStackAPIs mainForm;
        ViewLog viewLog;
        Network network;
        Instance instance;
        Account account;

        public Home(OpenStackAPIs mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            viewLog = new ViewLog(mainForm);
            network = new Network(mainForm, viewLog);
            instance = new Instance(mainForm, viewLog);
            account = new Account(mainForm);

            btnNetwork_Click(null, null);
        }

        private void btnNetwork_Click(object sender, EventArgs e)
        {
            pnContent.Controls.Clear();
            pnContent.Controls.Add(network);
        }

        private void btnInstance_Click(object sender, EventArgs e)
        {
            pnContent.Controls.Clear();
            pnContent.Controls.Add(instance);
        }

        private void lblLog_Click(object sender, EventArgs e)
        {
            viewLog.Show();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            pnContent.Controls.Clear();
            pnContent.Controls.Add(account);
        }
    }
}
