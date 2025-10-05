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
    public partial class Account: UserControl
    {
        OpenStackAPIs mainForm;
        public Account(OpenStackAPIs mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            mainForm.pnHome.Controls.Clear();
            mainForm.pnLogin.Visible = true;
            mainForm.showLogin();
        }

        private void Account_Load(object sender, EventArgs e)
        {
            tbUserName.Text = mainForm.userName;
            tbUserID.Text = mainForm.userId;
            tbProjectName.Text = mainForm.projectName;
            tbProjectID.Text = mainForm.projectId;
        }
    }
}
