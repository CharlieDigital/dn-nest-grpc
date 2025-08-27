using ProtoBuf.Grpc.Reflection;
using ProtoBuf.Grpc.Server;
using ProtoBuf.Meta;
using server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddGrpc();
builder.Services.AddCodeFirstGrpc(options =>
{
    options.EnableDetailedErrors = true;
});

var app = builder.Build();

app.MapControllers();

app.MapGrpcService<ContactService>();

var generator = new SchemaGenerator { ProtoSyntax = ProtoSyntax.Proto3 };

var schema = generator.GetSchema<IContactsService>(); // there is also a non-generic overload that takes Type

using (var writer = new StreamWriter("../protos/services.proto"))
{
    await writer.WriteAsync(schema);
}

app.Run();
