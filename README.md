# GEÇİT • Windows prototipi

Güncel sürümü çalıştırmak için Gecit-Windows.zip dosyasını tamamen açıp Siper/Gecit.exe dosyasını başlat. Windows ve Zirve klasörlerinde önceki sürümler bulunur. Yanındaki veri klasörlerini koru. İlk açılışta coğrafya, kâğıt harita, sesler ve modeller oluşturulur. Kemerden geç ve kuzey sırtına ulaş. Tamamladığında keşfe devam edebilir veya baştan başlayabilirsin. Hikâye yok.

## Kontroller

- WASD ve fare ile yürü ve bak. Sol Shift koşar, Ctrl çömelir. Dinlenmek için dur.
- 1 dürbün, 2 pusula, 3 harita, 4 telsiz, 5 ilk yardım, 6 tırmanış ipi.
- Sağ tuş kaldırır veya indirir. Sol tuş veya E kullanır. Tekerlek büyütmeyi değiştirir. Telsizi kaldırıp dinle, sol tuşla sinyal gönder. Mikrofon kullanılmaz.
- Kaya yakınında 6 ve E ile bağlan. Yeniden E ile çöz. Buzda yavaşla. Sol rotanın batı kenarında düşme riski var.
- Esc ile yardım, duraklatma, lens, sarsıntı, hareket bulanıklığı, ses altyazıları ve yeniden başlatmaya eriş.
- Tedirgin olduğunda koşmayı ve yayını kes, bakışını yana kaydır ve bekle. Dürbün zorunlu değil.

## Yeni sürüm

Shift ile düz zeminde hedef koşu hızı 4,18 m/s. Varlıklar patikanın iki yanındaki kayaların arkasında bekler. Yaklaşırken başlarını sabit tutar, kısa bir an durur ve sonra aniden hızlanırlar. [Sessiz oyun içi örnek](Kosu.mp4). Ayak izleri, tersine savrulan kar, arkadan duyulan nefes ve iki yamaçtan gelen taklitler çevresel etkiler olarak çalışır. [Kaya ve yükselti verileri](KAYNAKLAR.md).

## Hareket ve rüzgâr

Her varlık, esintinin geldiği yönde üç yükseklikte kaya ve zemin engeli arar. Açıkta tüyler önce hareket eder, sonra gövde rüzgâra karşı ağırlık verir. Boyun ters yönde dengeler. Yaklaşırken adımlarda kar püskürür ve tüyler eylemsizlikle geride kalır. İnceleme sırasında önce bakış, ardından boyun ve gövde döner.

## Atmosfer

Tipi ve rüzgâr sürekli devam eder. Kaya arkasından gelen boğuk heceler, katmanlı uğultular ve sürtünmeler bazen karşı yamaçtan yanıt bulur. Uzak buz çatlakları ve bazen durduktan sonra arkadan gelen fazladan bir adım ortam sesidir. Yapay zekânın hafızasına girmezler. Otomatik testler ses verisini ve filtreleri doğrular. Ses dengesini kulaklıkla değerlendirmek gerekir.

## Unity

Unity 6000.3.27f1 LTS, URP 17.3.0, C#. Unity Hub ile Gecit klasörünü aç. Assets/Gecit.unity sahnesini Play ile çalıştır. Dünyayı Pass başlangıçta kurar. Geçit > Sahneyi hazırla sahneyi yoksa oluşturur ve başlangıca alır. Geçit > Windows mantık testlerini çalıştırıp Windows/Gecit.exe üretir. Sahne veya yapılandırma düzenlemelerini önce kaydet.

Assets/Resources/Ayar.json yürüyüş, koşu, inceleme süresi, hafıza, kamera ve hassasiyetleri tutar. Ağırlık sırası göz teması, yakınlık, koşu, gürültü, dürbün, sırt dönme, telsizdir. Pass.cs araziyi, Plume.cs model ve eklemleri, Mind.cs davranışı, Gear.cs ekipmanı, Map.cs haritayı, Sound.cs sesi, Game.cs oturumu, Panel.cs arayüzü, Verify.cs oyuncu testlerini içerir.

F8 geliştirici görünümünü açar. Bu modda F1–F5 sırasıyla psikolojik yük, inceleme, uzaklaşma, bilinç kaybı ve ölüm sonuçlarını tetikler. Durumlar 0–6 sırasıyla dinlenme, ilgi, taklit, yanıltma, yaklaşma, inceleme ve çekilmedir.

Gecit.exe -survey -force-d3d11 için oyun penceresini açık bırak. Sahneleme ile alınan altı kare ve koşu ile iz kontrol görüntüleri oyun klasörünün üstüne View0–5 olarak yazılır. Otomatik hareket ve sonuç kontrollerinden sonra uygulama kapanır. Test sırasında sahneleme kamerayı ve yaratığı yerleştirir. Normal oyunda bu işlem uygulanmaz. -rushclip eklenirse yaklaşma kontrolü Gecit/Logs/Flight altına 30 kare/saniye hızında PNG dizisi olarak yazılır.

## Kaynaklar

Arazi, modeller, harita, gölgelendirici ve sesler bu proje için prosedürel üretildi. Unity ve URP kendi Unity lisanslarına tabidir. Kaya taramaları ve yükseklik verileri kaynak listesinde belgelenmiştir. Harici ses kaydı veya müzik alınmadı. Kar, kaya ve gökyüzü için Poly Haven CC0 varlıkları kullanıldı. [Kaynak listesi](KAYNAKLAR.md) Kullanıcının yedi WebP referansı derleme dışında tutuldu. Anlaşılır Türkçe “Buradayım” kaydı yok. Geçici ses, insan ünlülerini taklit eden sentez ve telsiz sinyalidir.

## Doğrulama

build.log içinde 8 mantık kontrolü, player.log içinde 33 çalışma zamanı kontrolü geçti. Otomatik hareket, gerçek zemin ve kaya kısıtlarıyla kısa hatta 710,65 saniye, uzun hatta 783,2 saniye simüle etti. Bu test düşmanlardan kaçınma ve dinlenme sürelerini içermez. Başlangıçta görüş hattı, kaya engeli, dürbün uyarısı, ortak hafıza, yana bakarak tehdidi azaltma, beş sonucu doğrudan çağırma, güvenli noktaya dönüş, yanılsama ayrımı ve yeniden başlatma kontrol edildi.

[Önce ve sonra](Karsilastir.html) sayfasında üç sahneyi sürükleyerek karşılaştır. Galeri.html altı sahnelenmiş oyun içi kareyi açar. Gecit-Windows.zip yalnızca çalıştırılabilir paketi içerir. Arşivi önce tamamen çıkar.

Sınırlar — Karşılaşmalarla birlikte kesintisiz insan oynanışı, bütün tetikleyici birleşimleri, işitsel kalite ve farklı donanımlardaki performans doğrulanmadı. Kayalara temas yaklaşık sınırlarla hesaplanır. İp basitleştirilmiş bir mesafe kısıtı ve kayma/düşme desteğidir. Dinamik tüy şeritlerinde ve karda keskin geçişler görülebilir.

Depodaki otomatik kontrol sonuçları [TESTLER.txt](TESTLER.txt) dosyasındadır. Ham günlükler yerel bilgisayarda tutulur.
