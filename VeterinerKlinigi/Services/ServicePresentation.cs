namespace VeterinerKlinigi.Services;

// Sadece mevcut temsili görselleri seçer; hizmet adı, fiyat ve süre DB'den gelir.
public static class ServicePresentation
{
    public static (string Icon,string Image) Get(int id)=>id switch
    {
        1=>("stethoscope","genel-muayene"),2=>("syringe","asilama"),3=>("scissors","kisirlastirma"),4=>("tooth","dis-sagligi"),
        5=>("microscope","laboratuvar"),6=>("bed","yatili-tedavi"),7=>("grooming","bakim-kuafor"),8=>("bowl","beslenme"),_ => ("stethoscope","genel-muayene")
    };
}
