using VetKlinik.Models;
using VetKlinik.Data;
                    
namespace VetKlinik.Services;

public class HizmetServisi : IHizmetServisi
{
    private readonly VetKlinikContext _db;

       // الـ context يأتي من DI (H10 §4.4)، ولا نكتب new
    public HizmetServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public List<Hizmet> Hepsi() => _db.Hizmetler.ToList();

    public Hizmet? Bul(int id) =>  _db.Hizmetler.Find(id);
    
    // INSERT (H10 §6.3): الـ Id تعطيه قاعدة البيانات (AUTOINCREMENT)
    public void Ekle(Hizmet hizmet)
        {
            _db.Hizmetler.Add(hizmet);     // يُعلَّم "Added"، ولم يُرسل SQL بعد
            _db.SaveChanges();             // الآن يُرسل INSERT ⚠️ بدونه لا يُحفظ شيء
        }
    // haricId: عند التعديل نستثني الخدمة نفسها،
    // وإلا "Muayene" ستتعارض مع نفسها عند حفظها بنفس الاسم
    public bool AdVarMi(string ad, int? haricId = null) =>
        _db.Hizmetler.ToList().Any(h =>
            h.Id != haricId &&
            string.Equals(h.Ad, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));

    // UPDATE (H10 §6.4): بدون Update()!
    public bool Guncelle(int id, string ad, int sureDakika, decimal ucret)
    {
        var hizmet = _db.Hizmetler.Find(id);   // الكائن الآن "مُراقَب" (Unchanged)
        if (hizmet is null) return false;

        hizmet.Ad = ad;                        // تغيير الخصائص يجعله "Modified"
        hizmet.SureDakika = sureDakika;
        hizmet.Ucret = ucret;

        _db.SaveChanges();                     // UPDATE للأعمدة التي تغيّرت فقط
        return true;
    }

    // DELETE (H10 §6.5)
    public bool Sil(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet is null) return false;

        _db.Hizmetler.Remove(hizmet);          // يُعلَّم "Deleted"
        _db.SaveChanges();                     // الآن DELETE
        return true;
    }
    // Business rule: a service that has appointments cannot be deleted.
    // Any() is translated to SQL "EXISTS", so it runs in the database (H11 §2).
    public bool RandevusuVarMi(int id) =>
        _db.Randevular.Any(r => r.HizmetId == id);
}