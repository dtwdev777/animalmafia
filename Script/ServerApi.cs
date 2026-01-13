using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using System;
using System.Linq;
using System.Collections.Concurrent; // Важно для безопасной очереди

public class ServerApi : MonoBehaviour
{
    public int port = 50055;
    public GameManager gameManager;

    private UdpClient client;
    private Thread receiveThread;
    
    // Потокобезопасная очередь: данные пишет поток, читает Unity Update
    private ConcurrentQueue<string> packetQueue = new ConcurrentQueue<string>();

    void Start()
    {
        try
        {
            client = new UdpClient();
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.Bind(new IPEndPoint(IPAddress.Any, port));

            receiveThread = new Thread(ReceiveData);
            receiveThread.IsBackground = true;
            receiveThread.Start();
            
            Debug.Log($"[UDP] Сервер запущен на порту {port}");
        }
        catch (Exception e)
        {
            Debug.LogError("[UDP] Ошибка запуска: " + e.Message);
        }
    }

    private void ReceiveData()
    {
        while (true)
        {
            try
            {
                if (client == null) break;

                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = client.Receive(ref anyIP);
                string message = Encoding.UTF8.GetString(data);
                // Debug.Log($"[UDP] Получено байтов: {data.Length} от {anyIP.Address}");
                // Добавляем сообщение в очередь, чтобы Update его обработал
                packetQueue.Enqueue(message);
            }
            catch (SocketException) 
            {
                // Это происходит при закрытии сокета в OnDisable
                break; 
            }
            catch (Exception e) 
            { 
                Debug.LogError("[UDP] Ошибка в потоке: " + e.Message); 
            }
        }
    }

    void Update()
    {
        // Обрабатываем ВСЕ накопившиеся в очереди пакеты за этот кадр
        while (packetQueue.TryDequeue(out string rawData))
        {
            ProcessMessage(rawData);
        }
    }

 private void ProcessMessage(string rawData)
{
    string[] allCommands = rawData.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

    foreach (string singleCommand in allCommands)
    {
        // Находим только ПЕРВОЕ двоеточие
        int firstColonIndex = singleCommand.IndexOf(':');
        if (firstColonIndex == -1) continue;

        // Отрезаем команду (то, что ДО первого двоеточия)
        string command = singleCommand.Substring(0, firstColonIndex).Trim().ToLower();
        // Отрезаем данные (то, что ПОСЛЕ первого двоеточия)
        string value = singleCommand.Substring(firstColonIndex + 1).Trim();

        switch (command)
        {
            case "join":
                string[] joinData = value.Split('|');
                if (joinData.Length >= 2)
                {
                    string nickname = joinData[0];
                    // Теперь здесь будет полная ссылка с https://
                    string avatarUrl = joinData[1]; 
                    gameManager.AddPlayerFromLive(nickname, avatarUrl);
                }
                else
                {
                    gameManager.AddPlayerFromLive(value, ""); 
                }
                break;

            case "start":
                gameManager.ForceStartGame();
                break;

            case "leave":
                gameManager.PlayerLeftChat(value);
                break;

            case "vote":
                // В HandleVote тоже лучше передавать очищенный value
                HandleVote(value, singleCommand);
                break;

            case "hello":
                VoiceManager.Instance.Speak($"Welcome {value}", "welcome");
                break;
        }
    }
}

    private void HandleVote(string value, string fullCommand)
    {
        if (!gameManager.gameStarted || gameManager.isGameOver) return;

        string numericValue = new string(value.TakeWhile(char.IsDigit).ToArray());

        if (int.TryParse(numericValue, out int playerNumber))
        {
            if (playerNumber > 0 && playerNumber <= gameManager.maxPlayers)
            {
                gameManager.CastVote(playerNumber);
            }
        }
    }

    void OnDisable()
    {
        CloseConnection();
    }

    void OnApplicationQuit()
    {
        CloseConnection();
    }

    private void CloseConnection()
    {
        if (client != null)
        {
            client.Close();
            client = null;
        }
        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Abort();
            receiveThread = null;
        }
    }
}