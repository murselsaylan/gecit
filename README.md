# GEÇİT • On günlük Windows geliştirme sürümü

[Gecit-Windows.zip](Gecit-Windows.zip) arşivini tamamen çıkar ve **Iz/Gecit.exe** dosyasını aç. Windows, Siper, Yanki ve Zirve eski sürümlerdir. İlk yüklemede arazi, tüyler, kar, harita ve sesler oluşturulur.

[16 oyun içi görüntü](Galeri.html) · [Sessiz hareket örneği](Kosu.mp4) · [Test dökümü](TESTLER.txt) · [Kaynaklar ve lisanslar](KAYNAKLAR.md)

## Takip ve ortam güncellemesi

Yaratığı kısa süre göz ucunda tutmak yaklaşmasını kesebilir. Uzun süre doğrudan bakmak riski artırır. Görüş hattını bir kaya arkasında kesip çömelerek uzaklaşırsan varlık son bildiği yeri araştırır. İz soğuduğunda yeniden hareket etmesi için yeni bir ipucu gerekir. İlk iki günde zorunlu yüz yüze temas yok. Önceki sürümün kayıt dosyası yüklenebilir.

Rüzgâr bazen yakında bir tehdit yokken de hafifler. Arkadan gelen ikinci adım dizisi yürüyüş temposunu izler. Sesi aramak için döndüğünde kaynak seninle dönmez. Bunlar çevresel olaylardır ve yapay zekâya konum bildirmez.

## Oynanış

- Uçuş 72 saniye sürer. Fareyle bak. Geçmek için boşluk tuşunu bir saniye basılı tut.
- Karda uyandığında turuncu çantanın yanında E'ye bas. J ile günün hedefini ve kuzey yönünde kalan mesafeyi gör. İlk gün kuzeye devam etmen yeterli. Çığlık gibi güçlü bir ses çıkardıysan sesin çıktığı yerden sessizce ayrıl.
- WASD ile hareket et. Shift koşar, Ctrl çömelir. Dinlenmek için dur. Buzda kayma ve yokuşta yorgunluk artar.
- 1 dürbün, 2 pusula, 3 harita, 4 telsiz, 5 ilk yardım, 6 ip. Sağ tuş kaldırır veya indirir. Sol tuş veya E kullanır. Tekerlek dürbün büyütmesini değiştirir. Batı yamacında kayaya yaklaşıp 6 ve E ile ip bağla. Tekrar E ile çöz.
- Her yeni gün aynı gündüz ışığında başlar. Çantayı aldığında ve gün değiştiğinde otomatik kayıt yapılır. Esc menüsünde elle kaydedebilirsin. Yeniden açarken kaydı yükleyebilir veya yeni bir sefer seçebilirsin. Yeni seferde çantayı almak önceki kayıt noktasının üzerine yazar.
- Son hedef kuzey sırtıdır. Sonrasında serbest keşif açık kalır. Kazanın nedeni, yolcuların akıbeti, varlıkların amacı ve final belirlenmedi.

## Ses ve gizlilik

Mikrofon gerekmiyor. Esc > Mikrofon ve gizlilik bölümündeki iki tercih kapalı başlar. Mikrofonu etkinleştirdiğinde kar üzerindeki ilk iki saniye sessiz kal. Giriş düzeyi, ortam tabanı, ani yükseliş ve süre kullanılır. Sınıflar kelime tanımaz. Giriş yoksa hareket, ekipman ve telsizle ilerleyebilirsin.

İkinci izni verirsen 1,5 saniyelik tek bir ses bölümü yerel bellekte bekletilir. Yaklaşık 1–3 dakika içinde yönü, perdesi, duraklamaları ve yankısı değiştirilerek çalınır. Çalma sırasında giriş göz ardı edilir. Duraklatma, odak kaybı ve kapanışta mikrofon ve geçici tamponlar temizlenir. İzinler ve ses parçaları kayıt dosyasına yazılmaz. Kulaklık önerilir.

## Unity projesi

Unity 6000.3.27f1 ve URP 17.3.0 kullanıldı. Gecit klasörünü Unity Hub ile aç. Assets/Gecit.unity sahnesindeki Pass bileşeni sistemleri başlatır. Geçit > Windows komutu mantık kontrollerini ve derlemeyi çalıştırır. GECIT_BUILD ortam değişkeni çıktıyı belirler. Varsayılan çıktı Windows/Gecit.exe olur.

| Dosya | İşlev |
| --- | --- |
| Game.cs, Panel.cs | Girişler, ekipman, kamera, lens ve duraklatma |
| Hunt.cs, Mind.cs, Pursuit.cs | İşitme, hafıza, av, sonuçlar ve yakın animasyon |
| VoiceInput.cs | İzinler, kalibrasyon, düzey ayrımı ve ses taklidi |
| Days.cs, ExpeditionRules.cs, Resources/Sefer.asset | Gün hedefleri, baskı, kayıt ve kalite |
| CrashSequence.cs, CabinAudio.cs | Uçuş, kabin, çarpışma, sesler ve enkaz |
| Pass.cs, IceTunnel.cs, Resources/PassTerrain.shader | Arazi, buz, geçit ve yüzey ışığı |
| Anomalies.cs, Resources/Alpine.shader | Olay zamanlaması, tüy ve malzeme ayrıntıları |
| Editor/Forge.cs, Trial.cs, Verify.cs | Derleme, çalışma zamanı testleri ve çekimler |

F8 tanılama ekranını açar. F1–F5 sonuçları doğrudan çağırır. Normal akışta bu tuşlar gerekmez. Gecit.exe -survey -force-d3d11 -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 ile otomatik kontrolleri başlat. Pencereyi açık bırak. Ekran görüntüleri yürütülebilir klasörünün bir üstüne yazılır. Testler ayrı bir kayıt kullanır ve oyunu kapatır. -rushclip seçeneği yaklaşma animasyonunu 30 kare/sn PNG dizisi olarak kaydeder.

## Görsel inceleme ve sınırlar

8598 oturuş ve örtülü dizler, 8599 baş eğimi, 8600 rüzgârda profil, 8601 güneşte sıcak beyazlar, 8602 ince tam boy silüet, 8603 koyu kayada kontur, 8604 yakın bakış ve gaga için incelendi. Referanslar oyuna dahil edilmedi. Tekrar çekimlerde kabin görüşü, enkazın kar üzerindeki yüksekliği, buz damarları ve sarkıt bağlantıları düzeltildi. Lifler özellikle yakında şerit gibi görünebiliyor. Kabin, enkaz, el ve ekipmanlar stilize kalıyor.

Günler tek geçitte hedeflere bağlı kısa aşamalardır. Gün testi hedef koşullarını sahneleyerek kayıt/yükleme yapar. İki rota hareket testi tehditleri içermez. Yaklaşma klibi animasyon kontrolüdür. Fiziksel mikrofon, işletim sistemi izin penceresi, gerçekten konuşan oyuncunun kendi sesini tanıması, on günün kesintisiz insan oynanışı ve farklı donanımlar ayrıca denenmelidir. İp mesafe kısıtı kullanır. Kar izleri görsel etkilerdir. Hacimsel bulut, arazi akışı, sinematik yüz animasyonu ve tam fiziksel uçak parçalanması tamamlanmadı.

## Önceki sürümün ölçümü

Son çalıştırmada 76 PASS satırı kaydedildi. Bu sayıya performans örneği ve ayrı ayrı denenen sentetik ses düzeyleri de dahildir. İlk karşılaşma yürüyüş simülasyonunda öldürmeden geri çekilme ile sonuçlandı. Ortak ses konumu ve son duyulan noktayı arama testleri geçti. Rota testleri 712,25 ve 784,5 saniye simüle etti.

RTX 3050 Laptop, Direct3D 11, pencere modunda 1920 × 1080. Başlangıçtaki 120 karelik örnekte 75 FPS sınırında ortalama 75,0 FPS ölçüldü. Unity 239 MiB ayrılmış ve 334 MiB rezerve edilmiş bellek bildirdi. Bunlar toplam süreç belleğini veya ekran kartı belleğini göstermez. RTX 3060 ve bütün oyun boyunca kare süreleri ölçülmedi.

## Mesafe ve görüş testi

İlk geçişte yapay zekâ, yürüyen ve çevresine bakan oyuncu simülasyonuna tepki verir. Önceki yakın planlar ve koşu klibi animasyon örnekleridir. Yeni sürümde ilk günün akışını temsil etmezler. Test dökümündeki mesafeler yatay düzlemde gövde merkezleri arasındadır. İki varlık aynı hedefe saniyede 26 metre hızla yönlendirilerek çakışma ve yol kesişimi sınanır. Tek test her arazi birleşimini kapsamaz.
