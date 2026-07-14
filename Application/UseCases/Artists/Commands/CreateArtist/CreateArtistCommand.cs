using Domain.Common;
using MediatR;

namespace Application.UseCases.Artists.Commands.CreateArtist;

public sealed record CreateArtistCommand(CreateArtistDto CreateArtistDto
  ) : IRequest<Result<Guid>>;

public class CreateArtistDto
{
  public  string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string country { get; set; } = string.Empty;
}