namespace Bnpl.Api.Exceptions
{
    public class ResourceNotFoundException : Exception 
    {
        public int ResourceId { get; }
        public string ResourceName { get; }

        public ResourceNotFoundException()
        {
        }

        public ResourceNotFoundException(string resourceName, int resourceId)
            : base($"Resource '{resourceName}' with ID '{resourceId}' was not found.")
        {
            ResourceId = resourceId;
            ResourceName = resourceName;
        }

        public ResourceNotFoundException(string resourceName, int resourceId, Exception innerException)
            : base($"Resource '{resourceName}' with ID '{resourceId}' was not found.", innerException)
        {
            ResourceId = resourceId;
            ResourceName = resourceName;
        }
    }
}