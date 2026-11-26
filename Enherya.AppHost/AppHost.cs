var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Enherya>("enherya");

builder.Build().Run();
