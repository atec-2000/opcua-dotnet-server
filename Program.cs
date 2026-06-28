using Opc.Ua;
using Opc.Ua.Configuration;
using OpcUaSample;

// Endpoint the server listens on. 0.0.0.0 binds all interfaces so a client on
// another machine can reach it; use 127.0.0.1 to keep it local-only.
const string endpointUrl = "opc.tcp://0.0.0.0:4840/atec2000/sample/";

// 1. Application identity + lifecycle owner.
var application = new ApplicationInstance
{
    ApplicationName = "ATEC-2000 Sample OPC UA Server",
    ApplicationType = ApplicationType.Server
};

// 2. Build the configuration in code (no XML file). For a demo we expose a
//    single endpoint with no security and anonymous access so any OPC UA client
//    can connect immediately. Do NOT do this on a real plant network.
var config = await application
    .Build(
        applicationUri: "urn:atec-2000:opcua:sample-server",
        productUri: "urn:atec-2000:opcua:sample")
    .AsServer(new[] { endpointUrl })
    .AddUnsecurePolicyNone()                      // plain "None" endpoint (demo only)
    .AddUserTokenPolicy(UserTokenType.Anonymous)  // no credentials required
    .AddSecurityConfiguration(
        subjectName: "CN=ATEC-2000 Sample OPC UA Server, O=ATEC-2000",
        pkiRoot: "%LocalApplicationData%/ATEC2000-OpcUaSample/pki")
    .CreateAsync();

// Demo convenience: auto-trust client certificates instead of managing a trust
// list. Again — fine for a public sample, never in production.
config.SecurityConfiguration.AutoAcceptUntrustedCertificates = true;

// 3. Create the application instance certificate on first run if it's missing.
await application.CheckApplicationInstanceCertificatesAsync(
    true, CertificateFactory.DefaultKeySize, CancellationToken.None);

// 4. Start the server.
var server = new DemoServer();
await application.StartAsync(server);

Console.WriteLine("ATEC-2000 sample OPC UA server is running.");
Console.WriteLine($"  Endpoint : {endpointUrl}");
Console.WriteLine("  Security : None, anonymous (demo)");
Console.WriteLine("  Nodes    : DemoSignals/RandomDouble, RandomInt, RandomBool");
Console.WriteLine("Press Ctrl+C to stop.");

// 5. Run until Ctrl+C.
using var quit = new ManualResetEventSlim(false);
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // let us shut down cleanly instead of hard-killing
    quit.Set();
};
quit.Wait();

Console.WriteLine("Stopping...");
await server.StopAsync();
Console.WriteLine("Server stopped.");
