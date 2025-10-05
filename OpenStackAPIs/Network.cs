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
using Newtonsoft.Json;
using System.Net.Http;

namespace OpenStackAPIs
{
    public partial class Network: UserControl
    {
        OpenStackAPIs mainForm;
        ViewLog viewLog;

        private const string NETWORK_API = "https://cloud-network.uitiot.vn/v2.0/networks";
        private const string SUBNET_API = "https://cloud-network.uitiot.vn/v2.0/subnets";
        private const string PORT_API = "https://cloud-network.uitiot.vn/v2.0/ports";

        public Network(OpenStackAPIs mainForm, ViewLog viewLog)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            this.viewLog = viewLog;

            dgvNetworks.AutoGenerateColumns = true;
            dgvNetworks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void setviewLog(ViewLog viewLog)
        {
            this.viewLog = viewLog;
        }

        public class NetworkEntry
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Status { get; set; }
            public string SubnetIds { get; set; }
            public bool AdminStateUp { get; set; }
        }

        private class SubnetItem
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => $"{Name} ({Id})";
        }

        public class LogEntry
        {
            public DateTime Time { get; set; }
            public string Action { get; set; }
            public string Status { get; set; }
            public string Detail { get; set; }
        }

        private async Task LoadNetworksAsync()
        {
            string token = mainForm.tokenUser;
            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Load Networks", "FAIL", "Token rỗng. Hãy đăng nhập.");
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
                using (var req = new HttpRequestMessage(HttpMethod.Get, NETWORK_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (!res.IsSuccessStatusCode)
                        {
                            viewLog.WriteLog("Load Networks", "FAIL",
                                $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                            return;
                        }

                        var jo = JObject.Parse(resBody);
                        var networkList = jo["networks"]
                            .Select(n => new NetworkEntry
                            {
                                Id = (string)n["id"],
                                Name = (string)n["name"],
                                Status = (string)n["status"],
                                SubnetIds = string.Join(", ", n["subnets"].Select(s => (string)s)),
                                AdminStateUp = (bool)n["admin_state_up"]
                            })
                            .ToList();

                        dgvNetworks.DataSource = new BindingList<NetworkEntry>(networkList);

                        viewLog.WriteLog("Load Networks", "OK",
                            $"Loaded {networkList.Count} network(s)");
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Load Networks", "ERROR", ex.Message);
                MessageBox.Show("Lỗi load networks: " + ex.Message);
            }
        }

        private async void tbPortNetID_Leave(object sender, EventArgs e)
        {
            string token = mainForm.tokenUser;
            string netId = tbPortNetID.Text.Trim();
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(netId))
                await LoadSubnetsForNetworkAsync(token, netId);
        }

        private async Task LoadSubnetsForNetworkAsync(string token, string networkId)
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            using (var http = new HttpClient(handler))
            using (var req = new HttpRequestMessage(HttpMethod.Get, $"{SUBNET_API}?network_id={networkId}"))
            {
                req.Headers.Add("X-Auth-Token", token);

                using (var res = await http.SendAsync(req))
                {
                    string body = await res.Content.ReadAsStringAsync();
                    if (!res.IsSuccessStatusCode)
                    {
                        viewLog.WriteLog("List Subnets", "FAIL", $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {body}");
                        return;
                    }

                    var jo = Newtonsoft.Json.Linq.JObject.Parse(body);
                    var items = jo["subnets"]
                                .Select(s => new SubnetItem
                                {
                                    Id = (string)s["id"],
                                    Name = (string)s["name"]
                                })
                                .ToList();

                    cbSubnet.DataSource = items;
                    cbSubnet.DisplayMember = nameof(SubnetItem.Name);
                    cbSubnet.ValueMember = nameof(SubnetItem.Id);

                    viewLog.WriteLog("List Subnets", "OK", $"Loaded {items.Count} subnet(s) for network {networkId}");
                }
            }
        }

        private async void Network_Load(object sender, EventArgs e)
        {
            await LoadNetworksAsync();
        }

        private async void btnCreateNetwork_Click(object sender, EventArgs e)
        {
            string token = mainForm.tokenUser;
            string networkName = tbNameNetwork.Text.Trim();
            if (string.IsNullOrWhiteSpace(token)) 
            {
                viewLog.WriteLog("Create Network", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return; 
            }
            if (string.IsNullOrWhiteSpace(networkName)) 
            {
                viewLog.WriteLog("Create Network", "FAIL", "Network name trống.");
                return; 
            }

            var body = new
            {
                network = new
                {
                    name = networkName,
                    admin_state_up = true
                }
            };

            try
            {
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Post, NETWORK_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    var jsonSettings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                    string json = JsonConvert.SerializeObject(body, jsonSettings);

                    req.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();
                        if (res.IsSuccessStatusCode)
                        {
                            var obj = JObject.Parse(resBody);
                            string id = (string)obj["network"]["id"];
                            string name = (string)obj["network"]["name"];
                            string status = (string)obj["network"]["status"];

                            await LoadNetworksAsync();
                            viewLog.WriteLog("Create Network", "OK", $"id={id}; name={name}; status={status}");
                        }
                        else
                        {
                            viewLog.WriteLog("Create Network", "FAIL", $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Create Network", "ERROR", ex.Message);
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private async void btnCreateSubnet_Click(object sender, EventArgs e)
        {
            string token = mainForm.tokenUser;
            string name = tbNameSubnet.Text.Trim();
            string networkId = tbNetworkID.Text.Trim();
            string cidr = tbAddress.Text.Trim();
            string gateway = tbGateway.Text.Trim();

            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Create Subnet", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }
            if (string.IsNullOrWhiteSpace(networkId))
            {
                viewLog.WriteLog("Create Subnet", "FAIL", "Thiếu network_id.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(cidr))
            {
                viewLog.WriteLog("Create Subnet", "FAIL", "Subnet name/CIDR trống.");
                return;
            }

            var body = new
            {
                subnet = new
                {
                    name = name,
                    network_id = networkId,
                    ip_version = 4,
                    cidr = cidr,
                    enable_dhcp = true,
                    gateway_ip = string.IsNullOrWhiteSpace(gateway) ? null : gateway,
                    dns_nameservers = new[] { "8.8.8.8", "8.8.4.4" }
                }
            };

            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Post, SUBNET_API))
                {
                    req.Headers.Add("X-Auth-Token", token);

                    var jsonSettings = new Newtonsoft.Json.JsonSerializerSettings
                    {
                        NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
                    };
                    string json = Newtonsoft.Json.JsonConvert.SerializeObject(body, jsonSettings);
                    req.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            var jo = Newtonsoft.Json.Linq.JObject.Parse(resBody);
                            string id = (string)jo["subnet"]["id"];
                            string scid = (string)jo["subnet"]["cidr"];
                            string gw = (string)jo["subnet"]["gateway_ip"];

                            await LoadNetworksAsync();
                            viewLog.WriteLog("Create Subnet", "OK", $"id={id}; cidr={scid}; gw={gw}");
                        }
                        else
                        {
                            viewLog.WriteLog("Create Subnet", "FAIL", $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Create Subnet", "ERROR", ex.Message);
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async void btnCreatePort_Click(object sender, EventArgs e)
        {
            string token = mainForm.tokenUser;
            string portName = tbNamePort.Text.Trim();
            string networkId = tbPortNetID.Text.Trim();
            string fixedIp = tbFixedID.Text.Trim();

            string subnetId = null;
            if (cbSubnet.SelectedItem is SubnetItem si) subnetId = si.Id;
            else if (cbSubnet.SelectedValue != null) subnetId = cbSubnet.SelectedValue.ToString();

            if (string.IsNullOrWhiteSpace(token))
            {
                viewLog.WriteLog("Create Port", "FAIL", "Token rỗng. Hãy đăng nhập.");
                return;
            }
            if (string.IsNullOrWhiteSpace(networkId))
            {
                viewLog.WriteLog("Create Port", "FAIL", "Thiếu Network ID.");
                return;
            }
            if (string.IsNullOrWhiteSpace(subnetId))
            {
                viewLog.WriteLog("Create Port", "FAIL", "Chưa chọn Subnet.");
                return;
            }
            if (string.IsNullOrWhiteSpace(portName))
            {
                viewLog.WriteLog("Create Port", "FAIL", "Tên Port trống.");
                return;
            }

            try
            {
                var fixedIpObj = new JObject
                {
                    ["subnet_id"] = subnetId
                };
                if (!string.IsNullOrWhiteSpace(fixedIp))
                    fixedIpObj["ip_address"] = fixedIp;

                var portObj = new JObject
                {
                    ["name"] = portName,
                    ["network_id"] = networkId,
                    ["admin_state_up"] = true,
                    ["fixed_ips"] = new JArray(fixedIpObj)
                };

                var body = new JObject
                {
                    ["port"] = portObj
                };

                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var http = new HttpClient(handler))
                using (var req = new HttpRequestMessage(HttpMethod.Post, PORT_API))
                {
                    req.Headers.Add("X-Auth-Token", token);
                    req.Content = new StringContent(body.ToString(), Encoding.UTF8, "application/json");

                    using (var res = await http.SendAsync(req))
                    {
                        string resBody = await res.Content.ReadAsStringAsync();

                        if (res.IsSuccessStatusCode)
                        {
                            var jo = Newtonsoft.Json.Linq.JObject.Parse(resBody);
                            string id = (string)jo["port"]["id"];
                            string mac = (string)jo["port"]["mac_address"];
                            var ips = jo["port"]["fixed_ips"]
                                            .Select(ip => (string)ip["ip_address"])
                                            .ToArray();
                            
                            await LoadNetworksAsync();
                            viewLog.WriteLog("Create Port", "OK",
                                $"id={id}; mac={mac}; ips=[{string.Join(", ", ips)}]; net={networkId}; subnet={subnetId}");
                        }
                        else
                        {
                            viewLog.WriteLog("Create Port", "FAIL",
                                $"HTTP {(int)res.StatusCode} {res.ReasonPhrase} | {resBody}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                viewLog.WriteLog("Create Port", "ERROR", ex.Message);
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnClearSubnet_Click(object sender, EventArgs e)
        {
            tbNameSubnet.Clear();
            tbNetworkID.Clear();
            tbAddress.Clear();
            tbGateway.Clear();
        }

        private void btnClearPort_Click(object sender, EventArgs e)
        {
            tbNamePort.Clear();
            tbFixedID.Clear();
            tbPortNetID.Clear();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadNetworksAsync();
        }
    }
}
