using Microsoft.AspNetCore.Http;
using System.Linq;

namespace iJewelleryApi.Services
{
    public class BusinessContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BusinessContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? BusinessId
        {
            get
            {
                var claim = _httpContextAccessor.HttpContext?.User.Claims
                    .FirstOrDefault(c => c.Type == "BusinessId");
                return claim != null ? int.Parse(claim.Value) : null;
            }
        }
    }
}
