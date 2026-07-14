using Domain.Common;

namespace Domain.Entities.Artists
{
    public static class ArtistErrors
    {
        public static readonly Error EmailConflict = Error.Confilct(
            "Artist.EmailConflict", 
            "An artist with this email already exists.");

        public static readonly Error NameIsRequired = new (
            "Artist.NameIsRequired",
            "Name is required.",
            ErrorType.Validation);
            
        public static readonly Error NameMaxLength = new (
            "Artist.NameMaxLength",
            "Name cannot exceed 100 characters.", 
            ErrorType.Validation);

        public static readonly Error EmailIsRequired = new (
            "Artist.EmailIsRequired", 
            "Email is required.", 
            ErrorType.Validation);
            
        public static readonly Error EmailIsInvalid = new (
            "Artist.EmailIsInvalid",
            "A valid email is required.", 
            ErrorType.Validation);
            
        public static readonly Error EmailMaxLength = new (
            "Artist.EmailMaxLength", 
            "Email cannot exceed 1000 characters.", 
            ErrorType.Validation);

        public static readonly Error CountryIsRequired = new (
            "Artist.CountryIsRequired",
            "Country is required.", 
            ErrorType.Validation);
            
        public static readonly Error CountryMaxLength = new (
            "Artist.CountryMaxLength", 
            "Country cannot exceed 20 characters.",
            ErrorType.Validation);
    }
}
