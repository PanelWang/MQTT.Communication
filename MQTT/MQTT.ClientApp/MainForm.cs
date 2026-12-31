using MQTTnet;
using MQTTnet.Protocol;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace MQTT.ClientApp
{
    public partial class MainForm : Form
    {
        private IMqttClient client = null!;
        private MqttClientFactory factory = null!;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CbQoS.Items.AddRange(Enum.GetNames(typeof(MqttQualityOfServiceLevel)));
            CbQoS.SelectedIndex = 0;
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (client != null)
            {
                await client.DisconnectAsync();
            }
        }

        private async void Btn_Connect_Click(object sender, EventArgs e)
        {
            string ip = Tb_IP.Text.Trim();
            string port = Tb_Port.Text.Trim();
            string user = Tb_User.Text.Trim();
            string password = Tb_Password.Text.Trim();
            bool isValid = Cb_Enable.Checked;

            if(string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(port))
            {
                MessageBox.Show("请输入完整配置信息.");
                return;
            }
            if(isValid && (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password)))
            {
                MessageBox.Show("请输入账号和密码.");
                return;
            }

            await SetStatus(true);

            factory = new MqttClientFactory();
            client = factory.CreateMqttClient();
            var clientId = $"Client-{Guid.NewGuid():N}";

            var options = new MqttClientOptionsBuilder()
                .WithClientId(clientId)
                .WithTcpServer(ip, int.Parse(port))
                .WithCleanSession(true)
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(30))
                .Build();

            if (isValid)
            {
                options.Credentials = new MqttClientCredentials(user, Encoding.Default.GetBytes(password));
            }

            client.ConnectedAsync += Client_ConnectedAsync;
            client.DisconnectedAsync += Client_DisconnectedAsync;
            client.ApplicationMessageReceivedAsync += Client_ApplicationMessageReceivedAsync;

            try
            {
                await client.ConnectAsync(options);
            }
            catch (Exception ex)
            {
                await SetStatus(false);
                await AddLog($"建立连接失败，{ex.Message}");
            }
        }

        private async Task Client_DisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            if(arg.ClientWasConnected)
            {
                await AddLog($"服务端连接断开，原因为：{arg.Reason}");
            }
            else
            {
                await AddLog($"服务端连接失败，原因为：{arg.Reason}");
            }

            //如果需要重连，可以在这里实现重连逻辑
        }

        private async Task Client_ConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            await AddLog($"服务端连接成功，连接结果为：{arg.ConnectResult.ResultCode}");
        }

        private async Task Client_ApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs arg)
        {
            await AddLog($"收到消息，主题：{arg.ApplicationMessage.Topic}，QoS：{arg.ApplicationMessage.QualityOfServiceLevel}，Retain：{arg.ApplicationMessage.Retain}");
            await AddLog($"消息内容：{Encoding.UTF8.GetString(arg.ApplicationMessage.Payload)}");
        }

        private async void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            if (client != null)
            {
                await client.DisconnectAsync();
            }
            await SetStatus(false);
        }

        private async void Btn_Subscript_Click(object sender, EventArgs e)
        {
            try
            {
                string topic = Tb_Topic.Text.Trim();
                string? qosString = CbQoS.SelectedItem?.ToString();
                var qos = (MqttQualityOfServiceLevel)Enum.Parse(typeof(MqttQualityOfServiceLevel), qosString ?? "AtMostOnce");
                var result = await SubscribeAsync(client, topic, qos);
                if (string.IsNullOrEmpty(result.ReasonString))
                {
                    await AddLog($"订阅主题：{topic} 成功，QoS：{qos}");

                }
                else
                {
                    await AddLog($"订阅主题：{topic} 失败，原因：{result.ReasonString}");
                }
            }
            catch (Exception ex)
            {
                await AddLog($"订阅主题异常：{ex.Message}");
            }
        }

        private async void Btn_UnSubscript_Click(object sender, EventArgs e)
        {
            try
            {
                string topic = Tb_Topic.Text.Trim();
                var result = await UnsubscribeAsync(client, topic);
                if (string.IsNullOrEmpty(result.ReasonString))
                {
                    await AddLog($"取消订阅主题：{topic} 成功");
                }
                else
                {
                    await AddLog($"取消订阅主题：{topic} 失败，原因：{result.ReasonString}");
                }
            }
            catch (Exception ex)
            {
                await AddLog($"取消订阅主题异常：{ex.Message}");
            }
        }

        private async void Btn_Send_Click(object sender, EventArgs e)
        {
            string topic = Tb_Topic.Text.Trim();
            string payload = Rtb_Content.Text.Trim();
            var qos = (MqttQualityOfServiceLevel)Enum.Parse(typeof(MqttQualityOfServiceLevel), CbQoS.SelectedItem?.ToString() ?? "AtMostOnce");
            var result = await PublishAsync(client, topic, payload, qos, false);
            await AddLog($"发布消息，主题：{topic}，QoS：{qos}，Retain：{false}，结果：{result?.ReasonString}");
        }


        private async Task<MqttClientPublishResult> PublishAsync(IMqttClient mqttClient, string topic, string payload, MqttQualityOfServiceLevel qos, bool retain)
        {
            var msg = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payload)
                .WithQualityOfServiceLevel(qos)
                .WithRetainFlag(retain)
                .Build();
            return await mqttClient.PublishAsync(msg);
        }

        private async Task<MqttClientSubscribeResult> SubscribeAsync(IMqttClient mqttClient, string topic, MqttQualityOfServiceLevel qos)
        {
            var subscribeOptions = factory.CreateSubscribeOptionsBuilder()
                .WithTopicFilter(f => f.WithTopic(topic).WithQualityOfServiceLevel(qos))
                .Build();
            return await mqttClient.SubscribeAsync(subscribeOptions);
        }

        private async Task<MqttClientUnsubscribeResult> UnsubscribeAsync(IMqttClient mqttClient, string topic)
        {
            var unsubscribeOptions = factory.CreateUnsubscribeOptionsBuilder()
                .WithTopicFilter(topic)
                .Build();
            return await mqttClient.UnsubscribeAsync(unsubscribeOptions);
        }

        private async Task SetStatus(bool isConnected)
        {
            await this.InvokeAsync(() =>
            {
                Btn_Connect.Enabled = !isConnected;
                Btn_DisConnect.Enabled = isConnected;
                Btn_Subscript.Enabled = isConnected;
                Btn_UnSubscript.Enabled = isConnected;
                Btn_Send.Enabled = isConnected;
                Cb_Enable.Enabled = !isConnected;
            });
        }

        private async Task AddLog(string message)
        {
            await Rtb_Message.InvokeAsync(() =>
            {
                Rtb_Message.AppendText($"{DateTime.Now:HH:mm:ss} {message}{Environment.NewLine}");
            });
        }
    }
}
