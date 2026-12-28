# Geçit • Bölümlü gösterim

[Telefon için indir](https://raw.githubusercontent.com/murselsaylan/gecit/main/Gecit-Telefon.mp4) · [Yatay indir](https://raw.githubusercontent.com/murselsaylan/gecit/main/Gecit-Surprizler.mp4)

İki video da 66 saniye sürer. Telefon sürümünde yatay görüntünün kenarları kırpıldı. Oyunu oynamadan her bölüme doğrudan geçilebilir. Bunlar olayların tetiklendiği Unity test çekimleridir. Oyun sesleri olay zamanlarına ve yönlerine göre stereo olarak sonradan mikslenmiştir. Ses taklidinde Microsoft Tolga ile üretilmiş bir test cümlesi kullanıldı. Mikrofon açılmadı. Taklitler arasındaki beklemeler kaldırıldı. Son sahne sabit telefoto çekimidir.

## Geliştirici için tekrar üretim

Depo kökünde Unity projesini Gecit/Logs/Film/Gecit.exe konumuna derle. Yeni derlemeyi -survey -showcase -screen-width 1280 -screen-height 720 -screen-fullscreen 0 ile çalıştır. Bu kip için önceden Gecit/Logs/Ornek.raw yoluna 1,5 saniye 16 kHz mono float32 little-endian sentetik test sesi koy. Normal oyundaki izinli geçici kayıtlar kullanılmaz. Son sahneyi -survey -take ile aynı çözünürlükte ayrı oluştur. Gecit/Logs/Showcase ve Gecit/Logs/Take klasörlerine yazılır.

FFmpeg ve Python Pillow, NumPy, soundfile kurulu olmalı. Windows üzerinde depo kökünden önce python ShowcaseTools/montaj.py, ardından python ShowcaseTools/telefon.py çalıştır. Telefon videosu ilk betiğin ürettiği stereo miks dosyasını kullanır. Eski Firn oyun paketi bu ek çekim kipini içermez.
