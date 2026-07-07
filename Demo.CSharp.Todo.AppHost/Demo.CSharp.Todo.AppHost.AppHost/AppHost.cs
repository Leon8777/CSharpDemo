using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);

var serverApp = builder
    .AddProject<Demo_CSharp_Todo>("todo-server")
    .WaitFor(sql);

builder.Build().Run();
