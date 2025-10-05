using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenStackAPIs
{
    public partial class Login: UserControl
    {
        OpenStackAPIs mainForm;
        public Login(OpenStackAPIs mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbNameUser.Text.Trim();
            string password = tbPassword.Text.Trim();
            string domain = tbDomain.Text.Trim();

            string ks = "https://cloud-identity.uitiot.vn/v3/auth/tokens";

            var bodyUnscoped = new
            {
                auth = new
                {
                    identity = new
                    {
                        methods = new[] { "password" },
                        password = new
                        {
                            user = new
                            {
                                domain = new { name = domain },
                                name = username,
                                password = password
                            }
                        }
                    }
                }
            };

            try
            {
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

                using (var http = new HttpClient(handler))
                {
                    string jsonUn = JsonConvert.SerializeObject(bodyUnscoped);
                    using (var req1 = new HttpRequestMessage(HttpMethod.Post, ks))
                    {
                        req1.Content = new StringContent(jsonUn, Encoding.UTF8, "application/json");
                        using (var res1 = await http.SendAsync(req1))
                        {
                            if (!res1.IsSuccessStatusCode)
                            {
                                MessageBox.Show($"Login thất bại (unscoped): {(int)res1.StatusCode}\n{await res1.Content.ReadAsStringAsync()}");
                                return;
                            }

                            if (!res1.Headers.TryGetValues("X-Subject-Token", out var vals1))
                            {
                                MessageBox.Show("Không thấy X-Subject-Token (unscoped).");
                                return;
                            }

                            string unscopedToken = vals1.First();
                            string userInfoJson = await res1.Content.ReadAsStringAsync();
                            var joUser = JObject.Parse(userInfoJson);
                            
                            string userId = (string)joUser["token"]["user"]["id"];
                            string userNameResp = (string)joUser["token"]["user"]["name"];

                            using (var reqProjects = new HttpRequestMessage(HttpMethod.Get, "https://cloud-identity.uitiot.vn/v3/auth/projects"))
                            {
                                reqProjects.Headers.Add("X-Auth-Token", unscopedToken);
                                using (var resProj = await http.SendAsync(reqProjects))
                                {
                                    if (!resProj.IsSuccessStatusCode)
                                    {
                                        MessageBox.Show($"Không lấy được danh sách projects: {(int)resProj.StatusCode}\n{await resProj.Content.ReadAsStringAsync()}");
                                        return;
                                    }

                                    var joProj = JObject.Parse(await resProj.Content.ReadAsStringAsync());
                                    var firstProj = joProj["projects"]?.FirstOrDefault();
                                    if (firstProj == null)
                                    {
                                        MessageBox.Show("Tài khoản không có project nào.");
                                        return;
                                    }

                                    string projectId = (string)firstProj["id"];
                                    string projectName = (string)firstProj["name"];

                                    var bodyScoped = new
                                    {
                                        auth = new
                                        {
                                            identity = new
                                            {
                                                methods = new[] { "token" },
                                                token = new { id = unscopedToken }
                                            },
                                            scope = new
                                            {
                                                project = new { id = projectId }
                                            }
                                        }
                                    };

                                    string jsonSc = JsonConvert.SerializeObject(bodyScoped);
                                    using (var req2 = new HttpRequestMessage(HttpMethod.Post, ks))
                                    {
                                        req2.Content = new StringContent(jsonSc, Encoding.UTF8, "application/json");
                                        using (var res2 = await http.SendAsync(req2))
                                        {
                                            if (!res2.IsSuccessStatusCode)
                                            {
                                                MessageBox.Show($"Login thất bại (scoped): {(int)res2.StatusCode}\n{await res2.Content.ReadAsStringAsync()}");
                                                return;
                                            }

                                            if (!res2.Headers.TryGetValues("X-Subject-Token", out var vals2))
                                            {
                                                MessageBox.Show("Không thấy X-Subject-Token (scoped).");
                                                return;
                                            }

                                            string scopedToken = vals2.First();

                                            mainForm.tokenUser = scopedToken;
                                            mainForm.userId = userId;
                                            mainForm.userName = userNameResp;
                                            mainForm.projectId = projectId;
                                            mainForm.projectName = projectName;

                                            Home home = new Home(mainForm);
                                            mainForm.pnLogin.Controls.Clear();
                                            mainForm.pnLogin.Visible = false;

                                            mainForm.pnHome.Controls.Clear();
                                            mainForm.pnHome.Controls.Add(home);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void tbNameUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
        private void tbPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void btnViewPass_Click(object sender, EventArgs e)
        {
            btnViewPass.Checked = !btnViewPass.Checked;
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;
            lbViewPassword.Text = !btnViewPass.Checked ? "Hiện" : "Ẩn";
        }
    }
}
