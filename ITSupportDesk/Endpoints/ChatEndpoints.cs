using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;

namespace ITSupportDesk.Endpoints
{
    public sealed record ChatRequest(string message, string? conversationId = null);
    public static class ChatEndpoints
    {
        public static IEndpointRouteBuilder MapChatEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/agents");

            group.MapPost("/chat", async Task<IResult>
                (ChatRequest request) =>
            {
                if (string.IsNullOrWhiteSpace(request.message))
                {
                    return Results.BadRequest(new
                    {
                        error = "Message is required"
                    });
                }

                // Using a simple response for testing purposes
                //return Results.Ok(new List<string>
                //{
                //    "I am learning AI Agent"
                //});

                // Using Microsoft Foundry AI Agent to respond to the user message
                var endpoint = "https://foundrydemo009.services.ai.azure.com/api/projects/proj-default";
                var deploymentName = "gpt-5.4-mini";

                AIAgent agent = new AIProjectClient(
                    new Uri(endpoint), 
                    new AzureCliCredential())
                    .AsAIAgent(
                        model: deploymentName,
                        instructions: "You are a friendly assistant. Keep your answers brief.",
                        name: "HelloAgent");

                    var response = await agent.RunAsync(request.message);

                    return Results.Ok(response.Text);
            });

            return app;
        }
    }
}
