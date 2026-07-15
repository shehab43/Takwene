using AutoMapper;
using Domain.Entities.Tracks;
using Application.UseCases.Tracks.Commands.CreateTrack;
using Application.UseCases.Tracks.Queries.GetTracks;
using Application.UseCases.Tracks.Queries.GetTrackDetails;

namespace Application.Mappings;

public class TrackProfile : Profile
{
    public TrackProfile()
    {
        CreateMap<CreateTrackDto, Track>();
        
        CreateMap<Track, TrackResponse>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist != null ? src.Artist.Name : string.Empty));

        CreateMap<Track, TrackDetailsResponse>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist != null ? src.Artist.Name : string.Empty));

        CreateMap<TrackDistribution, TrackDistributionResponse>()
            .ForMember(dest => dest.DspName, opt => opt.MapFrom(src => src.Dsp != null ? src.Dsp.Name : string.Empty));
    }
}
