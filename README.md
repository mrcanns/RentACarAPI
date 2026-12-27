# Araç Kiralama (Rent a Car) API

ASP.NET Core Web API, Entity Framework Core (Code-First), JWT Authentication, DTO ve Redis Caching kullanılarak geliştirilmiş araç kiralama uygulamasıdır.

## Veritabanı Tabloları (`AracKiralamaDb`)

- **Kullanicilar (`User`)**: `Id`, `Name`, `Email`, `PasswordSalt`, `PasswordHash`, `Role`, `IsActive`
- **Markalar (`Marka`)**: `Id`, `Ad`, `Kategori`, `Ulke`, `AktifMi`
- **Araclar (`Arac`)**: `Id`, `ModelAdi`, `Plaka`, `ModelYili`, `Renk`, `YakitTipi`, `VitesTipi`, `GunlukUcret`, `DepozitoUcreti`, `Kilometre`, `MusaitMi`, `AktifMi`, `MarkaId`
- **Musteriler (`Musteri`)**: `Id`, `TcKimlikNo`, `Ad`, `Soyad`, `Telefon`, `Eposta`, `Adres`, `DogumTarihi`, `EhliyetNo`, `EhliyetSinifi`, `EhliyetAlisTarihi`, `AktifMi`
- **Kiralamalar (`Kiralama`)**: `Id`, `AracId`, `MusteriId`, `BaslangicTarihi`, `BitisTarihi`, `TeslimTarihi`, `BaslangicKm`, `EklenenKm`, `BitisKm`, `GunSayisi`, `GunlukUcret`, `ToplamUcret`, `DepozitoTutari`, `DepozitoAlindiMi`, `Durum`, `Notlar`, `AktifMi`

## Öne Çıkan Özellikler

- **Kimlik Doğrulama & JWT:** PBKDF2-SHA256 + 128-bit Salt ile şifre saklama, `SignUp` / `Login` uçları ve `[Authorize]` koruması.
- **Gerçekçi Müşteri & Kiralama Kontrolleri:**
  - 11 haneli TC Kimlik No ve tekil Ehliyet No doğrulaması.
  - 18 yaş ve ehliyet alış tarihi doğrulaması.
  - Depozito kontrolü, tarih aralığına göre gün sayısı ve toplam ücretin otomatik hesaplanması.
  - Kiralama anında aracın `MusaitMi = false` yapılması ve `Kilometre` değerinin artırılması.
  - Teslim almada ekstra KM ekleme, teslim notu kaydetme, sözleşmeyi `"Tamamlandi"` yapma ve aracı tekrar müsait duruma getirme.
- **Soft Delete:** Hiçbir tabloda fiziksel silme yapılmaz; `AktifMi = false` / `IsActive = false` ile pasife alınır.
- **Redis Önbellekleme:** `GET /api/araclar/musait` ucu Redis üzerinde `musait_araclar` anahtarıyla önbelleklenir (`X-Cache: HIT / MISS`). Araç, marka veya kiralama değiştiğinde önbellek otomatik temizlenir.

## Kurulum ve Çalıştırma

```powershell
dotnet ef database update --project RentACarAPI\RentACarAPI.csproj
docker compose up -d
dotnet run --project RentACarAPI\RentACarAPI.csproj
```

Swagger arayüzü: `http://localhost:5200/swagger`

## Endpoint Özeti

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/auth/SignUp` | Anonim | Kullanıcı kaydı |
| `POST` | `/api/auth/Login` | Anonim | Giriş yapar ve JWT döner |
| `GET` | `/api/markalar` | Anonim | Aktif markaları listeler |
| `POST` | `/api/markalar` | `[Authorize]` | Yeni marka ekler |
| `PUT` | `/api/markalar/{id}` | `[Authorize]` | Marka günceller + Redis temizler |
| `DELETE` | `/api/markalar/{id}` | `[Authorize]` | Marka Soft Delete + Redis temizler |
| `GET` | `/api/araclar` | Anonim | Aktif araçları listeler |
| `GET` | `/api/araclar/musait` | Anonim | **Redis Cache'li** müsait araçlar listesi |
| `GET` | `/api/araclar/markaya-gore/{markaId}` | Anonim | Markaya göre araçları listeler |
| `POST` | `/api/araclar` | `[Authorize]` | Yeni araç ekler + Redis temizler |
| `PUT` | `/api/araclar/{id}` | `[Authorize]` | Araç günceller + Redis temizler |
| `DELETE` | `/api/araclar/{id}` | `[Authorize]` | Araç Soft Delete + Redis temizler |
| `PUT` | `/api/araclar/{id}/kirala` | `[Authorize]` | Müşteri kimlik/ehliyet kontrolüyle araç kiralar (`MusaitMi=false`, KM artırır) + Redis temizler |
| `PUT` | `/api/araclar/{id}/teslim-al` | `[Authorize]` | Aracı teslim alır (`MusaitMi=true`) + aktif sözleşmeyi kapatır + Redis temizler |
| `GET` | `/api/musteriler` | `[Authorize]` | Aktif müşterileri listeler |
| `GET` | `/api/musteriler/tc/{tcKimlikNo}` | `[Authorize]` | TC Kimlik No ile müşteri sorgular |
| `POST` | `/api/musteriler` | `[Authorize]` | TC Kimlik ve Ehliyet bilgisiyle müşteri ekler |
| `PUT` | `/api/musteriler/{id}` | `[Authorize]` | Müşteri bilgilerini günceller |
| `DELETE` | `/api/musteriler/{id}` | `[Authorize]` | Müşteri Soft Delete |
| `GET` | `/api/kiralamalar` | `[Authorize]` | Tüm kiralama sözleşmelerini listeler |
| `GET` | `/api/kiralamalar/aktif` | `[Authorize]` | Devam eden aktif kiralamaları listeler |
| `GET` | `/api/kiralamalar/musteri/{musteriId}` | `[Authorize]` | Müşterinin kiralama geçmişi |
| `GET` | `/api/kiralamalar/arac/{aracId}` | `[Authorize]` | Aracın kiralama geçmişi |
| `POST` | `/api/kiralamalar` | `[Authorize]` | Yeni kiralama sözleşmesi oluşturur (`MusaitMi=false`, KM artırır) + Redis temizler |
| `PUT` | `/api/kiralamalar/{id}` | `[Authorize]` | Aktif kiralama tarih/not günceller |
| `PUT` | `/api/kiralamalar/{id}/teslim-al` | `[Authorize]` | Aracı teslim alır, sözleşmeyi tamamlar + Redis temizler |
| `PUT` | `/api/kiralamalar/{id}/iptal` | `[Authorize]` | Kiralamayı iptal eder, aracı müsait yapar + Redis temizler |
| `DELETE` | `/api/kiralamalar/{id}` | `[Authorize]` | Kiralama Soft Delete |
| `GET` | `/api/{markalar\|araclar\|musteriler\|kiralamalar}/silinenler` | `[Authorize]` | Soft Delete ile gizlenen kayıtları listeler |
| `PUT` | `/api/{markalar\|araclar\|musteriler\|kiralamalar}/{id}/geri-yukle` | `[Authorize]` | Silinen kaydı tekrar aktif hale getirir |
| `GET` | `/api/auth/kullanicilar/silinenler` | `[Authorize]` | Silinen kullanıcıları listeler |
| `PUT` | `/api/auth/kullanicilar/{id}/geri-yukle` | `[Authorize]` | Silinen kullanıcıyı geri yükler |
