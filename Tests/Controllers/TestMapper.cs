using AutoMapper;

namespace Tests.Controllers
{
    // The real AutoMapper profile from Web-API, so mapping is tested together with the controllers.
    public static class TestMapper
    {
        public static IMapper Create()
        {
            var configuration = new MapperConfiguration(config => config.AddProfile<Web_API.Mapper>());
            return configuration.CreateMapper();
        }
    }
}
