using Domain.Common;

namespace Domain.Entities.Tracks
{
    public static class TrackErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Track.NotFound",
            "The track with the specified ID was not found.");

        public static readonly Error ArtistNotFound = Error.NotFound(
            "Track.ArtistNotFound",
            "The artist with the specified ID was not found.");

        public static readonly Error IsrConflict = Error.Confilct(
            "Track.IsrConflict",
            "A track with this ISR already exists.");

        public static readonly Error TitleRequired = new(
            "Track.TitleRequired",
            "Title is required.",
            ErrorType.Validation);
            
        public static readonly Error TitleMaxLength = new(
            "Track.TitleMaxLength",
            "Title cannot exceed 200 characters.",
            ErrorType.Validation);

        public static readonly Error IsrRequired = new(
            "Track.IsrRequired",
            "ISR is required.",
            ErrorType.Validation);

        public static readonly Error IsrMaxLength = new(
            "Track.IsrMaxLength",
            "ISR must be exactly 12 characters.",
            ErrorType.Validation);

        public static readonly Error GenreRequired = new(
            "Track.GenreRequired",
            "Genre is required.",
            ErrorType.Validation);

        public static readonly Error GenreMaxLength = new(
            "Track.GenreMaxLength",
            "Genre cannot exceed 50 characters.",
            ErrorType.Validation);

        public static readonly Error DspIdsRequired = new(
            "Track.DspIdsRequired",
            "At least one DSP ID is required.",
            ErrorType.Validation);

        public static readonly Error DspNotFound = Error.NotFound(
            "Track.DspNotFound",
            "One or more DSP IDs were not found.");

        public static readonly Error TrackNotDistributable = new(
            "Track.TrackNotDistributable",
            "Track must be in Draft or Submitted status to distribute.",
            ErrorType.Validation);

        public static readonly Error DspAlreadyDistributed = Error.Confilct(
            "Track.DspAlreadyDistributed",
            "Track is already distributed to one or more of the specified DSPs.");
        public static readonly Error InvalidStatus = new(
            "Track.InvalidStatus",
            "The specified track status is invalid.",
            ErrorType.Validation);
    }
}
