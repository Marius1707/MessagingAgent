using Broker;
using Common;

ConsoleExtensions.WriteInfo("Broker Starting...");

BrokerSocket socket = new BrokerSocket();
socket.Start(Settings.BrokerIp, Settings.BrokerPort);

var worker = new Worker();
await Task.Factory.StartNew(worker.DoMessageWork, TaskCreationOptions.LongRunning);

Console.ReadLine();