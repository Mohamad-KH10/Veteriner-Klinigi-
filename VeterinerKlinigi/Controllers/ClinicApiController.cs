using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/klinik")]
public class ClinicApiController(ClinicService clinic, AppDbContext db) : ControllerBase
{
    private string Owner=>User.FindFirstValue(ClaimTypes.NameIdentifier)??throw new UnauthorizedAccessException();
    [Authorize(Policy="ClinicApi")]
    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<HizmetDto>>> Hizmetler()=>Ok(await clinic.HizmetListesi());
    [Authorize(Policy="ClinicApi")]
    [HttpGet("veterinerler")]
    public async Task<ActionResult<List<HekimDto>>> Veterinerler([FromQuery]int? hizmetId)=>Ok(await clinic.HekimListesi(hizmetId));
    [Authorize(Policy="ClinicApi")]
    [HttpGet("uygun-saatler")]
    public async Task<ActionResult<List<SlotDto>>> UygunSaatler([FromQuery]int hizmetId,[FromQuery]DateOnly tarih)
    {
        try{return Ok(await clinic.UygunSaatler(hizmetId,tarih));}catch(ClinicRuleException e){return BadRequest(new{error=e.Message});}
    }
    [Authorize(Roles="Üye")]
    [Authorize(Policy="ClinicApi")]
    [HttpGet("asi-kayitlari/{hayvanId:int}")]
    public async Task<ActionResult<List<AsiDto>>> AsiKayitlari(int hayvanId)
    {
        if(!await db.Hayvanlar.AnyAsync(x=>x.Id==hayvanId&&x.SahipId==Owner))return NotFound();
        return Ok(await clinic.AsiTakvimi(Owner,hayvanId));
    }
    [Authorize(Roles="Üye")]
    [Authorize(Policy="ClinicApi")]
    [HttpGet("randevular/{id:int}")]
    public async Task<ActionResult<RandevuDto>> Randevu(int id)
    {
        var r=await clinic.Randevular(Owner).SingleOrDefaultAsync(x=>x.Id==id);return r==null?NotFound():Ok(ClinicService.Dto(r));
    }
    // Bearer-only POST: browser cookies cannot authorize API writes.
    [Authorize(Policy="McpMember")]
    [HttpPost("randevular")]
    public async Task<ActionResult<RandevuDto>> RandevuOlustur([FromBody]RandevuForm form,
        [FromServices] Microsoft.AspNetCore.Identity.SignInManager<Microsoft.AspNetCore.Identity.IdentityUser> signIn)
    {
        var account=await signIn.ValidateSecurityStampAsync(User);
        if(account==null || !await signIn.UserManager.IsInRoleAsync(account,"Üye"))return Unauthorized();
        if(form.Id!=0)return BadRequest(new{error="Yeni kayıt için Id sıfır olmalıdır."});
        try{var r=await clinic.RandevuKaydet(form,Owner);return CreatedAtAction(nameof(Randevu),new{id=r.Id},ClinicService.Dto(r));}
        catch(ClinicRuleException e){return e.Message.Contains("çakışması",StringComparison.OrdinalIgnoreCase)?Conflict(new{error=e.Message}):BadRequest(new{error=e.Message});}
    }
}
