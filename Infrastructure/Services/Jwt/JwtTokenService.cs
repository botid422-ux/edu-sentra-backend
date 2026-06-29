using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Services.Jwt
{
    public class JwtTokenService
    {
        public const string ClaimTokenType = "token_type";
        public const string ClaimActiveRole = "active_role";
        public const string ClaimSchoolId = "school_id";
        public const string ClaimSchoolName = "school_name";
        public const string TokenTypeAccess = "access";
        public const string TokenTypeRoleSelection = "role_selection";

        private readonly string _issuer;
        private readonly string _audience;
        private readonly SymmetricSecurityKey _signingKey;

        public JwtTokenService(IConfiguration configuration)
        {
            _issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured.");

            _audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT audience is not configured.");

            var key = configuration["Jwt:Key"]; 
            if (string.IsNullOrWhiteSpace(key)){throw new InvalidOperationException("JWT key is not configured.");  }

            _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        }



        //=========================================================================
        public JwtAccessTokenResult GenerateAccessToken(ApplicationUser user, string roleName, string? schoolId, string? schoolName)
        {
            var expiresAtUtc = DateTime.UtcNow.AddHours(1);
            var claims = BuildBaseClaims(user);
            claims.Add(new Claim(ClaimTokenType, TokenTypeAccess));
            claims.Add(new Claim(ClaimActiveRole, roleName));
            claims.Add(new Claim(ClaimTypes.Role, roleName));

            if (!string.IsNullOrWhiteSpace(schoolId))
            { claims.Add(new Claim(ClaimSchoolId, schoolId));  }

            if (!string.IsNullOrWhiteSpace(schoolName))
            {  claims.Add(new Claim(ClaimSchoolName, schoolName));  }

            var token = CreateToken(claims, expiresAtUtc);
            return new JwtAccessTokenResult
            {
                Token = token,
                ExpiresAt = expiresAtUtc
            };
        }


        //=========================================================================
        public string GenerateRoleSelectionToken(ApplicationUser user)
        {
            var expiresAtUtc = DateTime.UtcNow.AddMinutes(5);
            var claims = BuildBaseClaims(user);
            claims.Add(new Claim(ClaimTokenType, TokenTypeRoleSelection));
            return CreateToken(claims, expiresAtUtc);
        }



        //=========================================================================
        public ClaimsPrincipal GetPrincipalFromRoleSelectionToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) {throw new ForbiddenException("Temporary token is required."); }

            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                var principal = tokenHandler.ValidateToken(token, GetTokenValidationParameters(), out _);
                var tokenType = principal.FindFirstValue(ClaimTokenType);
                if (!string.Equals(tokenType, TokenTypeRoleSelection, StringComparison.Ordinal))
                { throw new ForbiddenException("Invalid temporary token."); }
                return principal;
            }
            catch (SecurityTokenException)
            { throw new ForbiddenException("Invalid or expired temporary token."); }
            catch (Exception)
            { throw new ForbiddenException("Invalid or expired temporary token."); }
        }


        //=========================================================================
        public string GenerateRefreshToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        }


        //=========================================================================
        private string CreateToken(IEnumerable<Claim> claims, DateTime expiresAtUtc)
        {
            var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                                                issuer: _issuer,
                                                audience: _audience,
                                                claims: claims,
                                                notBefore: DateTime.UtcNow,
                                                expires: expiresAtUtc,
                                                signingCredentials: credentials
                                               );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }


        //=========================================================================
        private TokenValidationParameters GetTokenValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _signingKey,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
        }


        //========================================================================= 
        private static List<Claim> BuildBaseClaims(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                claims.Add(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber));
            }

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
            }

            return claims;
        }
    }


    //=========================================================================
    public class JwtAccessTokenResult
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
