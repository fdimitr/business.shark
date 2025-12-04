using BusinessSharkService.Handlers;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkService.Helpers;
using Google.Protobuf.Collections;
using Grpc.Core;

namespace BusinessSharkService.GrpcServices;

public class AuthGrpcService(JwtTokenService jwt, PlayerHandler playerHandler, CompanyHandler companyHandler, IEnumerable<IUpdatedEntity> dictionaries) : AuthService.AuthServiceBase
{
    public override async Task<AuthResponse> Login(LoginRequest request, ServerCallContext context)
    {
        var player = await playerHandler.GetByLoginAsync(request.Username);
        if (player != null && PasswordHelper.VerifyPassword(request.Password, player.Password))
        {
            var company = await companyHandler.GetByPlayer(player.PlayerId);
            if (company == null)
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid auth data structure"));

            var (access, refresh) = jwt.GenerateTokens(request.Username);
            var response = new AuthResponse
            {
                AccessToken = access,
                RefreshToken = refresh,
                ExpiresIn = DateTime.UtcNow.AddMinutes(3).ToString("O"),
                PlayerId = player.PlayerId,
                CompanyId = company.CompanyId,
                CompanyName = company.Name
            };
            response.TableUpdateStatuses.AddRange(await GetTableUpdateStatuses());
            return response;
        }

        throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid credentials"));
    }

    public override Task<AuthResponse> RefreshToken(RefreshRequest request, ServerCallContext context)
    {
        var tokens = jwt.RefreshTokens(request.RefreshToken);
        if (tokens == null)
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid refresh token"));

        return Task.FromResult(new AuthResponse
        {
            AccessToken = tokens.Value.accessToken,
            RefreshToken = tokens.Value.refreshToken,
            ExpiresIn = DateTime.UtcNow.AddMinutes(15).ToString("O")
        });
    }

    private async Task<RepeatedField<TableUpdateStatus>> GetTableUpdateStatuses()
    {
        var result = new RepeatedField<TableUpdateStatus>();

        // Implementation for fetching table statuses
        foreach (var table in dictionaries)
        {
            var updatedData = await table.GetLastUpdatedDateAsync();
            result.Add(new TableUpdateStatus
            {
                TableName = updatedData.Item1,
                UpdatedAt = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(updatedData.Item2.ToUniversalTime())
            });
        }

        return result;
    }
}
