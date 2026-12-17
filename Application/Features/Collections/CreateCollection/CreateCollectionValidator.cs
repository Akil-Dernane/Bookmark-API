namespace Application.Features.Collections.CreateCollection
{
    public class CreateCollectionValidator
    {
        public bool Validate(string name)
        {
            if(string.IsNullOrWhiteSpace(name) || name.Length > 100 ) return false;

            return true;
        }
    }
}
