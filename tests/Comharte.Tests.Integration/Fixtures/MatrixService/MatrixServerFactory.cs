namespace Comharte.Tests.Integration.Fixtures.MatrixService
{
    public class MatrixServerFactory : WebApplicationFactory<Program>
    {
        private AuthenticationHeaderValue? _httpClientAuthentication;

        protected override void ConfigureClient(HttpClient client)
        {
            base.ConfigureClient(client);

            if (_httpClientAuthentication == null)
            {
                using var scope = base.Services.CreateScope();
                var hostLifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();
                var tokenProvider = scope.ServiceProvider.GetRequiredService<IAzureIdentity>();
                var tokenTask = tokenProvider.GetSelfTokenAsync(hostLifetime.ApplicationStopping);
                var token = tokenTask.Result;
                _httpClientAuthentication = new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Authorization = _httpClientAuthentication;
        }
    }
}