using AutoMapper;
using Domain.Entities.Artists;
using Application.UseCases.Artists.Queries.GetArtists;
using Application.UseCases.Artists.Commands.CreateArtist;

namespace Application.Mappings;

public class ArtistProfile : Profile
{
    public ArtistProfile()
    {
        CreateMap<Artist, ArtistResponse>();
        CreateMap<CreateArtistDto, Artist>();
            
    }
}
