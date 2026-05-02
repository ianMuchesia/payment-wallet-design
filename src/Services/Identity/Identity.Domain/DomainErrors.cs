using Shared.Kernel;

namespace Identity.Domain;

public static class DomainErrors
{
    public static class User
    {
        public static readonly Error EmailRequired = new("User.EmailRequired", "Email is required.", ErrorType.Validation);
        public static readonly Error EmailInvalidFormat = new("User.EmailInvalidFormat", "Email format is invalid.", ErrorType.Validation);
        public static readonly Error PhoneRequired = new("User.PhoneRequired", "Phone number is required.", ErrorType.Validation);
        public static readonly Error PasswordRequired = new("User.PasswordRequired", "Password is required.", ErrorType.Validation);
        public static readonly Error DuplicateEmail = new("User.DuplicateEmail", "Email is already in use.", ErrorType.Conflict);
        public static readonly Error InvalidCredentials = new("User.InvalidCredentials", "Invalid email or password.", ErrorType.Unauthorized);
        public static readonly Error InactiveLogin = new("User.InactiveLogin", "Inactive user cannot log in.", ErrorType.Unauthorized);
        public static readonly Error InactiveRefreshToken = new("User.InactiveRefreshToken", "Cannot issue refresh tokens for an inactive user.", ErrorType.Unauthorized);
        public static readonly Error RefreshTokenAlreadyExists = new("User.RefreshTokenExists", "A matching active refresh token already exists.", ErrorType.Conflict);
        public static readonly Error NotFoundForToken = new("User.NotFoundForToken", "User not found for access token.", ErrorType.NotFound);
    }

    public static class RefreshToken
    {
        public static readonly Error TokenRequired = new("RefreshToken.Required", "Refresh token is required.", ErrorType.Validation);
        public static readonly Error Expired = new("RefreshToken.Expired", "Refresh token has expired.", ErrorType.Unauthorized);
        public static readonly Error Invalid = new("RefreshToken.Invalid", "Refresh token is invalid.", ErrorType.Unauthorized);
        public static readonly Error Revoked = new("RefreshToken.Revoked", "Refresh token has been revoked.", ErrorType.Unauthorized);
        public static readonly Error ExpiryInPast = new("RefreshToken.ExpiryInPast", "Refresh token expiry must be in the future.", ErrorType.Validation);
        public static readonly Error AlreadyRevoked = new("RefreshToken.AlreadyRevoked", "Refresh token is already revoked.", ErrorType.Conflict);
    }

    public static class Password
    {
        public static readonly Error HashRequired = new("Password.HashRequired", "Password hash is required.", ErrorType.Validation);
        public static readonly Error HashInvalid = new("Password.HashInvalid", "Password hash is invalid.", ErrorType.Validation);
        public static readonly Error RawRequired = new("Password.RawRequired", "Password is required.", ErrorType.Validation);
    }

    public static class Token
    {
        public static readonly Error AccessTokenRequired = new("Token.AccessRequired", "Access token is required.", ErrorType.Validation);
        public static readonly Error AccessTokenInvalid = new("Token.AccessInvalid", "Access token is invalid.", ErrorType.Unauthorized);
        public static readonly Error AccessTokenExpired = new("Token.AccessExpired", "Access token has expired.", ErrorType.Unauthorized);
        public static readonly Error AccessTokenJtiMissing = new("Token.JtiMissing", "JWT jti claim is missing.", ErrorType.Unauthorized);
        public static readonly Error AccessTokenEmailMissing = new("Token.EmailMissing", "JWT email claim is missing.", ErrorType.Unauthorized);
        public static readonly Error AccessTokenExpiryMissing = new("Token.ExpiryMissing", "JWT expiry claim is missing.", ErrorType.Unauthorized);
        public static readonly Error AccessTokenMismatch = new("Token.Mismatch", "Access token does not match refresh token.", ErrorType.Unauthorized);
    }

    public static class Cache
    {
        public static readonly Error JtiRequired = new("Cache.JtiRequired", "JTI is required.", ErrorType.Validation);
        public static readonly Error BlacklistExpiryInvalid = new("Cache.BlacklistExpiryInvalid", "Blacklist expiry must be greater than zero.", ErrorType.Validation);
    }

    public static class Configuration
    {
        public static readonly Error JwtSigningKeyMissing = new("Config.JwtSigningKeyMissing", "JWT signing key is not configured.", ErrorType.Failure);
        public static readonly Error JwtSigningKeyTooShort = new("Config.JwtSigningKeyTooShort", "JWT signing key must be at least 32 bytes.", ErrorType.Failure);
    }

    public static class Validation
    {
        public static readonly Error EmailRequired = new("Validation.EmailRequired", "Email is required.", ErrorType.Validation);
        public static readonly Error RefreshTokenRequired = new("Validation.RefreshTokenRequired", "Refresh token is required.", ErrorType.Validation);
        public static readonly Error UserRequired = new("Validation.UserRequired", "User is required.", ErrorType.Validation);
    }
}