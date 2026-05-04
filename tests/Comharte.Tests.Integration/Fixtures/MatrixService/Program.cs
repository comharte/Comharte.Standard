await ServiceRunner.Create(ServiceMode.HYBRID, new TestArgs(args), new MatrixServiceInitConfiguration())
    .WithModules(new MatrixServiceHostingRegistration(),
        new MatrixServiceApplicationRegistration(),
        new MatrixServiceInfrastructureRegistration())
    .Run();