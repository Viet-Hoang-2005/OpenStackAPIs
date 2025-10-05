using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using static OpenStackAPIs.Network;

namespace OpenStackAPIs
{
    public partial class Instance : UserControl
    {
        OpenStackAPIs mainForm;
        ViewLog viewLog;

        private const string IMAGES_API = "https://cloud-image.uitiot.vn/v2/images";
        private const string FLAVORS_API = "https://cloud-compute.uitiot.vn/v2.1/flavors";
        private const string SERVERS_API = "https://cloud-compute.uitiot.vn/v2.1/servers";
        private const string SECURITY_GROUP_API = "https://cloud-network.uitiot.vn/v2.0/security-groups";
        private const string KEYPAIR_LIST_API = "https://cloud-compute.uitiot.vn/v2.1/os-keypairs";

        public Instance(OpenStackAPIs mainForm, ViewLog viewLog)
        {
            InitializeComponent();
            this.viewLog = viewLog;
            this.mainForm = mainForm;
        }

        public void setviewLog(ViewLog viewLog)
        {
            this.viewLog = viewLog;
        }
        public class InstanceEntry
        {
            public string Id { get; set; }
            public string Name { get; set; }
        }


        private async void Instance_Load(object sender, EventArgs e)
        {
            dgvInstance.AutoGenerateColumns = true;
            dgvInstance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var token = mainForm.tokenUser;
            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Load Token", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }

            await LoadImagesAsync(token);
            await LoadFlavorsAsync(token);
            await LoadSecurityGroupsAsync(token);
            await LoadKeyPairsAsync(token);
            await LoadInstancesAsync(token);
        }

        private async Task LoadImagesAsync(string token)
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Get, IMAGES_API))
                {
                    req.Headers.Add("X-Auth-Token", token);
                    using (var res = await http.SendAsync(req))
                    {
                        string body = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Images", "FAIL", $"Status: {(int)res.StatusCode}, Body: {body}");
                            return;
                        }

                        var jo = JObject.Parse(body);
                        var list = jo["images"]
                            .Select(i => new
                            {
                                id = (string)i["id"],
                                name = (string)i["name"]
                            })
                            .OrderBy(x => x.name)
                            .ToList();

                        cbImages.DataSource = list;
                        cbImages.DisplayMember = "name";
                        cbImages.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load images: " + ex.Message);
            }
        }

        private async Task LoadFlavorsAsync(string token)
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Get, FLAVORS_API))
                {
                    req.Headers.Add("X-Auth-Token", token);
                    using (var res = await http.SendAsync(req))
                    {
                        string body = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Flavors", "FAIL", $"Status: {(int)res.StatusCode}, Body: {body}");
                            return;
                        }

                        var jo = JObject.Parse(body);
                        var list = jo["flavors"]
                            .Select(f => new
                            {
                                id = (string)f["id"],
                                name = (string)f["name"]
                            })
                            .OrderBy(x => x.name)
                            .ToList();

                        cbFlavors.DataSource = list;
                        cbFlavors.DisplayMember = "name";
                        cbFlavors.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load flavors: " + ex.Message);
            }
        }

        private async Task LoadSecurityGroupsAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Load Security Groups", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }

            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Get, SECURITY_GROUP_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Security Groups", "FAIL",
                                $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                            return;
                        }

                        var jo = JObject.Parse(resBody);
                        var list = jo["security_groups"]
                            .Select(sg => new
                            {
                                Id = (string)sg["id"],
                                Name = (string)sg["name"]
                            })
                            .OrderBy(sg => sg.Name)
                            .ToList();

                        cbSecurityGroup.DataSource = list;
                        cbSecurityGroup.DisplayMember = "Name";
                        cbSecurityGroup.ValueMember = "Name";

                        viewLog.WriteLog("Load Security Groups", "OK", $"Loaded {list.Count} security group(s)");
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Load Security Groups", "ERROR", ex.Message);
                MessageBox.Show("Lỗi load Security Groups: " + ex.Message);
            }
        }

        private async Task LoadKeyPairsAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Load Key Pairs", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }

            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Get, KEYPAIR_LIST_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Key Pairs", "FAIL",
                                $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                            return;
                        }

                        var jo = JObject.Parse(resBody);
                        var list = jo["keypairs"]
                            .Select(k => new
                            {
                                Name = (string)k["keypair"]["name"],
                                Fingerprint = (string)k["keypair"]["fingerprint"]
                            })
                            .OrderBy(k => k.Name)
                            .ToList();

                        cbKeyPairs.DataSource = list;
                        cbKeyPairs.DisplayMember = "Name";
                        cbKeyPairs.ValueMember = "Name";

                        viewLog.WriteLog("Load Key Pairs", "OK", $"Loaded {list.Count} key pair(s)");
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Load Key Pairs", "ERROR", ex.Message);
                MessageBox.Show("Lỗi load Key Pairs: " + ex.Message);
            }
        }

        private async Task LoadInstancesAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Load Instances", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }

            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Get, SERVERS_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Instances", "FAIL", $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                            return;
                        }

                        if (string.IsNullOrEmpty(resBody))
                        {
                            viewLog.WriteLog("Load Instances", "FAIL", "API response body is empty.");
                            return;
                        }

                        var jo = JObject.Parse(resBody);
                        if (jo["servers"] == null)
                        {
                            viewLog.WriteLog("Load Instances", "FAIL", "No instances found.");
                            return;
                        }

                        var list = jo["servers"]
                            .Select(s => new InstanceEntry
                            {
                                Id = (string)s["id"],
                                Name = (string)s["name"],
                            })
                            .ToList();

                        dgvInstance.DataSource = new BindingList<InstanceEntry>(list);
                        viewLog.WriteLog("Load Instances", "OK", $"Loaded {list.Count} instance(s)");
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Load Instances", "ERROR", ex.Message);
                MessageBox.Show("Lỗi load instances: " + ex.Message);
            }
        }


        private async void btnCreate_Click(object sender, EventArgs e)
        {
            string token = mainForm.tokenUser;
            string name = tbName.Text.Trim();
            string portId = tbPortID.Text.Trim();

            string imageId = cbImages.SelectedValue?.ToString();
            string flavorId = cbFlavors.SelectedValue?.ToString();

            string secGroup = cbSecurityGroup.SelectedValue != null
                                ? cbSecurityGroup.SelectedValue.ToString()
                                : (cbSecurityGroup.Text ?? "").Trim();

            string keyPairName = cbKeyPairs.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Create Instance", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(imageId) ||
                string.IsNullOrWhiteSpace(flavorId) ||
                string.IsNullOrWhiteSpace(portId))
            {
                viewLog.WriteLog("Create Instance", "FAIL", "Vui lòng nhập Name và chọn Image, Flavor, Port ID.");
                return;
            }

            try
            {
                var networks = new JArray { new JObject { ["port"] = portId } };

                string userDataB64 = null;
                if (tbCustomScript != null && !string.IsNullOrWhiteSpace(tbCustomScript.Text))
                {
                    var bytes = Encoding.UTF8.GetBytes(tbCustomScript.Text);
                    userDataB64 = Convert.ToBase64String(bytes);

                    if (bytes.Length > 60 * 1024)
                    {
                        viewLog.WriteLog("Create Instance", "WARN",
                            $"Custom script ~{bytes.Length} bytes. Nova thường giới hạn ~64KB.");
                    }
                }

                var server = new JObject
                {
                    ["name"] = name,
                    ["imageRef"] = imageId,
                    ["flavorRef"] = flavorId,
                    ["networks"] = networks
                };

                if (!string.IsNullOrWhiteSpace(secGroup))
                    server["security_groups"] = new JArray(new JObject { ["name"] = secGroup });

                if (!string.IsNullOrEmpty(userDataB64))
                    server["user_data"] = userDataB64;

                if (!string.IsNullOrWhiteSpace(keyPairName))
                    server["key_name"] = keyPairName;

                var body = new JObject { ["server"] = server };

                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Post, SERVERS_API))
                {
                    req.Headers.Add("X-Auth-Token", token);
                    req.Content = new StringContent(body.ToString(), Encoding.UTF8, "application/json");

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (res.IsSuccessStatusCode)
                        {
                            var jo = JObject.Parse(resBody);
                            string serverId = (string)jo["server"]?["id"] ?? "(unknown)";

                            await LoadInstancesAsync(token);
                            viewLog.WriteLog("Create Instance", "SUCCESS",
                                $"Name={name}; ID={serverId}; Image={imageId}; Flavor={flavorId}; Port={portId}; " +
                                (userDataB64 != null ? "user_data=YES" : "user_data=NO") +
                                (keyPairName != null ? $" key_name={keyPairName}" : ""));
                        }
                        else
                        {
                            viewLog.WriteLog("Create Instance", "FAIL",
                                $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Create Instance", "ERROR", ex.Message);
                MessageBox.Show("Lỗi tạo instance: " + ex.Message);
            }
        }
    }
}