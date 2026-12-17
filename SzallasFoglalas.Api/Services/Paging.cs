using SzallasFoglalas.Api.Exceptions;

namespace SzallasFoglalas.Api.Services
{
    public static class Paging
    {
        public static void Check(int page, int pageSize)
        {
            if (page < 1)
            {
                throw new BusinessRuleException("Az oldalszám legalább 1 legyen.");
            }
            if (pageSize < 1 || pageSize > 50)
            {
                throw new BusinessRuleException("Az oldalméret 1 és 50 között lehet.");
            }
        }
    }
}
