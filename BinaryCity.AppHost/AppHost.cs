var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BinaryCityMvc>("binarycitymvc");

builder.Build().Run();
