using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Ciclopedia.Api.Tests.Integracao
{
    public class ApiTesteFactory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString;

        public ApiTesteFactory(string connectionString) => _connectionString = connectionString;

        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureHostConfiguration(config => config.AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Ciclopedia"] = _connectionString }));
            return base.CreateHost(builder);
        }
    }
}
