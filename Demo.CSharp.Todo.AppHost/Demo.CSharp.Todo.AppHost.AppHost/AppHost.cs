using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var serverApp = builder
    .AddProject<Demo_CSharp_Todo>("todo-server");

builder.Build().Run();
