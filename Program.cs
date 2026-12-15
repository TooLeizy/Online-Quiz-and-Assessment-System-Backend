using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Repositories;
using Online_Quiz_and_Assessment_System_Backend.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("default_connection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Set ConnectionStrings:default_connection to connect to SQL Server.");
}

var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["SigningKey"];
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];
var expirationMinutes = jwtSection.GetValue("ExpirationMinutes", 60);
var refreshExpirationDays = jwtSection.GetValue("RefreshExpirationDays", 7);
if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32 ||
    string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience) ||
    expirationMinutes is < 1 or > 1440 || refreshExpirationDays is < 1 or > 90)
{
    throw new InvalidOperationException(
        "Configure Jwt:Issuer, Jwt:Audience, Jwt:SigningKey (at least 32 UTF-8 bytes), " +
        "Jwt:ExpirationMinutes (1–1440), and Jwt:RefreshExpirationDays (1–90).");
}

var accessKey = Encoding.UTF8.GetBytes(signingKey);
var refreshKey = HMACSHA256.HashData(accessKey, "OnlineQuizAndAssessment:refresh-signing:v1"u8);
var jwt = new JwtSettings(issuer, audience, new SymmetricSecurityKey(accessKey), expirationMinutes,
    new SymmetricSecurityKey(refreshKey), refreshExpirationDays);
builder.Services.AddSingleton(jwt);
builder.Services.AddDbContext<QuizDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<QuestionTopicRepository>();
builder.Services.AddScoped<QuestionTopicService>();
builder.Services.AddScoped<QuizRepository>();
builder.Services.AddScoped<ClassRepository>();
builder.Services.AddScoped<AssignmentRepository>();
builder.Services.AddScoped<AttemptRepository>();
builder.Services.AddScoped<ResultsRepository>();
builder.Services.AddScoped<AssignmentAnalyticsService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<AdminDirectoryService>();
builder.Services.AddScoped<StudentImportService>();
builder.Services.AddScoped<AssignmentService>();
builder.Services.AddScoped<StudentAssignmentService>();
builder.Services.AddScoped<SubmissionService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.AddComponent("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });
        return Task.CompletedTask;
    });
    options.AddOperationTransformer((operation, context, _) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer")] = []
                }
            ];
        }
        return Task.CompletedTask;
    });
});
var frontendOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(frontendOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = jwt.SigningKey,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidTypes = ["JWT"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = "role",
        NameClaimType = "sub"
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            var subject = context.Principal?.FindFirst("sub")?.Value;
            if (!int.TryParse(subject, NumberStyles.None, CultureInfo.InvariantCulture, out var userId) || userId <= 0)
            {
                context.Fail("The token does not contain a valid account ID.");
            }
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(handler => handler.Run(async context =>
{
    if (context.Features.Get<IExceptionHandlerFeature>()?.Error is RequestValidationException validation)
    {
        await Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [validation.Field] = [validation.Message]
        }).ExecuteAsync(context);
        return;
    }

    if (context.Features.Get<IExceptionHandlerFeature>()?.Error is RequestConflictException conflict)
    {
        await Results.Problem(statusCode: StatusCodes.Status409Conflict, title: conflict.Message).ExecuteAsync(context);
        return;
    }

    await Results.Problem().ExecuteAsync(context);
}));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
    await accounts.ProvisionAdminAsync(app.Configuration["BootstrapAdmin:Username"],
        app.Configuration["BootstrapAdmin:Password"], app.Lifetime.ApplicationStopping);
}

await app.RunAsync();
