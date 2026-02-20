using System;

namespace Gestion_Salle_Sport.utils
{
    public sealed class AuthenticationResult
    {
        public bool Success { get; init; }
        public string? Token { get; init; }
        public string? Username { get; init; }
        public string? Role { get; init; }
        public int? UserId { get; init; }
        public string? Message { get; init; }
        public DateTime? ExpiresAt { get; init; }
    }
}