using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class AccountService(UserRepository users, JwtSettings jwt)
{
    public async Task<UserResponse?> GetProfileAsync(int id, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(id, ct);
        return user is null ? null : new(user.Id, user.Username, user.Role, user.PersonCode, user.FullName, user.Gender);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        ValidatePassword(request.Password);
        var user = await users.FindByUsernameAsync(request.Username.Trim(), ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var refreshLifetime = TimeSpan.FromDays(jwt.RefreshExpirationDays);
        var refreshToken = new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.RefreshAudience,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
            },
            NotBefore = now,
            IssuedAt = now,
            Expires = now.Add(refreshLifetime),
            TokenType = JwtSettings.RefreshTokenType,
            SigningCredentials = new SigningCredentials(jwt.RefreshSigningKey, SecurityAlgorithms.HmacSha256)
        });
        var access = IssueAccessToken(user);
        return new(access.AccessToken, access.ExpiresIn, access.Role, refreshToken, (int)refreshLifetime.TotalSeconds);
    }

    public async Task<RefreshResponse?> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false, MaximumTokenSizeInBytes = 4096 };
        if (!handler.CanReadToken(request.RefreshToken))
        {
            return null;
        }

        ClaimsPrincipal principal;
        try
        {
            principal = handler.ValidateToken(request.RefreshToken, new TokenValidationParameters
            {
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.RefreshAudience,
                IssuerSigningKey = jwt.RefreshSigningKey,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidTypes = [JwtSettings.RefreshTokenType],
                ClockSkew = TimeSpan.Zero
            }, out _);
        }
        catch (Exception exception) when (exception is SecurityTokenException or ArgumentException)
        {
            return null;
        }

        if (!int.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), NumberStyles.None,
            CultureInfo.InvariantCulture, out var userId) || userId <= 0)
        {
            return null;
        }

        var user = await users.FindByIdAsync(userId, ct);
        return user is null ? null : IssueAccessToken(user);
    }

    public async Task<UserResponse?> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        if (request.Role is not (Roles.Student or Roles.Teacher))
        {
            throw new RequestValidationException("role", "Vai trò phải là Student hoặc Teacher.");
        }

        ValidatePassword(request.Password);
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var prefix = request.Role == Roles.Student ? "SV" : "GV";
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var code = prefix + RandomNumberGenerator.GetHexString(12);
            var user = new User
            {
                Username = request.Username.Trim(),
                PasswordHash = passwordHash,
                Role = request.Role,
                PersonCode = code,
                FullName = request.FullName.Trim(),
                Gender = request.Gender.Trim()
            };

            if (await users.TryCreateAsync(user, ct))
                return new(user.Id, user.Username, user.Role, user.PersonCode, user.FullName, user.Gender);

            if (!await users.PersonCodeExistsAsync(code, ct))
                return null;
        }

        throw new RequestConflictException("Chưa cấp được mã duy nhất. Hãy thử tạo lại tài khoản.");
    }

    public async Task ProvisionAdminAsync(string? username, string? password, CancellationToken ct)
    {
        if (await users.AdminExistsAsync(ct))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(password) || !IsBcryptPassword(password))
        {
            throw new InvalidOperationException(
                "Set BootstrapAdmin__Username and BootstrapAdmin__Password to create the initial Admin. " +
                "The password must fit within 72 UTF-8 bytes and contain no null characters.");
        }

        var admin = new User
        {
            Username = username.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Roles.Admin
        };
        if (!await users.TryCreateAsync(admin, ct) && !await users.AdminExistsAsync(ct))
        {
            throw new InvalidOperationException("The initial Admin username is already in use.");
        }
    }

    private RefreshResponse IssueAccessToken(User user)
    {
        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            jwt.Issuer,
            jwt.Audience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim("role", user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
            ],
            notBefore: now,
            expires: now.AddMinutes(jwt.ExpirationMinutes),
            signingCredentials: new SigningCredentials(jwt.SigningKey, SecurityAlgorithms.HmacSha256));
        return new(new JwtSecurityTokenHandler().WriteToken(token), jwt.ExpirationMinutes * 60, user.Role);
    }

    private static bool IsBcryptPassword(string password) =>
        Encoding.UTF8.GetByteCount(password) <= 72 && !password.Contains('\0');

    private static void ValidatePassword(string password)
    {
        if (!IsBcryptPassword(password))
        {
            throw new RequestValidationException("password", "Mật khẩu phải vừa trong 72 byte UTF-8 và không chứa ký tự null.");
        }
    }
}
