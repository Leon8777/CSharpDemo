using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder
    .AddParameter("SqlServerPassword", secret: true);

var sql = builder
    .AddSqlServer("sql", sqlPassword, 54385)
    .WithLifetime(ContainerLifetime.Persistent);

var identityDb = sql
    .AddDatabase("Identity");

var serverApp = builder
    .AddProject<Demo_CSharp_Todo>("todo-server")
    .WithEnvironment("ConnectionStrings:Identity", identityDb)
    .WaitFor(identityDb);

builder.Build().Run();
