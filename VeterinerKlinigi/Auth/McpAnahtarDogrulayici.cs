using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Auth;

public class McpAnahtarDogrulayici : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SemaAdi = "McpAnahtar";

    private readonly McpAnahtarServisi _anahtarServisi;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserClaimsPrincipalFactory<IdentityUser> _principalFabrikasi;

    public McpAnahtarDogrulayici(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        McpAnahtarServisi anahtarServisi,
        UserManager<IdentityUser> userManager,
        IUserClaimsPrincipalFactory<IdentityUser> principalFabrikasi)
        : base(options, logger, encoder)
    {
        _anahtarServisi = anahtarServisi;
        _userManager = userManager;
        _principalFabrikasi = principalFabrikasi;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? baslik = Request.Headers.Authorization;
        if (string.IsNullOrWhiteSpace(baslik) || !baslik.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.NoResult();

        var anahtar = baslik.Substring("Bearer ".Length).Trim();

        var kullaniciId = await _anahtarServisi.KullaniciIdBulAsync(anahtar);
        if (kullaniciId == null)
            return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");

        var kullanici = await _userManager.FindByIdAsync(kullaniciId);
        if (kullanici == null)
            return AuthenticateResult.Fail("Kullanıcı bulunamadı.");

        var principal = await _principalFabrikasi.CreateAsync(kullanici);
        var kimlik = new ClaimsIdentity(principal.Claims, Scheme.Name);

        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(kimlik), Scheme.Name));
    }
}
