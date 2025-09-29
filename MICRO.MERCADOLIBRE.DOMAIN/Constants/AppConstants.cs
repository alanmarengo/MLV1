using System.Diagnostics.CodeAnalysis;

namespace MICRO.MERCADOLIBRE.DOMAIN.Constants;

[ExcludeFromCodeCoverage]
public static  class AppConstants
{
    public static class EndpointsGroupName
    {
        public const string ProductGroupName = "v1/product";
    }
    public static class EndpointsRoutes
    {
        public const string GetProductById = "get-product-by-id";
        public const string GetProducts = "get-products";
        public const string CreateProduct = "create-product";
        public const string UpdateProduct = "update-product";
        public const string DeleteProduct = "delete-product";
    }
    public static class SwaggerDocsSpecification
    {
        public const string DocName = "ML-API";
        public const string ApiDescription = "ML-API";
        public const string ApiVersion = "1";
        public const string Description = "This is version 1 of the API ecosystem for MercadoLibre's MELI technical test.";
        public const string SwaggerEndpoint = "/swagger/ML-API/swagger.json";
        public const string SwaggerEndpointName = "ML-API v1";
        public const string RoutePrefix = "swagger";
    }
    public static class ExceptionMiddlewareMessages
    {
        public const string InternalError = "An internal error has occurred : {0}";
        public const string InnerException = "InnerException:";
    }
    public static class ValidationConstants
    {
        public const string Message = "Validation failed";
        public const string MetadataName = "errors";
        public const string Property = "Property";
        public const string Error = "Error";
        public const string ErrorMessageSeparator = " --- ";
        public const string InvalidOperationExceptionMessage = "The static method Result.Fail(IEnumerable<IError>) could not be found.";
    }
    public static class CommonValidationsMessages
    {
        public const string RequiredStringField = "This field must contain a value. It cannot be null or empty.";
        public const string InvalidValue= "This value must be a number";
        public const string ProductDoesNotExist = "The product with ID {0} does not exist.";
    }
    public static class AssembliesConstants
    {
        public const string Application = "MICRO.MERCADOLIBRE.APPLICATION";
    }
    public static class EFCOREConstants
    {
        public const string InMemoryDataBaseName = "MEMORY";
    }
    public static class HTTPConstants 
    {
        public const int InternalServerErrorStatusCode = 500;
        public const string InternalServerErrorMessage = "Internal Server Error";
        public const string HttpPostTypeResultDescription = "Created";
        public const string HttpPutTypeResultDescription = "Updated";
        public const string ContentTypeJson = "application/json";
    }
    public static class ProductExtensionConstants
    {
        public const int TakeValueForRelatedProducts = 10;
    }
    public static class CommentExtensionConstants
    {
        public const int TakeValueForPublicationComments = 10;
    }
    public static class RateLimitConstants
    {
        public const string Policy = "GetProductPolicy";
        public const string PartitionKey = "anonymous";
        public const string ResponseMessage = "Too many requests";
        public const int ToManyRequestHTTPCode = 429;
    }
    public static class HealthCheckConstants
    {
        public const string Patern = "/health";
        public const string CheckMemory = "Database_InMemory";
        public const string CheckMemoryHealthy = "In-memory DB is OK";
        public const string CheckMemoryUnhealthy = "DB is not in-memory";
        public const string CheckMemoryUsage = "Memory_Usage";
        public const string CheckMemoryUsageHealthy = "Memory usage OK: {0} MB";
        public const string CheckMemoryUsageDegraded = "High memory usage: {0} MB";
        public const long MaxMemoryInUseHealthy = 200 * 1024 * 1024;
    }
}
