using System;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Biosero.DataServices.Client;
using Biosero.Orchestrator.WorkflowService;

namespace Acme.Orchestrator.Scripting
{
    // Scripts require a class with a parameterless constructor and a RunAsync method matching the below signature.
    public class Script4_HttpClient
    {
        public async Task RunAsync(DataServicesClient client, WorkflowContext context, CancellationToken cancellationToken)
        {
            using var httpClient = context.CreateHttpClient();

            httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");

            var response = await httpClient.GetFromJsonAsync<Reponse>("/posts/1");

            await context.UpdateGlobalVariableAsync("Title", response?.Title);
        }

        public class Reponse
        {
            [JsonPropertyName("userId")]
            public int UserId { get; set; }

            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("title")]
            public string? Title { get; set; }

            [JsonPropertyName("body")]
            public string? Body { get; set; }
        }
    }
}