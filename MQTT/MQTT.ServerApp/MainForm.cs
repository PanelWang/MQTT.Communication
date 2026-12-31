using MQTTnet.Protocol;
using MQTTnet.Server;
using System.Net;
using System.Text;

namespace MQTT.ServerApp
{
    public partial class MainForm : Form
    {
        private MqttServer broker =null!;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (broker != null)
            {
                await broker.StopAsync();
            }
        }

        private async void Btn_Open_Click(object sender, EventArgs e)
        {
            await SetStatus(true);
            try
            {
                string ip = Tb_IP.Text.Trim();
                string port = Tb_Port.Text.Trim();
                string user = Tb_User.Text.Trim();
                string password = Tb_Password.Text.Trim();

                if(string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(port) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("请输入完整配置信息！");
                    return;
                }

                var options = new MqttServerOptionsBuilder()
                    .WithDefaultEndpoint()
                    .WithDefaultEndpointBoundIPAddress(IPAddress.Parse(ip))
                    .WithDefaultEndpointPort(int.Parse(port))
                    .Build();

                var factory = new MqttServerFactory();
                broker = factory.CreateMqttServer(options);

                //连接验证
                broker.ValidatingConnectionAsync += Broker_ValidatingConnectionAsync;
                //客户端连接
                broker.ClientConnectedAsync += Broker_ClientConnectedAsync;
                //客户端断开连接
                broker.ClientDisconnectedAsync += Broker_ClientDisconnectedAsync;
                //拦截发布消息
                broker.InterceptingPublishAsync += Broker_InterceptingPublishAsync;
                //拦截订阅消息
                broker.InterceptingSubscriptionAsync += Broker_InterceptingSubscriptionAsync;
                //客户端订阅主题
                broker.ClientSubscribedTopicAsync += Broker_ClientSubscribedTopicAsync;

                await broker.StartAsync();

                await AddLog($"MQTT Server {ip}:{port} 启动成功");
            }
            catch (Exception ex)
            {
                await AddLog($"MQTT Server 启动失败，{ex.Message}");
                await SetStatus(false);
            }
        }

        private async Task Broker_ClientSubscribedTopicAsync(ClientSubscribedTopicEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 订阅成功，Topic：{arg.TopicFilter.Topic}");
        }

        private async Task Broker_InterceptingSubscriptionAsync(InterceptingSubscriptionEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 订阅请求，Topic：{arg.TopicFilter.Topic}，QoS：{arg.TopicFilter.QualityOfServiceLevel}");
        }

        private async Task Broker_InterceptingPublishAsync(InterceptingPublishEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 发送消息：{arg.ApplicationMessage.Topic} {Encoding.UTF8.GetString(arg.ApplicationMessage.Payload)}");
        }

        private async Task Broker_ClientDisconnectedAsync(ClientDisconnectedEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 断开连接，ReasonCode：{arg.ReasonCode}，ReasonString：{arg.ReasonString}");
            var clients = await broker.GetClientsAsync();
            await SetCount(clients.Count);
        }

        private async Task Broker_ClientConnectedAsync(ClientConnectedEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 连接成功，Protocol：{arg.ProtocolVersion}");
            var clients = await broker.GetClientsAsync();
            await SetCount(clients.Count);
        }

        private async Task Broker_ValidatingConnectionAsync(ValidatingConnectionEventArgs arg)
        {
            await AddLog($"客户端 {arg.ClientId} 连接验证，用户名：{arg.UserName}，IP：{arg.RemoteEndPoint}");
            if (Cb_Enable.Checked)
            {
                if(!arg.UserName.Equals(Tb_User.Text.Trim()) || !arg.Password.Equals(Tb_Password.Text.Trim()))
                {
                    arg.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                    arg.ReasonString = "用户名或密码错误";
                }
                else
                {
                    arg.ReasonCode = MqttConnectReasonCode.Success;
                }
            }
            else
            {
                arg.ReasonCode = MqttConnectReasonCode.Success;
            }
        }

        private async void Btn_Close_Click(object sender, EventArgs e)
        {
            if (broker != null)
            {
                await broker.StopAsync();
            }
            await SetCount(0);
            await SetStatus(false);
        }

        private async Task AddLog(string message)
        {
            await Rtb_Message.InvokeAsync(() =>
            {
                Rtb_Message.AppendText($"{DateTime.Now:HH:mm:ss} {message}{Environment.NewLine}");
            });
        }

        private async Task SetCount(int count)
        {
            await this.InvokeAsync(() =>
            {
                Tssl_Count.Text = $"客户端数量：{count}";
            });
        }

        private async Task SetStatus(bool isConnected)
        {
            await this.InvokeAsync(() =>
            {
                Btn_Open.Enabled = !isConnected;
                Btn_Close.Enabled = isConnected;
                Cb_Enable.Enabled = !isConnected;
            });
        }
    }
}
