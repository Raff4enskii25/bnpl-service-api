namespace Bnpl.Api.Exceptions
{
    public class DuplicateNameException : Exception
    {
        public string ConflictName { get; }

        public DuplicateNameException()
        {
        }

        public DuplicateNameException(string conflictName)
            : base($"A resource with the name '{conflictName}' already exists.")
        {
            ConflictName = conflictName;
        }

        public DuplicateNameException(string conflictName, Exception innerException)
            : base($"A resource with the name '{conflictName}' already exists.", innerException)
        {
            ConflictName = conflictName;
        }
    }
}