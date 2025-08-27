// See https://aka.ms/new-console-template for more information
using Grpc.Net.Client;
using Server.Services;

Console.WriteLine("Hello, World!");

using var channel = GrpcChannel.ForAddress("http://localhost:5001");
var client = new ContactsService.ContactsServiceClient(channel);
var reply = await client.GetAllContactsAsync(new Google.Protobuf.WellKnownTypes.Empty());
