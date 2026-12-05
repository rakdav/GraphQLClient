using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using ModernHttpClient;

namespace Lab4Blazor.DataAccess
{
    public class Query
    {
        private static GraphQLHttpClient graphQLHttpClient;
        static Query()
        {
            var uri = new Uri("https://localhost:7121/graphgl/");
            var graphQLOptions = new GraphQLHttpClientOptions
            {
                EndPoint = uri,
                HttpMessageHandler = new NativeMessageHandler(),
            };
            graphQLHttpClient = new GraphQLHttpClient(graphQLOptions,
                new NewtonsoftJsonSerializer());
        }
        public static async Task<List<T>> ExceuteQueryReturnListAsyn<T>(string graphQLQueryType, string completeQueryString)
        {
        }
    }
}
