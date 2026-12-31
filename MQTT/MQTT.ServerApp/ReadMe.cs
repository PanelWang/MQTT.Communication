using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MQTT.ServerApp
{
    internal class ReadMe
    {
        /***
         * MQTT(Message Queueing Telemetry Transport，消息队列遥测传输)
         * 本质上属于应用层通信协议，传输层依托TCP/IP协议，主要用于物联网的消息传输，最小单位是位(bit)
         * 
         * 主要特点：
         * MQTT协议为轻量级、低开销协议，报文最小长度2字节，采用二进制格式，可大幅度减少宽带消耗
         * MQTT协议采用发布/订阅通信模式
         * MQTT协议依靠QoS(服务质量)等级实现消息可靠传递，提供至多一次、至少一次、恰好一次三种服务质量等级
         * 
         * MQTT协议数据包 = 固定头(Fixed Header) + 可变头(Variable Header) + 消息体(Payload)
         * 固定头：所有MQTT报文都有，用于表示数据包类型及标识位，通过数据包剩余长度来表明数据包大小
         * 可变头：部分MQTT报文有，数据包类型决定了可变头是否存在及其具体内容
         * 消息体：部分MQTT报文有，存储消息的具体数据
         * 
         * 固定头格式 = 第一个字节(高4位定义数据包类型[7-4]，低4位定义标识位[3-0]) + 第二个字节(存放数据包剩余长度)
         * 
         * 数据包类型：
         * RESERVED(0) - 保留
         * CONNECT(1) - 连接请求(Client 到 Broker)           标识位：0000
         * CONNACK(2) - 确认连接(Broker 到 Client)           标识位：0000
         * PUBLISH(3) - 发布消息(双向)                       标识位：DUP(3) + QoS(2) + QoS(1) + RETAIN(0)
         * PUBACK(4) - 发布确认(双向)                        标识位：0000
         * PUBREC(5) - 发布的消息已接收(双向)                标识位：0000
         * PUBREL(6) - 发布的消息已释放(双向)                标识位：0010
         * PUBCOMP(7) - 发布的消息已完成(双向)               标识位：0000
         * SUBSCRIBE(8) - 订阅请求(Client 到 Broker)         标识位：0010
         * SUBACK(9) - 订阅确认(Broker 到 Client)            标识位：0000
         * UNSUBSCRIBE(10) - 取消订阅(Client 到 Broker)      标识位：0010
         * UNSUBACK(11) - 取消订阅确认(Broker 到 Client)     标识位：0000
         * PINGREQ(12) - 心跳请求(Client 到 Broker)          标识位：0000
         * PINGRESP(13) - 心跳响应(Broker 到 Client)         标识位：0000
         * DISCONNECT(14) - 断开连接(Client 到 Broker)       标识位：0000
         * AUTH(15) - 认证数据交互(双向)
         * 
         * 数据包剩余长度 = 可变头长度 + 消息体长度，最少占 1 个字节，最大占 4 个字节，即256MB
         * 1字节：0-127
         * 2字节：128-16383
         * 3字节：16384-2097151
         * 4字节：2097152-268435455
         * 
         * 剩余长度编码属于变长整数编码方案，其核心思路为：每个字节仅使用低7位承载有效数据，最高位作为后续字节标志位，用于指示是否存在后续长度字节
         * 
         * MQTT服务器软件：Mosquitto\EMQX\HiveMQ\VerneMQ
         * MQTT客户端软件：MQTTX\MQTT Explorer\MQTT.fx
         * 
         * 
         * 
         **/
    }
}
