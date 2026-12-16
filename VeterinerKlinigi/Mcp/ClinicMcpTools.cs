using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class ClinicMcpTools
{
    private static readonly JsonSerializerOptions JsonOptions=new(JsonSerializerDefaults.Web);
    private static string Json(object value)=>JsonSerializer.Serialize(value,JsonOptions);
    private static async Task<string> Owner(ClaimsPrincipal user, SignInManager<IdentityUser> signIn)
    {
        var account=await signIn.ValidateSecurityStampAsync(user);
        if(account==null || !user.IsInRole("Üye") || !await signIn.UserManager.IsInRoleAsync(account,"Üye"))throw new UnauthorizedAccessException();
        return account.Id;
    }
    private static DateOnly Date(string tarih)=>DateOnly.TryParseExact(tarih,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d)?d:throw new ClinicRuleException("Tarih YYYY-MM-DD biçiminde olmalıdır.");
    [McpServerTool(Name="uygun_saatler"),Description("Seçilen hizmet ve tarih için boş veteriner hekim ve saatleri döndürür. Saatler Türkiye yerel saatidir.")]
    public static async Task<string> UygunSaatler(ClinicService clinic, SignInManager<IdentityUser> signIn, ClaimsPrincipal user,
        [Description("Hizmet numarası")]int hizmetId,[Description("YYYY-MM-DD biçiminde tarih")]string tarih)
    {
        await Owner(user,signIn);
        try{return Json(new{ok=true,sonuc=await clinic.UygunSaatler(hizmetId,Date(tarih))});}catch(ClinicRuleException e){return Json(new{ok=false,error=e.Message});}
    }
    [McpServerTool(Name="asi_takvimi"),Description("Yalnızca giriş yapan üyeye ait hayvanın aşı geçmişini ve sonraki doz tarihlerini döndürür.")]
    public static async Task<string> AsiTakvimi(ClinicService clinic, SignInManager<IdentityUser> signIn, ClaimsPrincipal user,
        [Description("Üyenin kendi hayvanının adı")]string hayvanAdi)
    {
        var owner=await Owner(user,signIn);if(string.IsNullOrWhiteSpace(hayvanAdi))return Json(new{ok=false,error="Hayvan adı gereklidir."});
        return Json(new{ok=true,sonuc=await clinic.AsiTakvimi(owner,hayvanAdi:hayvanAdi.Trim())});
    }
    [McpServerTool(Name="randevu_olustur"),Description("Üyenin kendi hayvanı için onay bekleyen gerçek bir randevu oluşturur. Önce kullanıcıdan onay alınmalıdır; saat uygun değilse nedenini bildirir.")]
    public static async Task<string> RandevuOlustur(ClinicService clinic, SignInManager<IdentityUser> signIn, ClaimsPrincipal user,
        [Description("Kullanıcının kendi hayvanının numarası")]int hayvanId,[Description("Hizmet numarası")]int hizmetId,[Description("Veteriner hekim numarası")]int hekimId,
        [Description("YYYY-MM-DD biçiminde tarih")]string tarih,[Description("HH:mm biçiminde Türkiye yerel saati")]string saat)
    {
        var owner=await Owner(user,signIn);
        try{
            if(!TimeOnly.TryParseExact(saat,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var time))throw new ClinicRuleException("Saat HH:mm biçiminde olmalıdır.");
            var r=await clinic.RandevuKaydet(new RandevuForm{HayvanId=hayvanId,HizmetId=hizmetId,HekimId=hekimId,Tarih=Date(tarih),Saat=time},owner);
            return Json(new{ok=true,sonuc=ClinicService.Dto(r)});
        }catch(ClinicRuleException e){return Json(new{ok=false,error=e.Message});}
    }
}
