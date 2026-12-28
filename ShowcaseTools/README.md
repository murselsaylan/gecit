# Geçit • Bölümlü gösterim

[Telefon için indir](https://raw.githubusercontent.com/murselsaylan/gecit/main/Gecit-Telefon.mp4) · [Yatay indir](https://raw.githubusercontent.com/murselsaylan/gecit/main/Gecit-Surprizler.mp4)

İki video da 66 saniye sürer. Telefon sürümünde yatay görüntünün kenarları kırpıldı. Oyunu oynamadan her bölüme doğrudan geçilebilir. Bunlar olayların tetiklendiği Unity test çekimleridir. Oyun sesleri olay zamanlarına ve yönlerine göre stereo olarak sonradan mikslenmiştir. Ses taklidinde Microsoft Tolga ile üretilmiş bir test cümlesi kullanıldı. Mikrofon açılmadı. Taklitler arasındaki beklemeler kaldırıldı. Son sahne sabit telefoto çekimidir.

## Geliştirici için tekrar üretim

Depo kökünde Unity projesini Gecit/Logs/Film/Gecit.exe konumuna derle. Yeni derlemeyi -survey -showcase -screen-width 1280 -screen-height 720 -screen-fullscreen 0 ile çalıştır. Bu kip için önceden Gecit/Logs/Ornek.raw yoluna 1,5 saniye 16 kHz mono float32 little-endian sentetik test sesi koy. Normal oyundaki izinli geçici kayıtlar kullanılmaz. Son sahneyi -survey -take ile aynı çözünürlükte ayrı oluştur. Gecit/Logs/Showcase ve Gecit/Logs/Take klasörlerine yazılır.

FFmpeg ve Python Pillow, NumPy, soundfile kurulu olmalı. Windows üzerinde depo kökünden önce python ShowcaseTools/montaj.py, ardından python ShowcaseTools/telefon.py çalıştır. Telefon videosu ilk betiğin ürettiği stereo miks dosyasını kullanır. Eski Firn oyun paketi bu ek çekim kipini içermez.

## Boğaz 3.0

- Eski çekim için 7452bbb koduna yalnızca yeni WalkFilm.cs uygulanır ve çıktı klasörü Baseline150 seçilir. Yeni çekimde Gorge150 kullanılır. Derleme konumu Gecit/Logs altında bir alt klasördür. Her iki çekim -survey -walk -force-d3d11 -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 ile çalışır.
- Depo kökünde PowerShell üzerinden ./ShowcaseTools/compare.ps1 komutu iki seriyi birleştirir. Windows üzerinde FFmpeg ve Segoe UI Bold gerekir. 60 saniye boyunca 30 FPS, 2560 × 800, üç stereo ses parçası. Birinci ses dönüşümlüdür.
- ./ShowcaseTools/ProbeHDRP.ps1 yalnızca ayrı bir test projesine shader kopyalarını alır. Unity 6000.3.27f1 ile HDRP 17.3.0 içe aktarma durumunu Gecit/Logs/PipelineProbe/probe.log dosyasına yazar. Shader uyumluluğu testi render performansını ölçmez.
