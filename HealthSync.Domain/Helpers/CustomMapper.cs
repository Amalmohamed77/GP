using AutoMapper;

namespace HealthSync.Core.Helpers;

public class CustomMapper<TSource, TDestination>
{
    private static Mapper _myMapper = new Mapper(new MapperConfiguration(cfg =>
        cfg.CreateMap<TSource, TDestination>().ReverseMap()));

    public static TDestination Map (TSource source)
    {
        return _myMapper.Map<TDestination>(source);
    }

}